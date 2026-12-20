namespace PharmaCare.DTOs;

public record UpsertPharmacyStockRequest(
    Guid PharmacyId,
    Guid MedicineId,
    int Quantity
);

public record PharmacyStockResponse(
    Guid PharmacyId,
    Guid MedicineId,
    int Quantity
);