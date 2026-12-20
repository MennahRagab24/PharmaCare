namespace PharmaCare.Entities;

public class PharmacyDocument
{
    public Guid Id { get; set; }
    public Guid PharmacyId { get; set; }
    public string DocType { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;

    public Pharmacy Pharmacy { get; set; } = null!;
}