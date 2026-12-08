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
public class MedicineRequestsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;
    private readonly FileStorage _storage;

    public MedicineRequestsController(AppDbContext context, AccessChecker access, FileStorage storage)
    {
        _context = context;
        _access = access;
        _storage = storage;
    }

    [HttpGet("requests")]
    public async Task<ActionResult<IEnumerable<MedicineRequestResponse>>> GetAll(
        [FromQuery] Guid? patientId,
        [FromQuery] string? status)
    {
        var query = _context.MedicineRequests.AsNoTracking().AsQueryable();
        var userId = User.GetUserId();

        if (User.IsInRole("patient"))
            query = query.Where(r => r.PatientId == userId);
        else if (User.IsInRole("pharmacist"))
            query = query.Where(r => r.Broadcasts.Any(b => b.Pharmacy.OwnerUserId == userId));

        if (patientId.HasValue)
            query = query.Where(r => r.PatientId == patientId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status);

        var requests = await query
            .Select(r => new MedicineRequestResponse(
                r.Id,
                r.PatientId,
                r.Source,
                r.PrescriptionImageUrl,
                r.Status,
                r.CurrentRadiusKm,
                r.CreatedAt))
            .ToListAsync();

        return Ok(requests);
    }

    [HttpGet("requests/{id:guid}")]
    public async Task<ActionResult<MedicineRequestResponse>> GetById(Guid id)
    {
        if (!await _access.CanViewRequestAsync(User, id))
            return NotFound();

        var request = await _context.MedicineRequests
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new MedicineRequestResponse(
                r.Id,
                r.PatientId,
                r.Source,
                r.PrescriptionImageUrl,
                r.Status,
                r.CurrentRadiusKm,
                r.CreatedAt))
            .FirstOrDefaultAsync();

        if (request is null)
            return NotFound();

        return Ok(request);
    }

    [Authorize(Roles = "patient")]
    [HttpPost("requests/prescription-image")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<UploadResponse>> UploadPrescription(IFormFile file)
    {
        var (url, error) = await _storage.SaveAsync(file, "prescriptions", User.GetUserId());
        if (url is null)
            return BadRequest(error);

        return Ok(new UploadResponse(url));
    }

    [Authorize(Roles = "patient")]
    [HttpPost("requests")]
    public async Task<ActionResult<MedicineRequestResponse>> Create(CreateMedicineRequestDto request)
    {
        if (request.PatientId != User.GetUserId())
            return Forbid();

        if (!string.IsNullOrWhiteSpace(request.PrescriptionImageUrl)
            && !request.PrescriptionImageUrl.StartsWith($"/api/v1/files/prescriptions/{request.PatientId:N}_"))
            return BadRequest("Prescription image must be uploaded through the prescription-image endpoint.");

        var patientExists = await _context.Patients.AnyAsync(p => p.UserId == request.PatientId);
        if (!patientExists)
            return BadRequest("Patient does not exist.");

        if (!AllowedValues.RequestSources.Contains(request.Source))
            return BadRequest("Source is not valid.");

        if (request.Source == "prescription_photo" && string.IsNullOrWhiteSpace(request.PrescriptionImageUrl))
            return BadRequest("Prescription image is required for prescription_photo requests.");

        if (request.CurrentRadiusKm <= 0)
            return BadRequest("Radius must be greater than zero.");

        var entity = new MedicineRequest
        {
            Id = Guid.NewGuid(),
            PatientId = request.PatientId,
            Source = request.Source,
            PrescriptionImageUrl = request.PrescriptionImageUrl,
            Status = "broadcasting",
            CurrentRadiusKm = request.CurrentRadiusKm,
            CreatedAt = DateTime.UtcNow
        };

        _context.MedicineRequests.Add(entity);
        await _context.SaveChangesAsync();

        var response = new MedicineRequestResponse(
            entity.Id,
            entity.PatientId,
            entity.Source,
            entity.PrescriptionImageUrl,
            entity.Status,
            entity.CurrentRadiusKm,
            entity.CreatedAt);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, response);
    }

    [Authorize(Roles = "patient,admin")]
    [HttpPatch("requests/{id:guid}/status")]
    public async Task<ActionResult<MedicineRequestResponse>> UpdateStatus(
        Guid id,
        UpdateMedicineRequestStatusDto request)
    {
        if (!AllowedValues.RequestStatuses.Contains(request.Status))
            return BadRequest("Status is not valid.");

        if (User.IsInRole("patient") && request.Status != "cancelled")
            return Forbid();

        var userId = User.GetUserId();
        var entity = await _context.MedicineRequests
            .FirstOrDefaultAsync(r => r.Id == id && (r.PatientId == userId || User.IsInRole("admin")));

        if (entity is null)
            return NotFound();

        entity.Status = request.Status;
        await _context.SaveChangesAsync();

        var response = new MedicineRequestResponse(
            entity.Id,
            entity.PatientId,
            entity.Source,
            entity.PrescriptionImageUrl,
            entity.Status,
            entity.CurrentRadiusKm,
            entity.CreatedAt);

        return Ok(response);
    }
}