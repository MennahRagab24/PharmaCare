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
[Authorize(Roles = "patient,pharmacist")]
public class OrderMessagesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AccessChecker _access;

    public OrderMessagesController(AppDbContext context, AccessChecker access)
    {
        _context = context;
        _access = access;
    }

    [HttpGet("orders/{orderId:guid}/messages")]
    public async Task<ActionResult<IEnumerable<OrderMessageResponse>>> GetByOrder(Guid orderId)
    {
        var sender = await GetSenderRole(orderId);
        if (sender is null)
            return NotFound();

        var messages = await _context.OrderMessages
            .AsNoTracking()
            .Where(m => m.OrderId == orderId)
            .OrderBy(m => m.SentAt)
            .Select(m => new OrderMessageResponse(
                m.Id,
                m.OrderId,
                m.Sender,
                m.Content,
                m.SentAt))
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost("orders/messages")]
    public async Task<ActionResult<OrderMessageResponse>> Create(CreateOrderMessageRequest request)
    {
        var sender = await GetSenderRole(request.OrderId);
        if (sender is null)
            return BadRequest("Order does not exist.");

        if (!AllowedValues.OrderMessageSenders.Contains(request.Sender) || request.Sender != sender)
            return BadRequest("Sender is not valid.");

        var message = new OrderMessage
        {
            Id = Guid.NewGuid(),
            OrderId = request.OrderId,
            Sender = request.Sender,
            Content = request.Content,
            SentAt = DateTime.UtcNow
        };

        _context.OrderMessages.Add(message);
        await _context.SaveChangesAsync();

        var response = new OrderMessageResponse(
            message.Id,
            message.OrderId,
            message.Sender,
            message.Content,
            message.SentAt);

        return CreatedAtAction(nameof(GetByOrder), new { orderId = message.OrderId }, response);
    }

    private async Task<string?> GetSenderRole(Guid orderId)
    {
        var userId = User.GetUserId();

        if (User.IsInRole("patient"))
        {
            var isPatient = await _context.Orders.AnyAsync(o => o.Id == orderId && o.PatientId == userId);
            return isPatient ? "patient" : null;
        }

        var isPharmacist = await _context.Orders.AnyAsync(o => o.Id == orderId && o.Pharmacy.OwnerUserId == userId);
        return isPharmacist ? "pharmacist" : null;
    }
}
