using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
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
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotificationsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("notifications/user/{userId:guid}")]
    public async Task<ActionResult<IEnumerable<NotificationResponse>>> GetByUser(
        Guid userId,
        [FromQuery] bool? unreadOnly)
    {
        if (!User.IsOwnerOrAdmin(userId))
            return Forbid();

        var query = _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId);

        if (unreadOnly == true)
            query = query.Where(n => n.ReadAt == null);

        var notifications = await query
            .OrderByDescending(n => n.SentAt)
            .Select(n => new NotificationResponse(
                n.Id,
                n.UserId,
                n.Type,
                n.Payload,
                n.SentAt,
                n.ReadAt))
            .ToListAsync();

        return Ok(notifications);
    }

    [Authorize(Roles = "admin")]
    [HttpPost("notifications")]
    public async Task<ActionResult<NotificationResponse>> Create(CreateNotificationRequest request)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId);
        if (!userExists)
            return BadRequest("User does not exist.");

        if (!AllowedValues.NotificationTypes.Contains(request.Type))
            return BadRequest("Type is not valid.");

        try
        {
            JsonDocument.Parse(request.Payload).Dispose();
        }
        catch (JsonException)
        {
            return BadRequest("Payload must be valid JSON.");
        }

        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Type = request.Type,
            Payload = request.Payload,
            SentAt = DateTime.UtcNow
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();

        var response = new NotificationResponse(
            notification.Id,
            notification.UserId,
            notification.Type,
            notification.Payload,
            notification.SentAt,
            notification.ReadAt);

        return CreatedAtAction(nameof(GetByUser), new { userId = notification.UserId }, response);
    }

    [HttpPatch("notifications/{id:guid}/read")]
    [HttpPost("notifications/{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var userId = User.GetUserId();
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (notification is null)
            return NotFound();

        notification.ReadAt ??= DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}