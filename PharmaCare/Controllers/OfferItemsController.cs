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
public class OfferItemsController : ControllerBase
{
    private readonly AppDbContext _context;

    public OfferItemsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("offers/{offerId:guid}/items")]
    public async Task<ActionResult<IEnumerable<OfferItemResponse>>> GetByOffer(Guid offerId)
    {
        var userId = User.GetUserId();

        var offer = await _context.PharmacyOffers
            .AsNoTracking()
            .Where(o => o.Id == offerId)
            .Select(o => new { o.Request.PatientId, PharmacyOwnerId = o.Pharmacy.OwnerUserId })
            .FirstOrDefaultAsync();

        if (offer is null)
            return NotFound();

        if (!User.IsInRole("admin") && offer.PatientId != userId && offer.PharmacyOwnerId != userId)
            return Forbid();

        var items = await _context.OfferItems
            .AsNoTracking()
            .Where(i => i.OfferId == offerId)
            .Select(i => new OfferItemResponse(
                i.Id,
                i.OfferId,
                i.RequestItemId,
                i.Available,
                i.UnitPrice,
                i.SubstituteMedicineId))
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPost("offers/items")]
    public async Task<ActionResult<OfferItemResponse>> Create(CreateOfferItemRequest request)
    {
        var userId = User.GetUserId();

        var offer = await _context.PharmacyOffers
            .AsNoTracking()
            .Where(o => o.Id == request.OfferId && o.Pharmacy.OwnerUserId == userId)
            .Select(o => new { o.RequestId })
            .FirstOrDefaultAsync();

        if (offer is null)
            return BadRequest("Offer does not exist.");

        var itemBelongs = await _context.RequestItems
            .AnyAsync(i => i.Id == request.RequestItemId && i.RequestId == offer.RequestId);
        if (!itemBelongs)
            return BadRequest("Request item does not belong to this offer's request.");

        var duplicate = await _context.OfferItems
            .AnyAsync(i => i.OfferId == request.OfferId && i.RequestItemId == request.RequestItemId);
        if (duplicate)
            return Conflict("This request item already has an answer in the offer.");

        if (request.Available && request.UnitPrice is null)
            return BadRequest("Unit price is required when the item is available.");

        if (request.UnitPrice < 0)
            return BadRequest("Unit price cannot be negative.");

        if (request.SubstituteMedicineId.HasValue)
        {
            var medicineExists = await _context.Medicines.AnyAsync(m => m.Id == request.SubstituteMedicineId.Value);
            if (!medicineExists)
                return BadRequest("Substitute medicine does not exist.");
        }

        var entity = new OfferItem
        {
            Id = Guid.NewGuid(),
            OfferId = request.OfferId,
            RequestItemId = request.RequestItemId,
            Available = request.Available,
            UnitPrice = request.UnitPrice,
            SubstituteMedicineId = request.SubstituteMedicineId
        };

        _context.OfferItems.Add(entity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetByOffer), new { offerId = entity.OfferId }, new OfferItemResponse(
            entity.Id,
            entity.OfferId,
            entity.RequestItemId,
            entity.Available,
            entity.UnitPrice,
            entity.SubstituteMedicineId));
    }
}
