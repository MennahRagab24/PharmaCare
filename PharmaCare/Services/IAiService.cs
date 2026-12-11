namespace PharmaCare.Services;

public interface IAiService
{
    Task<string> GetReplyAsync(IReadOnlyList<string> history, string message, string? stockContext = null);

    Task<string> ReadPrescriptionAsync(byte[] imageBytes, string mimeType)
        => Task.FromResult("قراءة الروشتة مش متاحة في النسخة التجريبية.");
}