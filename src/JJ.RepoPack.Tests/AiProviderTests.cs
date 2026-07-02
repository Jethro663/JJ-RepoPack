using System.Threading.Tasks;
using JJ.RepoPack.Core.AI;
using Xunit;

namespace JJ.RepoPack.Tests;

public class AiProviderTests
{
    [Fact]
    public async Task OllamaProvider_WhenOffline_ReturnsDeterministicFallback()
    {
        var provider = new OllamaProvider("http://localhost:99999", "test-model"); // Invalid port to ensure offline
        Assert.False(provider.IsAvailable);
        Assert.Equal("Ollama (test-model)", provider.ProviderName);

        var result = await provider.GenerateInsightAsync("Summarize", "Sample code content");
        Assert.Contains("### [Deterministic Offline Summary]", result);
        Assert.Contains("Total Context Length:", result);
    }
}
