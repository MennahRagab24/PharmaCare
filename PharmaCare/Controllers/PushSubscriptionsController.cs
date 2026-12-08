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
public class PushSubscriptionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PushSubscriptionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("notifications/push-subscriptions")]
    public async Task<ActionResult<PushSubscriptionResponse>> Create(CreatePushSubscriptionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Endpoint) || request.Endpoint.Length > 500)
            return BadRequest("Endpoint is not valid.");

        if (string.IsNullOrWhiteSpace(request.Keys?.P256dh) || request.Keys.P256dh.Length > 200
            || string.IsNullOrWhiteSpace(request.Keys.Auth) || request.Keys.Auth.Length > 100)
            return BadRequest("Keys are not valid.");

        var userId = User.GetUserId();
        var userAgent = Request.Headers.UserAgent.ToString();
        if (userAgent.Length > 200)
            userAgent = userAgent[..200];

        var entity = await _context.PushSubscriptions
            .FirstOrDefaultAsync(s => s.Endpoint == request.Endpoint);

        if (entity is null)
        {
            entity = new PushSubscription
            {
                Id = Guid.NewGuid(),
                Endpoint = request.Endpoint
            };
            _context.PushSubscriptions.Add(entity);
        }

        entity.UserId = userId;
        entity.P256dhKey = request.Keys.P256dh;
        entity.AuthKey = request.Keys.Auth;
        entity.UserAgent = userAgent.Length == 0 ? null : userAgent;

        await _context.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, new PushSubscriptionResponse(entity.Id));
    }

    [HttpDelete("notifications/push-subscriptions/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = User.GetUserId();

        var entity = await _context.PushSubscriptions
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (entity is null)
            return NotFound();

        _context.PushSubscriptions.Remove(entity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
