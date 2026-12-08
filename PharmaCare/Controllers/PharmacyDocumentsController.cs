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
[Authorize(Roles = "pharmacist,admin")]
public class PharmacyDocumentsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;
    private readonly FileStorage _storage;

    public PharmacyDocumentsController(AppDbContext context, AccessChecker access, FileStorage storage)
    {
        _context = context;
        _access = access;
        _storage = storage;
    }

    [HttpGet("pharmacies/{pharmacyId:guid}/documents")]
    public async Task<ActionResult<IEnumerable<PharmacyDocumentResponse>>> GetByPharmacy(Guid pharmacyId)
    {
        if (!User.IsInRole("admin") && !await _access.OwnsPharmacyAsync(User.GetUserId(), pharmacyId))
            return Forbid();

        var documents = await _context.PharmacyDocuments
            .AsNoTracking()
            .Where(d => d.PharmacyId == pharmacyId)
            .Select(d => new PharmacyDocumentResponse(d.Id, d.PharmacyId, d.DocType, d.FileUrl))
            .ToListAsync();

        return Ok(documents);
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPost("pharmacy/me/documents")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PharmacyDocumentResponse>> Upload([FromForm] UploadPharmacyDocumentRequest request)
    {
        var userId = User.GetUserId();

        if (!await _access.OwnsPharmacyAsync(userId, request.PharmacyId))
            return BadRequest("Pharmacy does not exist.");

        if (!AllowedValues.DocTypes.Contains(request.DocType))
            return BadRequest("Document type is not valid.");

        var exists = await _context.PharmacyDocuments
            .AnyAsync(d => d.PharmacyId == request.PharmacyId && d.DocType == request.DocType);
        if (exists)
            return Conflict("This document type is already uploaded. Delete it first to replace it.");

        var (url, error) = await _storage.SaveAsync(request.File, "pharmacy-documents", userId);
        if (url is null)
            return BadRequest(error);

        var entity = new PharmacyDocument
        {
            Id = Guid.NewGuid(),
            PharmacyId = request.PharmacyId,
            DocType = request.DocType,
            FileUrl = url
        };

        _context.PharmacyDocuments.Add(entity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByPharmacy), new { pharmacyId = entity.PharmacyId },
            new PharmacyDocumentResponse(entity.Id, entity.PharmacyId, entity.DocType, entity.FileUrl));
    }

    [Authorize(Roles = "pharmacist")]
    [HttpDelete("pharmacy/me/documents/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.GetUserId();

        var entity = await _context.PharmacyDocuments
            .FirstOrDefaultAsync(d => d.Id == id && d.Pharmacy.OwnerUserId == userId);

        if (entity is null)
            return NotFound();

        _context.PharmacyDocuments.Remove(entity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
