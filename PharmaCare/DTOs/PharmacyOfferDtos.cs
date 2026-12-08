namespace PharmaCare.DTOs;

public record CreatePharmacyOfferRequest(
    Guid RequestId,
    Guid PharmacyId,
    int CompletenessPct,
    decimal TotalPrice,
    int? DeliveryMinutes,
    decimal DistanceKm,
    string DeliveryOption = "pickup",
    string AnsweredBy = "pharmacist"
);

public record UpdatePharmacyOfferStatusRequest(
    string Status
);

public record PharmacyOfferResponse(
    Guid Id,
    Guid RequestId,
    Guid PharmacyId,
    int CompletenessPct,
    decimal TotalPrice,
    int? DeliveryMinutes,
    decimal DistanceKm,
    string DeliveryOption,
    string Status,
    DateTime CreatedAt,
    string AnsweredBy
);
