using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace PharmaCare.Services;

public class GeminiAiService : IAiService
{
    private const string SystemPrompt =
        "أنت مساعد صيدلية داخل تطبيق PharmaCare. بتتكلم مصري بسيط وقصير. " +
        "بتساعد المريض يفهم دوائه وجرعته وتحذيراته، ومش بتشخص ولا بتوصف علاج. " +
        "لو الحالة خطيرة أو الأعراض مقلقة، قولي له يكلم الصيدلي أو يروح للطبيب فوراً. " +
        "ماتخترعش معلومات عن دوا مش متأكد منه.";

    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiAiService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["Gemini:ApiKey"] ?? "";
        _model = config["Gemini:Model"] ?? "gemini-3.5-flash-lite";
    }

    public async Task<string> GetReplyAsync(IReadOnlyList<string> history, string message)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("Gemini:ApiKey is not configured.");

        var sb = new StringBuilder();
        foreach (var line in history)
            sb.AppendLine(line);
        sb.AppendLine(message);

        var body = new
        {
            systemInstruction = new { parts = new[] { new { text = SystemPrompt } } },
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = sb.ToString() } } }
            },
            generationConfig = new { temperature = 0.4, maxOutputTokens = 400 }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        var response = await _http.PostAsJsonAsync(url, body);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Gemini error {(int)response.StatusCode}: {json}");
            return "المساعد مشغول دلوقتي، جرب تاني بعد شوية.";
        }


        using var doc = JsonDocument.Parse(json);
        var text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return string.IsNullOrWhiteSpace(text) ? "معلش، مقدرتش أرد دلوقتي. جرب تاني." : text.Trim();
    }
}