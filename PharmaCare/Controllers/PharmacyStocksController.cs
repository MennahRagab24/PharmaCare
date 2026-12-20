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
public class PharmacyStocksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public PharmacyStocksController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [HttpGet("pharmacies/{pharmacyId:guid}/stock")]
    public async Task<ActionResult<IEnumerable<PharmacyStockResponse>>> GetByPharmacy(Guid pharmacyId)
    {
        if (!User.IsInRole("admin") && !await _access.OwnsPharmacyAsync(User.GetUserId(), pharmacyId))
            return Forbid();

        var stocks = await _context.PharmacyStocks
            .AsNoTracking()
            .Where(s => s.PharmacyId == pharmacyId)
            .Select(s => new PharmacyStockResponse(
                s.PharmacyId,
                s.MedicineId,
                s.Quantity))
            .ToListAsync();

        return Ok(stocks);
    }

    [Authorize(Roles = "pharmacist")]
    [HttpPut("pharmacy/stock")]
    public async Task<ActionResult<PharmacyStockResponse>> UpsertStock(UpsertPharmacyStockRequest request)
    {
        if (!await _access.OwnsPharmacyAsync(User.GetUserId(), request.PharmacyId))
            return Forbid();

        var pharmacyExists = await _context.Pharmacies.AnyAsync(p => p.Id == request.PharmacyId);
        if (!pharmacyExists)
            return BadRequest("Pharmacy does not exist.");

        var medicineExists = await _context.Medicines.AnyAsync(m => m.Id == request.MedicineId);
        if (!medicineExists)
            return BadRequest("Medicine does not exist.");

        var stock = await _context.PharmacyStocks
            .FirstOrDefaultAsync(s => s.PharmacyId == request.PharmacyId && s.MedicineId == request.MedicineId);

        if (stock is null)
        {
            stock = new PharmacyStock
            {
                PharmacyId = request.PharmacyId,
                MedicineId = request.MedicineId,
                Quantity = request.Quantity
            };
            _context.PharmacyStocks.Add(stock);
        }
        else
        {
            stock.Quantity = request.Quantity;
        }

        await _context.SaveChangesAsync();

        var response = new PharmacyStockResponse(
            stock.PharmacyId,
            stock.MedicineId,
            stock.Quantity);

        return Ok(response);
    }
}