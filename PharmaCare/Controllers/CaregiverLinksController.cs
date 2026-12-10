using Microsoft.AspNetCore.Authorization;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;
using PharmaCare.DTOs;
using PharmaCare.Entities;
using PharmaCare.Services;

namespace PharmaCare.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize(Roles = "patient,caregiver,admin")]
public class CaregiverLinksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public CaregiverLinksController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [HttpGet("caregiver/links/patient/{patientId:guid}")]
    public async Task<ActionResult<IEnumerable<CaregiverLinkResponse>>> GetByPatient(Guid patientId)
    {
        var userId = User.GetUserId();
        if (!User.IsInRole("admin") && userId != patientId && !await _access.IsActiveCaregiverAsync(userId, patientId))
            return Forbid();

        var links = await _context.CaregiverLinks
            .AsNoTracking()
            .Where(x => x.PatientId == patientId)
            .Select(x => new CaregiverLinkResponse(
                x.Id,
                x.PatientId,
                x.CaregiverUserId,
                x.PairingCode,
                x.CodeExpiresAt,
                x.FailedAttempts,
                x.Status))
            .ToListAsync();

        return Ok(links);
    }

    [HttpPost("caregiver/pairing-codes")]
    public async Task<ActionResult<CaregiverLinkResponse>> Create(CreateCaregiverLinkRequest request)
    {
        if (!User.IsInRole("patient") || request.PatientId != User.GetUserId())
            return Forbid();

        var patientExists = await _context.Patients.AnyAsync(p => p.UserId == request.PatientId);
        if (!patientExists)
            return BadRequest("Patient does not exist.");

        if (request.CaregiverUserId.HasValue)
        {
            var caregiverExists = await _context.Users.AnyAsync(u => u.Id == request.CaregiverUserId.Value);
            if (!caregiverExists)
                return BadRequest("Caregiver user does not exist.");

            var alreadyLinked = await _context.CaregiverLinks
                .AnyAsync(x => x.PatientId == request.PatientId && x.CaregiverUserId == request.CaregiverUserId);
            if (alreadyLinked)
                return Conflict("Caregiver link already exists.");
        }

        var link = new CaregiverLink
        {
            Id = Guid.NewGuid(),
            PatientId = request.PatientId,
            CaregiverUserId = request.CaregiverUserId,
            PairingCode = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6"),
            CodeExpiresAt = DateTime.UtcNow.AddMinutes(5),
            FailedAttempts = 0,
            Status = "pending"
        };

        _context.CaregiverLinks.Add(link);
        await _context.SaveChangesAsync();

        var response = new CaregiverLinkResponse(
            link.Id,
            link.PatientId,
            link.CaregiverUserId,
            link.PairingCode,
            link.CodeExpiresAt,
            link.FailedAttempts,
            link.Status);

        return CreatedAtAction(nameof(GetByPatient), new { patientId = link.PatientId }, response);
    }

    [HttpPatch("caregiver/links/{id:guid}/status")]
    public async Task<ActionResult<CaregiverLinkResponse>> UpdateStatus(
        Guid id,
        UpdateCaregiverLinkStatusRequest request)
    {
        if (!AllowedValues.CaregiverLinkStatuses.Contains(request.Status))
            return BadRequest("Status is not valid.");

        var userId = User.GetUserId();
        var link = await _context.CaregiverLinks
            .FirstOrDefaultAsync(x => x.Id == id && (x.PatientId == userId || User.IsInRole("admin")));

        if (link is null)
            return NotFound();

        link.Status = request.Status;
        await _context.SaveChangesAsync();

        var response = new CaregiverLinkResponse(
            link.Id,
            link.PatientId,
            link.CaregiverUserId,
            link.PairingCode,
            link.CodeExpiresAt,
            link.FailedAttempts,
            link.Status);

        return Ok(response);
    }

    [HttpDelete("caregiver/links/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.GetUserId();
        var link = await _context.CaregiverLinks
            .FirstOrDefaultAsync(x => x.Id == id && (x.PatientId == userId || User.IsInRole("admin")));

        if (link is null)
            return NotFound();

        _context.CaregiverLinks.Remove(link);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "caregiver")]
    [HttpPost("caregiver/links/join")]
    public async Task<ActionResult<CaregiverLinkResponse>> Join(JoinCaregiverLinkRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PairingCode))
            return BadRequest("Pairing code is required.");

        var userId = User.GetUserId();

        var link = await _context.CaregiverLinks
            .FirstOrDefaultAsync(x => x.PairingCode == request.PairingCode && x.Status == "pending");

        if (link is null)
            return NotFound("Pairing code is not valid.");

        if (link.CodeExpiresAt is DateTime expires && expires < DateTime.UtcNow)
            return BadRequest("Pairing code has expired.");

        if (link.CaregiverUserId.HasValue && link.CaregiverUserId.Value != userId)
            return Conflict("Pairing code already used.");

        link.CaregiverUserId = userId;
        link.Status = "active";

        await _context.SaveChangesAsync();

        var response = new CaregiverLinkResponse(
            link.Id,
            link.PatientId,
            link.CaregiverUserId,
            link.PairingCode,
            link.CodeExpiresAt,
            link.FailedAttempts,
            link.Status);

        return Ok(response);
    }
}
public record JoinCaregiverLinkRequest(string PairingCode);