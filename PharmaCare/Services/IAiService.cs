namespace PharmaCare.Services;

public interface IAiService
{
    Task<string> GetReplyAsync(IReadOnlyList<string> history, string newMessage);
}
