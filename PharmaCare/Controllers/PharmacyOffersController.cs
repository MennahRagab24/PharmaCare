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
[Authorize(Roles = "patient,pharmacist,admin")]
public class PharmacyOffersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public PharmacyOffersController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [HttpGet("offers")]
    public async Task<ActionResult<IEnumerable<PharmacyOfferResponse>>> GetAll(
        [FromQuery] Guid? requestId,
        [FromQuery] Guid? pharmacyId,
        [FromQuery] string? status)
    {
        var query = _context.PharmacyOffers.AsNoTracking().AsQueryable();
        var userId = User.GetUserId();

        if (User.IsInRole("patient"))
            query = query.Where(o => o.Request.PatientId == userId);
        else if (User.IsInRole("pharmacist"))
            query = query.Where(o => o.Pharmacy.OwnerUserId == userId);

        if (requestId.HasValue)
            query = query.Where(o => o.RequestId == requestId.Value);

        if (pharmacyId.HasValue)
            query = query.Where(o => o.PharmacyId == pharmacyId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status);

        var offers = await query
            .Select(o => new PharmacyOfferResponse(
                o.Id,
                o.RequestId,
                o.PharmacyId,
                o.CompletenessPct,
                o.TotalPrice,
                o.DeliveryMinutes,
                o.DistanceKm,
                o.DeliveryOption,
                o.Status,
                o.CreatedAt,
                o.AnsweredBy))
            .ToListAsync();

        return Ok(offers);
    }

    [HttpGet("offers/{id:guid}")]
    public async Task<ActionResult<PharmacyOfferResponse>> GetById(Guid id)
    {
        var offer = await _context.PharmacyOffers
            .AsNoTracking()
            .Where(o => o.Id == id
                        && (User.IsInRole("admin")
                            || o.Request.PatientId == User.GetUserId()
                            || o.Pharmacy.OwnerUserId == User.GetUserId()))
            .Select(o => new PharmacyOfferResponse(
                o.Id,
                o.RequestId,
                o.PharmacyId,
                o.CompletenessPct,
                o.TotalPrice,
                o.DeliveryMinutes,
                o.DistanceKm,
                o.DeliveryOption,
                o.Status,
                o.CreatedAt,
                o.AnsweredBy))
            .FirstOrDefaultAsync();

        if (offer is null)
            return NotFound();

        return Ok(offer);
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPost("offers")]
    public async Task<ActionResult<PharmacyOfferResponse>> Create(CreatePharmacyOfferRequest request)
    {
        if (!await _access.OwnsPharmacyAsync(User.GetUserId(), request.PharmacyId))
            return Forbid();

        if (request.CompletenessPct is < 0 or > 100)
            return BadRequest("Completeness must be between 0 and 100.");

        if (request.TotalPrice < 0 || request.DistanceKm < 0 || request.DeliveryMinutes < 0)
            return BadRequest("Price, distance and delivery minutes cannot be negative.");

        if (!AllowedValues.DeliveryOptions.Contains(request.DeliveryOption))
            return BadRequest("Delivery option is not valid.");

        if (!AllowedValues.AnsweredBy.Contains(request.AnsweredBy))
            return BadRequest("AnsweredBy is not valid.");

        var requestExists = await _context.MedicineRequests.AnyAsync(r => r.Id == request.RequestId);
        if (!requestExists)
            return BadRequest("Medicine request does not exist.");

        var broadcasted = await _context.RequestBroadcasts
            .AnyAsync(b => b.RequestId == request.RequestId && b.PharmacyId == request.PharmacyId);
        if (!broadcasted)
            return BadRequest("This request was not sent to the pharmacy.");

        var alreadyOffered = await _context.PharmacyOffers
            .AnyAsync(o => o.RequestId == request.RequestId && o.PharmacyId == request.PharmacyId);
        if (alreadyOffered)
            return Conflict("The pharmacy already sent an offer for this request.");

        var entity = new PharmacyOffer
        {
            Id = Guid.NewGuid(),
            RequestId = request.RequestId,
            PharmacyId = request.PharmacyId,
            CompletenessPct = request.CompletenessPct,
            TotalPrice = request.TotalPrice,
            DeliveryMinutes = request.DeliveryMinutes,
            DistanceKm = request.DistanceKm,
            DeliveryOption = request.DeliveryOption,
            Status = "pending",
            CreatedAt = DateTime.UtcNow,
            AnsweredBy = request.AnsweredBy
        };

        _context.PharmacyOffers.Add(entity);
        await _context.SaveChangesAsync();

        var response = new PharmacyOfferResponse(
            entity.Id,
            entity.RequestId,
            entity.PharmacyId,
            entity.CompletenessPct,
            entity.TotalPrice,
            entity.DeliveryMinutes,
            entity.DistanceKm,
            entity.DeliveryOption,
            entity.Status,
            entity.CreatedAt,
            entity.AnsweredBy);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [Authorize(Roles = "patient,admin")]
    [HttpPatch("offers/{id:guid}/status")]
    public async Task<ActionResult<PharmacyOfferResponse>> UpdateStatus(
        Guid id,
        UpdatePharmacyOfferStatusRequest request)
    {
        if (!AllowedValues.OfferStatuses.Contains(request.Status))
            return BadRequest("Status is not valid.");

        var userId = User.GetUserId();
       
        var entity = await _context.PharmacyOffers
            .FirstOrDefaultAsync(o => o.Id == id
                                      && (User.IsInRole("admin") || o.Request.PatientId == userId));

        if (entity is null)
            return NotFound();

        if (User.IsInRole("patient") && request.Status != "accepted" && request.Status != "rejected")
            return Forbid();

        entity.Status = request.Status;

        if (request.Status == "accepted")
        {
            var otherOffers = await _context.PharmacyOffers
                .Where(o => o.RequestId == entity.RequestId && o.Id != entity.Id && o.Status == "pending")
                .ToListAsync();

            foreach (var other in otherOffers)
                other.Status = "rejected";

            var medicineRequest = await _context.MedicineRequests
                .FirstOrDefaultAsync(r => r.Id == entity.RequestId);

            if (medicineRequest is not null)
                medicineRequest.Status = "ordered";
        }

        await _context.SaveChangesAsync();

        var response = new PharmacyOfferResponse(
            entity.Id,
            entity.RequestId,
            entity.PharmacyId,
            entity.CompletenessPct,
            entity.TotalPrice,
            entity.DeliveryMinutes,
            entity.DistanceKm,
            entity.DeliveryOption,
            entity.Status,
            entity.CreatedAt,
            entity.AnsweredBy);

        return Ok(response);
    }
}