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
[Authorize(Roles = "patient")]
public class RegimensController : ControllerBase
{
    private readonly AppDbContext _context;

    public RegimensController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("regimens")]
    public async Task<ActionResult<IEnumerable<RegimenResponse>>> GetMine()
    {
        var patientId = User.GetUserId();

        var regimens = await _context.Regimens
            .AsNoTracking()
            .Include(r => r.Schedules)
            .Where(r => r.PatientId == patientId)
            .ToListAsync();

        return Ok(regimens.Select(ToResponse));
    }

    [HttpPost("regimens")]
    public async Task<ActionResult<RegimenResponse>> Create(RegimenRequest request)
    {
        var patientId = User.GetUserId();

        var patientExists = await _context.Patients.AnyAsync(p => p.UserId == patientId);
        if (!patientExists)
            return BadRequest("Patient profile does not exist.");

        var error = await Validate(request);
        if (error is not null)
            return BadRequest(error);

        var regimen = new Regimen
        {
            Id = Guid.NewGuid(),
            PatientId = patientId
        };
        Apply(regimen, request);

        _context.Regimens.Add(regimen);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMine), ToResponse(regimen));
    }

    [HttpPut("regimens/{id:guid}")]
    public async Task<ActionResult<RegimenResponse>> Update(Guid id, RegimenRequest request)
    {
        var patientId = User.GetUserId();

        var regimen = await _context.Regimens
            .Include(r => r.Schedules)
            .FirstOrDefaultAsync(r => r.Id == id && r.PatientId == patientId);

        if (regimen is null)
            return NotFound();

        var error = await Validate(request);
        if (error is not null)
            return BadRequest(error);

        _context.RegimenSchedules.RemoveRange(regimen.Schedules);
        regimen.Schedules.Clear();
        Apply(regimen, request);

        await _context.SaveChangesAsync();

        return Ok(ToResponse(regimen));
    }

    [HttpDelete("regimens/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var patientId = User.GetUserId();

        var regimen = await _context.Regimens
            .FirstOrDefaultAsync(r => r.Id == id && r.PatientId == patientId);

        if (regimen is null)
            return NotFound();

        _context.Regimens.Remove(regimen);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("regimens/{id:guid}/refill")]
    public async Task<ActionResult<MedicineRequestResponse>> Refill(Guid id)
    {
        var patientId = User.GetUserId();

        var regimen = await _context.Regimens
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.PatientId == patientId);

        if (regimen is null)
            return NotFound();

        var entity = new MedicineRequest
        {
            Id = Guid.NewGuid(),
            PatientId = patientId,
            Source = "text",
            Status = "broadcasting",
            CurrentRadiusKm = 5,
            CreatedAt = DateTime.UtcNow
        };
        entity.Items.Add(new RequestItem
        {
            Id = Guid.NewGuid(),
            MedicineId = regimen.MedicineId,
            FreeTextName = regimen.MedicineName,
            Quantity = 1,
            ReviewStatus = "auto"
        });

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

        return CreatedAtAction("GetById", "MedicineRequests", new { id = entity.Id }, response);
    }

    private async Task<string?> Validate(RegimenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MedicineName))
            return "Medicine name is required.";

        if (request.StockQuantity < 0 || request.RefillThreshold < 0)
            return "Stock quantity and refill threshold cannot be negative.";

        if (request.Schedule is null || request.Schedule.Count == 0)
            return "At least one schedule time is required.";

        foreach (var item in request.Schedule)
        {
            if (!TimeOnly.TryParse(item.TimeOfDay, out _))
                return "Time of day is not valid. Use HH:mm.";

            if (item.DaysOfWeek is not null && item.DaysOfWeek.Any(d => d < 1 || d > 7))
                return "Days of week must be between 1 and 7.";
        }

        if (request.MedicineId.HasValue)
        {
            var medicineExists = await _context.Medicines.AnyAsync(m => m.Id == request.MedicineId.Value);
            if (!medicineExists)
                return "Medicine does not exist.";
        }

        return null;
    }

    private static void Apply(Regimen regimen, RegimenRequest request)
    {
        regimen.MedicineId = request.MedicineId;
        regimen.MedicineName = request.MedicineName.Trim();
        regimen.Instructions = request.InstructionsText;
        regimen.PhotoUrl = request.PhotoUrl;
        regimen.VoiceNoteUrl = request.VoiceNoteUrl;
        regimen.StockQuantity = request.StockQuantity;
        regimen.RefillThreshold = request.RefillThreshold;

        foreach (var item in request.Schedule)
        {
            var days = item.DaysOfWeek is { Length: > 0 }
                ? item.DaysOfWeek.Distinct().Order()
                : Enumerable.Range(1, 7);

            regimen.Schedules.Add(new RegimenSchedule
            {
                Id = Guid.NewGuid(),
                TimeOfDay = TimeOnly.Parse(item.TimeOfDay),
                DaysOfWeek = string.Join(",", days)
            });
        }
    }

    private static RegimenResponse ToResponse(Regimen r)
    {
        var schedule = r.Schedules
            .OrderBy(s => s.TimeOfDay)
            .Select(s => new RegimenScheduleDto(
                s.TimeOfDay.ToString("HH:mm"),
                s.DaysOfWeek.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray()))
            .ToList();

        return new RegimenResponse(
            r.Id,
            r.MedicineId,
            r.MedicineName,
            r.Instructions,
            r.PhotoUrl,
            r.VoiceNoteUrl,
            r.StockQuantity,
            r.RefillThreshold,
            r.IsActive,
            schedule);
    }
}
