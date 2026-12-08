namespace PharmaCare.DTOs;

public record CreateOrderRequest(
    Guid OfferId,
    Guid PatientId,
    Guid PharmacyId,
    decimal TotalPrice,
    string Fulfillment = "pickup",
    string? DeliveryAddressSnapshot = null
);

public record UpdateOrderStatusRequest(
    string Status
);

public record OrderResponse(
    Guid Id,
    Guid OfferId,
    Guid PatientId,
    Guid PharmacyId,
    string Fulfillment,
    string Status,
    decimal TotalPrice,
    DateTime CreatedAt,
    string? DeliveryAddressSnapshot
);
