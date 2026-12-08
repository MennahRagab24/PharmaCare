using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;
using PharmaCare.DTOs;
using PharmaCare.Entities;
using PharmaCare.Services;

namespace PharmaCare.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
public class RequestBroadcastsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public RequestBroadcastsController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [Authorize(Roles = "patient,admin")]
    [HttpGet("requests/{requestId:guid}/broadcasts")]
    public async Task<ActionResult<IEnumerable<RequestBroadcastResponse>>> GetByRequest(Guid requestId)
    {
        if (!await _access.CanViewRequestAsync(User, requestId))
            return Forbid();

        var broadcasts = await _context.RequestBroadcasts
            .AsNoTracking()
            .Where(b => b.RequestId == requestId)
            .Select(b => new RequestBroadcastResponse(
                b.RequestId,
                b.PharmacyId,
                b.RadiusKm,
                b.SentAt,
                b.RepliedAt,
                b.Status))
            .ToListAsync();

        return Ok(broadcasts);
    }

    [Authorize(Roles = "pharmacist")]
    [HttpGet("pharmacy/inquiries")]
    public async Task<ActionResult<IEnumerable<RequestBroadcastResponse>>> GetMine([FromQuery] string? status)
    {
        var userId = User.GetUserId();

        var query = _context.RequestBroadcasts
            .AsNoTracking()
            .Where(b => b.Pharmacy.OwnerUserId == userId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(b => b.Status == status);

        var broadcasts = await query
            .OrderByDescending(b => b.SentAt)
            .Select(b => new RequestBroadcastResponse(
                b.RequestId,
                b.PharmacyId,
                b.RadiusKm,
                b.SentAt,
                b.RepliedAt,
                b.Status))
            .ToListAsync();

        return Ok(broadcasts);
    }

    [Authorize(Roles = "patient,admin")]
    [HttpPost("requests/broadcasts")]
    public async Task<ActionResult<RequestBroadcastResponse>> Create(CreateRequestBroadcastRequest request)
    {
        if (!await _access.CanViewRequestAsync(User, request.RequestId))
            return BadRequest("Request does not exist.");

        var requestExists = await _context.MedicineRequests.AnyAsync(r => r.Id == request.RequestId);
        if (!requestExists)
            return BadRequest("Request does not exist.");

        var pharmacyActive = await _context.Pharmacies
            .AnyAsync(p => p.Id == request.PharmacyId && p.ApprovalStatus == "active");
        if (!pharmacyActive)
            return BadRequest("Pharmacy does not exist or is not approved.");

        if (request.RadiusKm <= 0)
            return BadRequest("Radius must be greater than zero.");

        var exists = await _context.RequestBroadcasts
            .AnyAsync(b => b.RequestId == request.RequestId && b.PharmacyId == request.PharmacyId);
        if (exists)
            return Conflict("Request was already sent to this pharmacy.");

        var entity = new RequestBroadcast
        {
            RequestId = request.RequestId,
            PharmacyId = request.PharmacyId,
            RadiusKm = request.RadiusKm,
            SentAt = DateTime.UtcNow,
            Status = "sent"
        };

        _context.RequestBroadcasts.Add(entity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByRequest), new { requestId = entity.RequestId }, ToResponse(entity));
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPatch("pharmacy/inquiries/{requestId:guid}/{pharmacyId:guid}/status")]
    public async Task<ActionResult<RequestBroadcastResponse>> UpdateStatus(
        Guid requestId,
        Guid pharmacyId,
        UpdateRequestBroadcastStatusRequest request)
    {
        if (!AllowedValues.BroadcastStatuses.Contains(request.Status))
            return BadRequest("Status is not valid.");

        var userId = User.GetUserId();

        var entity = await _context.RequestBroadcasts
            .FirstOrDefaultAsync(b => b.RequestId == requestId
                                      && b.PharmacyId == pharmacyId
                                      && b.Pharmacy.OwnerUserId == userId);

        if (entity is null)
            return NotFound();

        entity.Status = request.Status;
        if (request.Status is "replied" or "unavailable")
            entity.RepliedAt ??= DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ToResponse(entity));
    }

    private static RequestBroadcastResponse ToResponse(RequestBroadcast b)
    {
        return new RequestBroadcastResponse(
            b.RequestId,
            b.PharmacyId,
            b.RadiusKm,
            b.SentAt,
            b.RepliedAt,
            b.Status);
    }
}
