namespace PharmaCare.DTOs;

public record CreateOrderMessageRequest(
    Guid OrderId,
    string Sender,
    string Content
);

public record OrderMessageResponse(
    Guid Id,
    Guid OrderId,
    string Sender,
    string Content,
    DateTime SentAt
);
