namespace PharmaCare.DTOs;

public record CreatePharmacyRequest(
    Guid OwnerUserId,
    string Name,
    string PharmacistName,
    string Phone,
    string LicenseNo,
    string SyndicateNo,
    decimal Latitude,
    decimal Longitude,
    string Availability = "closed"
);

public record PharmacyResponse(
    Guid Id,
    Guid OwnerUserId,
    string Name,
    string PharmacistName,
    string Phone,
    string LicenseNo,
    string SyndicateNo,
    string ApprovalStatus,
    string Availability,
    decimal Latitude,
    decimal Longitude
);
public record PharmacyDecisionRequest(
    string ApprovalStatus,
    string? RejectionReason
);

public record PharmacyAvailabilityRequest(
    string Availability
);
