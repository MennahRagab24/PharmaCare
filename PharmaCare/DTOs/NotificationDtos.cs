namespace PharmaCare.DTOs;

public record CreateNotificationRequest(
    Guid UserId,
    string Type,
    string Payload
);

public record NotificationResponse(
    Guid Id,
    Guid UserId,
    string Type,
    string Payload,
    DateTime SentAt,
    DateTime? ReadAt
);
