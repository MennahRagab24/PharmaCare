namespace PharmaCare.Entities;

public class Medicine
{
    public Guid Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? GenericName { get; set; }
    public string? Form { get; set; }
    public string? Strength { get; set; }

    public ICollection<PharmacyStock> Stocks { get; set; } = new List<PharmacyStock>();
}