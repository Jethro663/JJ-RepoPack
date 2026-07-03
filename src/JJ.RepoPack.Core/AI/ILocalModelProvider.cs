using System.Threading;
using System.Threading.Tasks;

namespace JJ.RepoPack.Core.AI;

public interface ILocalModelProvider
{
    string ProviderName { get; }
    bool IsAvailable { get; }
    Task<bool> CheckAvailabilityAsync(CancellationToken cancellationToken = default);
    Task<string> GenerateInsightAsync(string prompt, string context);
}
