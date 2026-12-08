namespace PharmaCare.DTOs;

public record CreateMedicineRequest(
    string NameAr,
    string NameEn,
    string? GenericName,
    string? Form,
    string? Strength
);

public record MedicineResponse(
    Guid Id,
    string NameAr,
    string NameEn,
    string? GenericName,
    string? Form,
    string? Strength
);
