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
public class MedicinesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MedicinesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("medicines")]
    public async Task<ActionResult<IEnumerable<MedicineResponse>>> GetAll([FromQuery] string? search)
    {
        var query = _context.Medicines.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(m =>
                m.NameAr.Contains(term) ||
                m.NameEn.Contains(term) ||
                (m.GenericName != null && m.GenericName.Contains(term)));
        }

        var medicines = await query
            .Select(m => new MedicineResponse(
                m.Id,
                m.NameAr,
                m.NameEn,
                m.GenericName,
                m.Form,
                m.Strength))
            .ToListAsync();

        return Ok(medicines);
    }

    [HttpGet("medicines/{id:guid}")]
    public async Task<ActionResult<MedicineResponse>> GetById(Guid id)
    {
        var medicine = await _context.Medicines
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MedicineResponse(
                m.Id,
                m.NameAr,
                m.NameEn,
                m.GenericName,
                m.Form,
                m.Strength))
            .FirstOrDefaultAsync();

        if (medicine is null)
            return NotFound();

        return Ok(medicine);
    }

    [Authorize(Roles = "pharmacist,admin")]
    [HttpPost("medicines")]
    public async Task<ActionResult<MedicineResponse>> Create(CreateMedicineRequest request)
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            GenericName = request.GenericName,
            Form = request.Form,
            Strength = request.Strength
        };

        _context.Medicines.Add(medicine);
        await _context.SaveChangesAsync();

        var response = new MedicineResponse(
            medicine.Id,
            medicine.NameAr,
            medicine.NameEn,
            medicine.GenericName,
            medicine.Form,
            medicine.Strength);

        return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, response);
    }
}