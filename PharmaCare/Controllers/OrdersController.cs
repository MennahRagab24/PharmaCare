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
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("orders")]
    [HttpGet("pharmacy/orders")]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAll(
        [FromQuery] Guid? patientId,
        [FromQuery] Guid? pharmacyId,
        [FromQuery] string? status)
    {
        var query = _context.Orders.AsNoTracking().AsQueryable();
        var userId = User.GetUserId();

        if (User.IsInRole("patient"))
            query = query.Where(o => o.PatientId == userId);
        else if (User.IsInRole("pharmacist"))
            query = query.Where(o => o.Pharmacy.OwnerUserId == userId);

        if (patientId.HasValue)
            query = query.Where(o => o.PatientId == patientId.Value);

        if (pharmacyId.HasValue)
            query = query.Where(o => o.PharmacyId == pharmacyId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status);

        var orders = await query
            .Select(o => new OrderResponse(
                o.Id,
                o.OfferId,
                o.PatientId,
                o.PharmacyId,
                o.Fulfillment,
                o.Status,
                o.TotalPrice,
                o.CreatedAt,
                o.DeliveryAddressSnapshot))
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("orders/{id:guid}")]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id
                        && (User.IsInRole("admin") || o.PatientId == User.GetUserId() || o.Pharmacy.OwnerUserId == User.GetUserId()))
            .Select(o => new OrderResponse(
                o.Id,
                o.OfferId,
                o.PatientId,
                o.PharmacyId,
                o.Fulfillment,
                o.Status,
                o.TotalPrice,
                o.CreatedAt,
                o.DeliveryAddressSnapshot))
            .FirstOrDefaultAsync();

        if (order is null)
            return NotFound();

        return Ok(order);
    }

    [Authorize(Roles = "patient")]
    [HttpPost("orders")]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request)
    {
        if (request.PatientId != User.GetUserId())
            return Forbid();

        if (!AllowedValues.Fulfillments.Contains(request.Fulfillment))
            return BadRequest("Fulfillment is not valid.");

        if (request.TotalPrice < 0)
            return BadRequest("Total price cannot be negative.");

        var offer = await _context.PharmacyOffers
            .AsNoTracking()
            .Where(o => o.Id == request.OfferId && o.Request.PatientId == request.PatientId)
            .Select(o => new { o.PharmacyId, o.TotalPrice, o.Status })
            .FirstOrDefaultAsync();
        if (offer is null)
            return BadRequest("Offer does not exist.");

        if (offer.Status != "accepted")
            return BadRequest("Offer must be accepted first.");

        var orderExists = await _context.Orders.AnyAsync(o => o.OfferId == request.OfferId);
        if (orderExists)
            return Conflict("An order already exists for this offer.");

        if (offer.PharmacyId != request.PharmacyId || offer.TotalPrice != request.TotalPrice)
            return BadRequest("Pharmacy and total price must match the offer.");

        var patientExists = await _context.Patients.AnyAsync(p => p.UserId == request.PatientId);
        if (!patientExists)
            return BadRequest("Patient does not exist.");

        var pharmacyExists = await _context.Pharmacies.AnyAsync(p => p.Id == request.PharmacyId);
        if (!pharmacyExists)
            return BadRequest("Pharmacy does not exist.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            OfferId = request.OfferId,
            PatientId = request.PatientId,
            PharmacyId = request.PharmacyId,
            Fulfillment = request.Fulfillment,
            Status = "confirmed",
            TotalPrice = request.TotalPrice,
            CreatedAt = DateTime.UtcNow,
            DeliveryAddressSnapshot = request.DeliveryAddressSnapshot
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        var response = new OrderResponse(
            order.Id,
            order.OfferId,
            order.PatientId,
            order.PharmacyId,
            order.Fulfillment,
            order.Status,
            order.TotalPrice,
            order.CreatedAt,
            order.DeliveryAddressSnapshot);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, response);
    }

    [HttpPatch("orders/{id:guid}/status")]
    [HttpPatch("pharmacy/orders/{id:guid}/status")]
    public async Task<ActionResult<OrderResponse>> UpdateStatus(Guid id, UpdateOrderStatusRequest request)
    {
        if (!AllowedValues.OrderStatuses.Contains(request.Status))
            return BadRequest("Status is not valid.");

        var userId = User.GetUserId();
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id
                                      && (User.IsInRole("admin")
                                          || o.Pharmacy.OwnerUserId == userId
                                          || (o.PatientId == userId && request.Status == "cancelled")));

        if (order is null)
            return NotFound();

        order.Status = request.Status;
        await _context.SaveChangesAsync();

        var response = new OrderResponse(
            order.Id,
            order.OfferId,
            order.PatientId,
            order.PharmacyId,
            order.Fulfillment,
            order.Status,
            order.TotalPrice,
            order.CreatedAt,
            order.DeliveryAddressSnapshot);

        return Ok(response);
    }
}