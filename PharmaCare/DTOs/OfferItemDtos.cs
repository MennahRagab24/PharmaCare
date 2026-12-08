namespace PharmaCare.DTOs;

public record CreateOfferItemRequest(
    Guid OfferId,
    Guid RequestItemId,
    bool Available,
    decimal? UnitPrice,
    Guid? SubstituteMedicineId
);

public record OfferItemResponse(
    Guid Id,
    Guid OfferId,
    Guid RequestItemId,
    bool Available,
    decimal? UnitPrice,
    Guid? SubstituteMedicineId
);
