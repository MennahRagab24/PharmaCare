namespace PharmaCare.DTOs;

public record CreateDoctorRequest(
    Guid PatientId,
    string Name,
    string Specialty,
    string? Phone,
    string? ClinicAddress,
    short? Rating
);

public record DoctorResponse(
    Guid Id,
    Guid PatientId,
    string Name,
    string Specialty,
    string? Phone,
    string? ClinicAddress,
    short? Rating
);

public record CreateDoctorNoteRequest(
    Guid DoctorId,
    DateOnly VisitDate,
    string Note
);

public record DoctorNoteResponse(
    Guid Id,
    Guid DoctorId,
    DateOnly VisitDate,
    string Note
);