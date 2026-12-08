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
public class DoctorsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public DoctorsController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [HttpGet("doctors/patient/{patientId:guid}")]
    public async Task<ActionResult<IEnumerable<DoctorResponse>>> GetByPatient(Guid patientId)
    {
        if (!await CanViewPatient(patientId))
            return Forbid();

        var doctors = await _context.Doctors
            .AsNoTracking()
            .Where(d => d.PatientId == patientId)
            .Select(d => new DoctorResponse(
                d.Id,
                d.PatientId,
                d.Name,
                d.Specialty,
                d.Phone,
                d.ClinicAddress,
                d.Rating))
            .ToListAsync();

        return Ok(doctors);
    }

    [HttpPost("doctors")]
    public async Task<ActionResult<DoctorResponse>> CreateDoctor(CreateDoctorRequest request)
    {
        if (!User.IsInRole("patient") || request.PatientId != User.GetUserId())
            return Forbid();

        var patientExists = await _context.Patients.AnyAsync(p => p.UserId == request.PatientId);
        if (!patientExists)
            return BadRequest("Patient does not exist.");

        var doctor = new Doctor
        {
            Id = Guid.NewGuid(),
            PatientId = request.PatientId,
            Name = request.Name,
            Specialty = request.Specialty,
            Phone = request.Phone,
            ClinicAddress = request.ClinicAddress,
            Rating = request.Rating
        };

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        var response = new DoctorResponse(
            doctor.Id,
            doctor.PatientId,
            doctor.Name,
            doctor.Specialty,
            doctor.Phone,
            doctor.ClinicAddress,
            doctor.Rating);

        return CreatedAtAction(nameof(GetByPatient), new { patientId = doctor.PatientId }, response);
    }

    [HttpGet("doctors/{doctorId:guid}/notes")]
    public async Task<ActionResult<IEnumerable<DoctorNoteResponse>>> GetNotes(Guid doctorId)
    {
        var ownerId = await _context.Doctors
            .AsNoTracking()
            .Where(d => d.Id == doctorId)
            .Select(d => (Guid?)d.PatientId)
            .FirstOrDefaultAsync();

        if (ownerId is null)
            return NotFound();

        if (!await CanViewPatient(ownerId.Value))
            return Forbid();

        var notes = await _context.DoctorNotes
            .AsNoTracking()
            .Where(n => n.DoctorId == doctorId)
            .Select(n => new DoctorNoteResponse(
                n.Id,
                n.DoctorId,
                n.VisitDate,
                n.Note))
            .ToListAsync();

        return Ok(notes);
    }

    [HttpPost("doctors/notes")]
    public async Task<ActionResult<DoctorNoteResponse>> AddNote(CreateDoctorNoteRequest request)
    {
        var ownerId = await _context.Doctors
            .AsNoTracking()
            .Where(d => d.Id == request.DoctorId)
            .Select(d => (Guid?)d.PatientId)
            .FirstOrDefaultAsync();

        if (ownerId is not null && (!User.IsInRole("patient") || ownerId != User.GetUserId()))
            return Forbid();

        var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == request.DoctorId);
        if (!doctorExists)
            return BadRequest("Doctor does not exist.");

        var note = new DoctorNote
        {
            Id = Guid.NewGuid(),
            DoctorId = request.DoctorId,
            VisitDate = request.VisitDate,
            Note = request.Note
        };

        _context.DoctorNotes.Add(note);
        await _context.SaveChangesAsync();

        var response = new DoctorNoteResponse(
            note.Id,
            note.DoctorId,
            note.VisitDate,
            note.Note);

        return CreatedAtAction(nameof(GetNotes), new { doctorId = note.DoctorId }, response);
    }

    private async Task<bool> CanViewPatient(Guid patientId)
    {
        var userId = User.GetUserId();

        if (User.IsInRole("admin") || userId == patientId)
            return true;

        return User.IsInRole("caregiver") && await _access.IsActiveCaregiverAsync(userId, patientId);
    }
}
