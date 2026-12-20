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
public class DoseEventsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public DoseEventsController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [HttpGet("dose-events")]
    public async Task<ActionResult<IEnumerable<DoseEventResponse>>> GetByDate(
        [FromQuery] DateOnly date,
        [FromQuery] Guid? patientId)
    {
        var target = await ResolvePatient(patientId);
        if (target is null)
            return Forbid();

        var from = date.ToDateTime(TimeOnly.MinValue);
        var to = from.AddDays(1);

        await EnsureDoseEvents(target.Value, date);

        var events = await _context.DoseEvents
            .AsNoTracking()
            .Where(e => e.Regimen.PatientId == target.Value && e.ScheduledAt >= from && e.ScheduledAt < to)
            .OrderBy(e => e.ScheduledAt)
            .Select(e => new DoseEventResponse(
                e.Id,
                e.RegimenId,
                e.Regimen.MedicineName,
                e.ScheduledAt,
                e.Status,
                e.RespondedAt))
            .ToListAsync();

        return Ok(events);
    }

    [Authorize(Roles = "patient")]
    [HttpPatch("dose-events/{id:guid}")]
    public async Task<ActionResult<DoseEventResponse>> Answer(Guid id, AnswerDoseEventRequest request)
    {
        if (request.Status != "taken" && request.Status != "skipped")
            return BadRequest("Status must be taken or skipped.");

        var patientId = User.GetUserId();

        var entity = await _context.DoseEvents
            .Include(e => e.Regimen)
            .FirstOrDefaultAsync(e => e.Id == id && e.Regimen.PatientId == patientId);

        if (entity is null)
            return NotFound();

        entity.Status = request.Status;
        entity.RespondedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new DoseEventResponse(
            entity.Id,
            entity.RegimenId,
            entity.Regimen.MedicineName,
            entity.ScheduledAt,
            entity.Status,
            entity.RespondedAt));
    }

    [HttpGet("patients/me/adherence")]
    public async Task<ActionResult<AdherenceResponse>> GetAdherence(
        [FromQuery] string period,
        [FromQuery] Guid? patientId)
    {
        if (period != "week" && period != "month")
            return BadRequest("Period must be week or month.");

        var target = await ResolvePatient(patientId);
        if (target is null)
            return Forbid();

        var now = DateTime.UtcNow;
        var from = period == "week" ? now.AddDays(-7) : now.AddMonths(-1);

        var counts = await _context.DoseEvents
            .AsNoTracking()
            .Where(e => e.Regimen.PatientId == target.Value && e.ScheduledAt >= from && e.ScheduledAt <= now)
            .GroupBy(e => e.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var taken = counts.FirstOrDefault(c => c.Status == "taken")?.Count ?? 0;
        var skipped = counts.FirstOrDefault(c => c.Status == "skipped")?.Count ?? 0;
        var missed = counts.FirstOrDefault(c => c.Status == "missed")?.Count ?? 0;
        var total = taken + skipped + missed;
        var rate = total == 0 ? 0 : Math.Round(taken * 100m / total, 1);

        return Ok(new AdherenceResponse(period, taken, skipped, missed, total, rate));
    }

    private async Task<Guid?> ResolvePatient(Guid? patientId)
    {
        var userId = User.GetUserId();

        if (User.IsInRole("patient"))
            return patientId is null || patientId == userId ? userId : null;

        if (patientId is null)
            return null;

        if (User.IsInRole("admin"))
            return patientId;

        return await _access.IsActiveCaregiverAsync(userId, patientId.Value) ? patientId : null;
    }

    private async Task EnsureDoseEvents(Guid patientId, DateOnly date)
    {
        var isoDay = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
        var from = date.ToDateTime(TimeOnly.MinValue);
        var to = from.AddDays(1);

        var schedules = await _context.RegimenSchedules
            .AsNoTracking()
            .Where(s => s.Regimen.PatientId == patientId && s.Regimen.IsActive)
            .Select(s => new { s.RegimenId, s.TimeOfDay, s.DaysOfWeek })
            .ToListAsync();

        var existing = await _context.DoseEvents
            .AsNoTracking()
            .Where(e => e.Regimen.PatientId == patientId && e.ScheduledAt >= from && e.ScheduledAt < to)
            .Select(e => new { e.RegimenId, e.ScheduledAt })
            .ToListAsync();

        var added = false;
        foreach (var s in schedules)
        {
            var days = s.DaysOfWeek.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse);
            if (!days.Contains(isoDay))
                continue;

            var scheduledAt = date.ToDateTime(s.TimeOfDay);
            if (existing.Any(e => e.RegimenId == s.RegimenId && e.ScheduledAt == scheduledAt))
                continue;

            _context.DoseEvents.Add(new DoseEvent
            {
                Id = Guid.NewGuid(),
                RegimenId = s.RegimenId,
                ScheduledAt = scheduledAt,
                Status = "pending"
            });
            added = true;
        }

        if (added)
            await _context.SaveChangesAsync();
    }
}
