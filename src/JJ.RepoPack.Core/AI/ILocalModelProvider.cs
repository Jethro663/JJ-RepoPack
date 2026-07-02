using System.Threading.Tasks;

namespace JJ.RepoPack.Core.AI;

public interface ILocalModelProvider
{
    string ProviderName { get; }
    bool IsAvailable { get; }
    Task<string> GenerateInsightAsync(string prompt, string context);
}
