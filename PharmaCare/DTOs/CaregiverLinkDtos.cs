namespace PharmaCare.DTOs;

public record CreateCaregiverLinkRequest(
    Guid PatientId,
    Guid? CaregiverUserId
);

public record UpdateCaregiverLinkStatusRequest(
    string Status
);

public record CaregiverLinkResponse(
    Guid Id,
    Guid PatientId,
    Guid? CaregiverUserId,
    string PairingCode,
    DateTime CodeExpiresAt,
    short FailedAttempts,
    string Status
);
