namespace PharmaCare.Services;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "PharmaCare";
    public string Audience { get; set; } = "PharmaCare";
    public int AccessMinutes { get; set; } = 15;
    public int RefreshDays { get; set; } = 1;
    public int RememberMeDays { get; set; } = 30;
}
