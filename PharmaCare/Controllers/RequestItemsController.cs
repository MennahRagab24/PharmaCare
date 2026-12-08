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
[Authorize]
public class RequestItemsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public RequestItemsController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [HttpGet("requests/{requestId:guid}/items")]
    public async Task<ActionResult<IEnumerable<RequestItemResponse>>> GetByRequest(Guid requestId)
    {
        if (!await _access.CanViewRequestAsync(User, requestId))
            return Forbid();

        var items = await _context.RequestItems
            .AsNoTracking()
            .Where(i => i.RequestId == requestId)
            .Select(i => new RequestItemResponse(
                i.Id,
                i.RequestId,
                i.MedicineId,
                i.FreeTextName,
                i.Quantity,
                i.OcrConfidence,
                i.ReviewStatus,
                i.ReviewedAt,
                i.ReviewedByUserId))
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "patient")]
    [HttpPost("requests/items")]
    public async Task<ActionResult<RequestItemResponse>> Create(CreateRequestItemRequest request)
    {
        var patientId = User.GetUserId();

        var requestExists = await _context.MedicineRequests
            .AnyAsync(r => r.Id == request.RequestId && r.PatientId == patientId);
        if (!requestExists)
            return BadRequest("Request does not exist.");

        if (request.MedicineId is null && string.IsNullOrWhiteSpace(request.FreeTextName))
            return BadRequest("Medicine or a free text name is required.");

        if (request.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");

        if (request.OcrConfidence is < 0 or > 1)
            return BadRequest("OCR confidence must be between 0 and 1.");

        if (request.MedicineId.HasValue)
        {
            var medicineExists = await _context.Medicines.AnyAsync(m => m.Id == request.MedicineId.Value);
            if (!medicineExists)
                return BadRequest("Medicine does not exist.");
        }

        var entity = new RequestItem
        {
            Id = Guid.NewGuid(),
            RequestId = request.RequestId,
            MedicineId = request.MedicineId,
            FreeTextName = request.FreeTextName?.Trim(),
            Quantity = request.Quantity,
            OcrConfidence = request.OcrConfidence,
            ReviewStatus = request.MedicineId.HasValue ? "auto" : "needs_review"
        };

        _context.RequestItems.Add(entity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByRequest), new { requestId = entity.RequestId }, ToResponse(entity));
    }

    [Authorize(Roles = "pharmacist")]
    [HttpGet("pharmacy/review-queue")]
    public async Task<ActionResult<IEnumerable<RequestItemResponse>>> GetReviewQueue()
    {
        var userId = User.GetUserId();

        var items = await _context.RequestItems
            .AsNoTracking()
            .Where(i => i.ReviewStatus == "needs_review"
                        && i.Request.Broadcasts.Any(b => b.Pharmacy.OwnerUserId == userId))
            .Select(i => new RequestItemResponse(
                i.Id,
                i.RequestId,
                i.MedicineId,
                i.FreeTextName,
                i.Quantity,
                i.OcrConfidence,
                i.ReviewStatus,
                i.ReviewedAt,
                i.ReviewedByUserId))
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPatch("pharmacy/review-queue/{id:guid}")]
    [HttpPost("pharmacy/review-queue/{id:guid}")]
    public async Task<ActionResult<RequestItemResponse>> Review(Guid id, ReviewRequestItemRequest request)
    {
        var userId = User.GetUserId();

        var entity = await _context.RequestItems
            .FirstOrDefaultAsync(i => i.Id == id
                                      && i.Request.Broadcasts.Any(b => b.Pharmacy.OwnerUserId == userId));

        if (entity is null)
            return NotFound();

        if (request.MedicineId.HasValue)
        {
            var medicineExists = await _context.Medicines.AnyAsync(m => m.Id == request.MedicineId.Value);
            if (!medicineExists)
                return BadRequest("Medicine does not exist.");

            entity.MedicineId = request.MedicineId;
        }

        if (!string.IsNullOrWhiteSpace(request.FreeTextName))
            entity.FreeTextName = request.FreeTextName.Trim();

        if (entity.MedicineId is null && string.IsNullOrWhiteSpace(entity.FreeTextName))
            return BadRequest("Medicine or a free text name is required.");

        entity.ReviewStatus = "confirmed";
        entity.ReviewedAt = DateTime.UtcNow;
        entity.ReviewedByUserId = userId;
        await _context.SaveChangesAsync();

        return Ok(ToResponse(entity));
    }

    private static RequestItemResponse ToResponse(RequestItem i)
    {
        return new RequestItemResponse(
            i.Id,
            i.RequestId,
            i.MedicineId,
            i.FreeTextName,
            i.Quantity,
            i.OcrConfidence,
            i.ReviewStatus,
            i.ReviewedAt,
            i.ReviewedByUserId);
    }
}
