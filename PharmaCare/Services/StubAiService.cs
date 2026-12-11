namespace PharmaCare.Services;

public class StubAiService : IAiService
{
    public Task<string> GetReplyAsync(IReadOnlyList<string> history, string message, string? stockContext = null)
    {
        var reply = "أهلاً، أنا مساعد PharmaCare. أقدر أساعدك في جرعاتك وأدويتك.";
        return Task.FromResult(reply);
    }
}