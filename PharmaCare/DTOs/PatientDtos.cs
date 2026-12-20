namespace PharmaCare.DTOs;

public record CreatePatientRequest(
    Guid UserId,
    string Language,
    DateOnly? BirthDate,
    bool AccessibilityMode,
    string? AddressLine,
    decimal? Latitude,
    decimal? Longitude,
    bool NotifyBrowser = true,
    bool NotifyEmail = true
);
public record UpdatePatientRequest(
    string Language,
    DateOnly? BirthDate,
    bool AccessibilityMode,
    string? AddressLine,
    decimal? Latitude,
    decimal? Longitude,
    bool NotifyBrowser,
    bool NotifyEmail
);

public record PatientResponse(
    Guid UserId,
    string Language,
    DateOnly? BirthDate,
    bool AccessibilityMode,
    string? AddressLine,
    decimal? Latitude,
    decimal? Longitude,
    bool NotifyBrowser,
    bool NotifyEmail
);