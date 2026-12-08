namespace PharmaCare.DTOs;

public record PushKeysDto(
    string P256dh,
    string Auth
);

public record CreatePushSubscriptionRequest(
    string Endpoint,
    PushKeysDto Keys
);

public record PushSubscriptionResponse(
    Guid Id
);
