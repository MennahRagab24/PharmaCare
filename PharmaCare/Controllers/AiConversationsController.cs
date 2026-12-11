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
[Authorize(Roles = "patient")]
public class AiConversationsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IAiService _ai;

    public AiConversationsController(AppDbContext context, IAiService ai)
    {
        _context = context;
        _ai = ai;
    }

    [HttpGet("assistant/conversations")]
    public async Task<ActionResult<IEnumerable<AiConversationResponse>>> GetMine([FromQuery] string? kind)
    {
        var patientId = User.GetUserId();

        var query = _context.AiConversations
            .AsNoTracking()
            .Where(c => c.PatientId == patientId);

        if (!string.IsNullOrWhiteSpace(kind))
            query = query.Where(c => c.Kind == kind);

        var conversations = await query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new AiConversationResponse(c.Id, c.PatientId, c.Kind, c.CreatedAt))
            .ToListAsync();

        return Ok(conversations);
    }

    [HttpPost("assistant/conversations")]
    public async Task<ActionResult<AiConversationResponse>> Create(CreateAiConversationRequest request)
    {
        if (!AllowedValues.AiKinds.Contains(request.Kind))
            return BadRequest("Kind is not valid.");

        var patientId = User.GetUserId();

        var patientExists = await _context.Patients.AnyAsync(p => p.UserId == patientId);
        if (!patientExists)
            return BadRequest("Patient profile does not exist.");

        var entity = new AiConversation
        {
            Id = Guid.NewGuid(),
            PatientId = patientId,
            Kind = request.Kind,
            CreatedAt = DateTime.UtcNow
        };

        _context.AiConversations.Add(entity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMessages), new { id = entity.Id },
            new AiConversationResponse(entity.Id, entity.PatientId, entity.Kind, entity.CreatedAt));
    }

    [HttpGet("assistant/conversations/{id:guid}/messages")]
    public async Task<ActionResult<IEnumerable<AiMessageResponse>>> GetMessages(Guid id)
    {
        var patientId = User.GetUserId();

        var owns = await _context.AiConversations.AnyAsync(c => c.Id == id && c.PatientId == patientId);
        if (!owns)
            return NotFound();

        var messages = await _context.AiMessages
            .AsNoTracking()
            .Where(m => m.ConversationId == id)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new AiMessageResponse(m.Id, m.ConversationId, m.Sender, m.Content, m.CreatedAt))
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost("assistant/conversations/{id:guid}/messages")]
    public async Task<ActionResult<AiMessageResponse>> AddMessage(Guid id, CreateAiMessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return BadRequest("Content is required.");

        var patientId = User.GetUserId();

        var owns = await _context.AiConversations.AnyAsync(c => c.Id == id && c.PatientId == patientId);
        if (!owns)
            return NotFound();

        var history = await _context.AiMessages
            .AsNoTracking()
            .Where(m => m.ConversationId == id)
            .OrderBy(m => m.CreatedAt)
            .Select(m => m.Content ?? string.Empty)
            .ToListAsync();

        var entity = new AiMessage
        {
            Id = Guid.NewGuid(),
            ConversationId = id,
            Sender = "patient",
            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.AiMessages.Add(entity);

        var stockRows = await _context.PharmacyStocks
             .AsNoTracking()
             .Where(s => s.Quantity > 0 && s.Pharmacy.ApprovalStatus == "active")
             .OrderBy(s => s.Pharmacy.Name)
             .Take(100)
             .Select(s => new { Pharmacy = s.Pharmacy.Name, Medicine = s.Medicine.NameAr, s.Quantity })
             .ToListAsync();

        var stockContext = stockRows.Count == 0
            ? null
            : "ستوك الصيدليات المتاحة دلوقتي:\n" +
              string.Join("\n", stockRows.Select(r => $"{r.Pharmacy}: {r.Medicine} - متاح {r.Quantity}"));

        var replyText = await _ai.GetReplyAsync(history, entity.Content, stockContext);

        var aiMessage = new AiMessage
        {
            Id = Guid.NewGuid(),
            ConversationId = id,
            Sender = "assistant",
            Content = replyText,
            CreatedAt = DateTime.UtcNow
        };

        _context.AiMessages.Add(aiMessage);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMessages), new { id },
            new AiMessageResponse(aiMessage.Id, aiMessage.ConversationId, aiMessage.Sender, aiMessage.Content, aiMessage.CreatedAt));
    }

    [HttpPost("assistant/conversations/{id:guid}/prescription")]
    [RequestSizeLimit(8_000_000)]
    public async Task<ActionResult<AiMessageResponse>> ReadPrescription(Guid id, IFormFile image)
    {
        if (image is null || image.Length == 0)
            return BadRequest("Image is required.");

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp", "image/heic" };
        if (!allowedTypes.Contains(image.ContentType))
            return BadRequest("Image must be jpeg, png, webp or heic.");

        var patientId = User.GetUserId();

        var owns = await _context.AiConversations.AnyAsync(c => c.Id == id && c.PatientId == patientId);
        if (!owns)
            return NotFound();

        using var memory = new MemoryStream();
        await image.CopyToAsync(memory);

        var replyText = await _ai.ReadPrescriptionAsync(memory.ToArray(), image.ContentType);

        var aiMessage = new AiMessage
        {
            Id = Guid.NewGuid(),
            ConversationId = id,
            Sender = "assistant",
            Content = replyText,
            CreatedAt = DateTime.UtcNow
        };

        _context.AiMessages.Add(aiMessage);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMessages), new { id },
            new AiMessageResponse(aiMessage.Id, aiMessage.ConversationId, aiMessage.Sender, aiMessage.Content, aiMessage.CreatedAt));
    }
}
