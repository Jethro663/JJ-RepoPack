namespace JJ.RepoPack.Core.Models;

public class ApiEndpoint
{
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
    public string Handler { get; set; } = string.Empty;
    public string Controller { get; set; } = string.Empty;
}
