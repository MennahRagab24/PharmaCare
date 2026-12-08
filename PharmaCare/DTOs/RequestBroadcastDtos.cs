namespace PharmaCare.DTOs;

public record CreateRequestBroadcastRequest(
    Guid RequestId,
    Guid PharmacyId,
    decimal RadiusKm
);

public record UpdateRequestBroadcastStatusRequest(
    string Status
);

public record RequestBroadcastResponse(
    Guid RequestId,
    Guid PharmacyId,
    decimal RadiusKm,
    DateTime SentAt,
    DateTime? RepliedAt,
    string Status
);
