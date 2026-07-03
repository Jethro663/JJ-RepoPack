using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace JJ.RepoPack.Core.AI;

public class OllamaProvider : ILocalModelProvider, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly string _modelName;
    private readonly string _baseUrl;
    private bool? _isAvailableCache;
    private bool _disposed;

    public string ProviderName => $"Ollama ({_modelName})";

    public bool IsAvailable
    {
        get
        {
            if (_isAvailableCache.HasValue) return _isAvailableCache.Value;
            // Use cached result only; call CheckAvailabilityAsync to populate
            return false;
        }
    }

    public async Task<bool> CheckAvailabilityAsync(CancellationToken cancellationToken = default)
    {
        if (_isAvailableCache.HasValue) return _isAvailableCache.Value;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromMilliseconds(500));
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/tags", cts.Token);
            _isAvailableCache = response.IsSuccessStatusCode;
        }
        catch
        {
            _isAvailableCache = false;
        }
        return _isAvailableCache.Value;
    }

    public OllamaProvider(string baseUrl = "http://localhost:11434", string modelName = "llama3")
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _modelName = modelName;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    public async Task<string> GenerateInsightAsync(string prompt, string context)
    {
        if (!await CheckAvailabilityAsync())
        {
            return GenerateDeterministicFallback(prompt, context);
        }

        try
        {
            var reqObj = new
            {
                model = _modelName,
                prompt = $"{prompt}\n\nCodebase Context:\n{context}",
                stream = false
            };

            var json = JsonSerializer.Serialize(reqObj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await _httpClient.PostAsync($"{_baseUrl}/api/generate", content);

            if (res.IsSuccessStatusCode)
            {
                var resStr = await res.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(resStr);
                if (doc.RootElement.TryGetProperty("response", out var respProp))
                {
                    return respProp.GetString() ?? GenerateDeterministicFallback(prompt, context);
                }
            }
        }
        catch
        {
            // Fall through to fallback
        }

        return GenerateDeterministicFallback(prompt, context);
    }

    private static string GenerateDeterministicFallback(string prompt, string context)
    {
        var sb = new StringBuilder();
        sb.AppendLine("### [Deterministic Offline Summary]");
        sb.AppendLine();
        sb.AppendLine("*Note: Local LLM provider (Ollama) is currently unreachable or offline. Running deterministic heuristic analysis.*");
        sb.AppendLine();
        sb.AppendLine($"**Prompt Executed:** `{prompt}`");
        sb.AppendLine();
        sb.AppendLine("#### Codebase Metrics Insight");
        int lines = 0;
        foreach (char c in context) if (c == '\n') lines++;
        sb.AppendLine($"- **Total Context Length:** {context.Length:N0} characters (~{lines:N0} lines).");
        sb.AppendLine("- **Primary Recommendation:** Ensure all excluded secrets are verified and use `jjx export --mode bug-report` when attaching logs to external LLMs.");
        sb.AppendLine();
        return sb.ToString();
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _httpClient.Dispose();
            _disposed = true;
        }
    }
}
