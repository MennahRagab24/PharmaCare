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
[Authorize(Roles = "patient,caregiver,pharmacist,admin")]
public class PharmaciesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PharmaciesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("pharmacies")]
    public async Task<ActionResult<IEnumerable<PharmacyResponse>>> GetAll([FromQuery] string? approvalStatus)
    {
        var query = _context.Pharmacies.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(approvalStatus))
            query = query.Where(p => p.ApprovalStatus == approvalStatus);

        var pharmacies = await query
            .Select(p => new PharmacyResponse(
                p.Id,
                p.OwnerUserId,
                p.Name,
                p.PharmacistName,
                p.Phone,
                p.LicenseNo,
                p.SyndicateNo,
                p.ApprovalStatus,
                p.Availability,
                p.Latitude,
                p.Longitude))
            .ToListAsync();

        return Ok(pharmacies);
    }

    [HttpGet("pharmacies/{id:guid}")]
    public async Task<ActionResult<PharmacyResponse>> GetById(Guid id)
    {
        var pharmacy = await _context.Pharmacies
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PharmacyResponse(
                p.Id,
                p.OwnerUserId,
                p.Name,
                p.PharmacistName,
                p.Phone,
                p.LicenseNo,
                p.SyndicateNo,
                p.ApprovalStatus,
                p.Availability,
                p.Latitude,
                p.Longitude))
            .FirstOrDefaultAsync();

        if (pharmacy is null)
            return NotFound();

        return Ok(pharmacy);
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPost("pharmacy/register")]
    public async Task<ActionResult<PharmacyResponse>> Create(CreatePharmacyRequest request)
    {
        if (request.OwnerUserId != User.GetUserId())
            return Forbid();

        var hasPharmacy = await _context.Pharmacies.AnyAsync(p => p.OwnerUserId == request.OwnerUserId);
        if (hasPharmacy)
            return Conflict("This user already has a pharmacy.");

        if (!AllowedValues.Availabilities.Contains(request.Availability))
            return BadRequest("Availability is not valid.");

        var userExists = await _context.Users.AnyAsync(u => u.Id == request.OwnerUserId);
        if (!userExists)
            return BadRequest("Owner user does not exist.");

        var pharmacy = new Pharmacy
        {
            Id = Guid.NewGuid(),
            OwnerUserId = request.OwnerUserId,
            Name = request.Name,
            PharmacistName = request.PharmacistName,
            Phone = request.Phone,
            LicenseNo = request.LicenseNo,
            SyndicateNo = request.SyndicateNo,
            ApprovalStatus = "pending",
            Availability = request.Availability,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _context.Pharmacies.Add(pharmacy);
        await _context.SaveChangesAsync();

        var response = new PharmacyResponse(
            pharmacy.Id,
            pharmacy.OwnerUserId,
            pharmacy.Name,
            pharmacy.PharmacistName,
            pharmacy.Phone,
            pharmacy.LicenseNo,
            pharmacy.SyndicateNo,
            pharmacy.ApprovalStatus,
            pharmacy.Availability,
            pharmacy.Latitude,
            pharmacy.Longitude);

        return CreatedAtAction(nameof(GetById), new { id = pharmacy.Id }, response);
    }

    [Authorize(Roles = "admin")]
    [HttpPatch("admin/pharmacies/{id:guid}/decision")]
    [HttpPost("admin/pharmacies/{id:guid}/decision")]
    public async Task<ActionResult<PharmacyResponse>> Decide(Guid id, PharmacyDecisionRequest request)
    {
        if (request.ApprovalStatus != "active" && request.ApprovalStatus != "rejected")
            return BadRequest("Decision must be active or rejected.");

        if (request.ApprovalStatus == "rejected" && string.IsNullOrWhiteSpace(request.RejectionReason))
            return BadRequest("Rejection reason is required.");

        var pharmacy = await _context.Pharmacies.FirstOrDefaultAsync(p => p.Id == id);
        if (pharmacy is null)
            return NotFound();

        pharmacy.ApprovalStatus = request.ApprovalStatus;
        pharmacy.RejectionReason = request.ApprovalStatus == "rejected" ? request.RejectionReason : null;
        pharmacy.ReviewedAt = DateTime.UtcNow;
        pharmacy.ReviewedByUserId = User.GetUserId();
        await _context.SaveChangesAsync();

        return Ok(new PharmacyResponse(
            pharmacy.Id,
            pharmacy.OwnerUserId,
            pharmacy.Name,
            pharmacy.PharmacistName,
            pharmacy.Phone,
            pharmacy.LicenseNo,
            pharmacy.SyndicateNo,
            pharmacy.ApprovalStatus,
            pharmacy.Availability,
            pharmacy.Latitude,
            pharmacy.Longitude));
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPatch("pharmacies/{id:guid}/availability")]
    [HttpPut("pharmacies/{id:guid}/availability")]
    public async Task<IActionResult> SetAvailability(Guid id, PharmacyAvailabilityRequest request)
    {
        if (!AllowedValues.Availabilities.Contains(request.Availability))
            return BadRequest("Availability is not valid.");

        var userId = User.GetUserId();
        var pharmacy = await _context.Pharmacies
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerUserId == userId);

        if (pharmacy is null)
            return NotFound();

        pharmacy.Availability = request.Availability;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
