namespace PharmaCare.DTOs;

public class UploadPharmacyDocumentRequest
{
    public Guid PharmacyId { get; set; }
    public string DocType { get; set; } = string.Empty;
    public IFormFile File { get; set; } = null!;
}

public record PharmacyDocumentResponse(
    Guid Id,
    Guid PharmacyId,
    string DocType,
    string FileUrl
);

public record UploadResponse(
    string Url
);
