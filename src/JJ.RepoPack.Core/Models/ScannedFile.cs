using System;
using System.Collections.Generic;

namespace JJ.RepoPack.Core.Models;

public class ScannedFile
{
    public string FullPath { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string DirectoryPath { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int LineCount { get; set; }
    public int CharacterCount { get; set; }
    public int EstimatedTokens { get; set; }
    public string Role { get; set; } = "Unknown";
    public int ImportanceScore { get; set; } = 50;
    public bool IsEntryPoint { get; set; }
    public bool IsSensitive { get; set; }
    public List<string> Imports { get; set; } = new();
    public List<string> Symbols { get; set; } = new();
    public List<ApiEndpoint> Endpoints { get; set; } = new();
    public List<string> RelatedFiles { get; set; } = new();
}
