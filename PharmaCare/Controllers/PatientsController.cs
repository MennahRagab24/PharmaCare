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
[Authorize(Roles = "patient,caregiver,admin")]
public class PatientsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public PatientsController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [Authorize(Roles = "admin")]
    [HttpGet("patients")]
    public async Task<ActionResult<IEnumerable<PatientResponse>>> GetAll()
    {
        var patients = await _context.Patients
            .AsNoTracking()
            .Select(p => new PatientResponse(
                p.UserId,
                p.Language,
                p.BirthDate,
                p.AccessibilityMode,
                p.AddressLine,
                p.Latitude,
                p.Longitude,
                p.NotifyBrowser,
                p.NotifyEmail))
            .ToListAsync();

        return Ok(patients);
    }

    [HttpGet("patients/{userId:guid}")]
    public async Task<ActionResult<PatientResponse>> GetById(Guid userId)
    {
        var viewerId = User.GetUserId();
        if (!User.IsInRole("admin") && viewerId != userId && !await _access.IsActiveCaregiverAsync(viewerId, userId))
            return Forbid();

        var patient = await _context.Patients
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new PatientResponse(
                p.UserId,
                p.Language,
                p.BirthDate,
                p.AccessibilityMode,
                p.AddressLine,
                p.Latitude,
                p.Longitude,
                p.NotifyBrowser,
                p.NotifyEmail))
            .FirstOrDefaultAsync();

        if (patient is null)
            return NotFound();

        return Ok(patient);
    }

    [Authorize(Roles = "patient")]
    [HttpPost("patients")]
    public async Task<ActionResult<PatientResponse>> Create(CreatePatientRequest request)
    {
        if (request.UserId != User.GetUserId())
            return Forbid();

        if (!AllowedValues.Languages.Contains(request.Language))
            return BadRequest("Language is not valid.");

        var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId);
        if (!userExists)
            return BadRequest("User does not exist.");

        var alreadyExists = await _context.Patients.AnyAsync(p => p.UserId == request.UserId);
        if (alreadyExists)
            return Conflict("Patient profile already exists for this user.");

        var patient = new Patient
        {
            UserId = request.UserId,
            Language = request.Language,
            BirthDate = request.BirthDate,
            AccessibilityMode = request.AccessibilityMode,
            AddressLine = request.AddressLine,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            NotifyBrowser = request.NotifyBrowser,
            NotifyEmail = request.NotifyEmail
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        var response = new PatientResponse(
            patient.UserId,
            patient.Language,
            patient.BirthDate,
            patient.AccessibilityMode,
            patient.AddressLine,
            patient.Latitude,
            patient.Longitude,
            patient.NotifyBrowser,
            patient.NotifyEmail);

        return CreatedAtAction(nameof(GetById), new { userId = patient.UserId }, response);
    }

    [HttpPut("patients/{userId:guid}")]
    public async Task<ActionResult<PatientResponse>> Update(Guid userId, UpdatePatientRequest request)
    {
        if (!User.IsInRole("patient") || userId != User.GetUserId())
            return Forbid();

        if (!AllowedValues.Languages.Contains(request.Language))
            return BadRequest("Language is not valid.");

        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (patient is null)
            return NotFound();

        patient.Language = request.Language;
        patient.BirthDate = request.BirthDate;
        patient.AccessibilityMode = request.AccessibilityMode;
        patient.AddressLine = request.AddressLine;
        patient.Latitude = request.Latitude;
        patient.Longitude = request.Longitude;
        patient.NotifyBrowser = request.NotifyBrowser;
        patient.NotifyEmail = request.NotifyEmail;

        await _context.SaveChangesAsync();

        var response = new PatientResponse(
            patient.UserId,
            patient.Language,
            patient.BirthDate,
            patient.AccessibilityMode,
            patient.AddressLine,
            patient.Latitude,
            patient.Longitude,
            patient.NotifyBrowser,
            patient.NotifyEmail);

        return Ok(response);
    }
    [HttpDelete("patients/{userId:guid}")]
    public async Task<IActionResult> Delete(Guid userId)
    {
        if (!User.IsOwnerOrAdmin(userId))
            return Forbid();

        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (patient is null)
            return NotFound();

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}