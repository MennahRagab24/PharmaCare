namespace PharmaCare.DTOs;

public record CreateMedicineRequestDto(
    Guid PatientId,
    string Source = "text",
    string? PrescriptionImageUrl = null,
    decimal CurrentRadiusKm = 5
);

public record UpdateMedicineRequestStatusDto(
    string Status
);

public record MedicineRequestResponse(
    Guid Id,
    Guid PatientId,
    string Source,
    string? PrescriptionImageUrl,
    string Status,
    decimal CurrentRadiusKm,
    DateTime CreatedAt
);
