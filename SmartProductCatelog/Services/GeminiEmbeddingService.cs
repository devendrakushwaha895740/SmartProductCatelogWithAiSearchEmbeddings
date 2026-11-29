using System.Net.Http.Json;
using System.Text.Json;

namespace SmartProductCatalog.Services;

public sealed class GeminiEmbeddingService(IHttpClientFactory clients, IConfiguration configuration, ILogger<GeminiEmbeddingService> logger) : IEmbeddingService
{
    public async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
    {
        var key = configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini:ApiKey is not configured.");
        var model = configuration["Gemini:Model"] ?? "gemini-embedding-001";
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:embedContent?key={Uri.EscapeDataString(key)}";
        var response = await clients.CreateClient().PostAsJsonAsync(url, new { model = $"models/{model}", content = new { parts = new[] { new { text } } } }, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode) { logger.LogError("Gemini embedding failed: {Status} {Body}", response.StatusCode, body); response.EnsureSuccessStatusCode(); }
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("embedding").GetProperty("values").EnumerateArray().Select(x => x.GetSingle()).ToArray();
    }
}
