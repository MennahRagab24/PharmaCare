namespace PharmaCare.DTOs;

public record CreateRequestItemRequest(
    Guid RequestId,
    Guid? MedicineId,
    string? FreeTextName,
    int Quantity = 1,
    decimal? OcrConfidence = null
);

public record ReviewRequestItemRequest(
    Guid? MedicineId,
    string? FreeTextName
);

public record RequestItemResponse(
    Guid Id,
    Guid RequestId,
    Guid? MedicineId,
    string? FreeTextName,
    int Quantity,
    decimal? OcrConfidence,
    string ReviewStatus,
    DateTime? ReviewedAt,
    Guid? ReviewedByUserId
);
