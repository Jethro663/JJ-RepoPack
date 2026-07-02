using System.Collections.Generic;

namespace JJ.RepoPack.Core.Models;

public class ProjectInfo
{
    public string RootPath { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public int TotalFiles { get; set; }
    public int TotalLines { get; set; }
    public int TotalCharacters { get; set; }
    public int EstimatedTokens { get; set; }
    public Dictionary<string, int> FilesByType { get; set; } = new();
    public List<DetectedTechnology> DetectedTechnologies { get; set; } = new();
    public List<ApiEndpoint> ApiEndpoints { get; set; } = new();
    public List<string> EntryPoints { get; set; } = new();
    public List<ScannedFile> Files { get; set; } = new();
    public List<string> ExcludedSensitiveFiles { get; set; } = new();
}
