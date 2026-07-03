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
    public List<string> ImportanceReasons { get; set; } = new();
    public bool IsEntryPoint { get; set; }
    public bool IsSensitive { get; set; }
    public List<string> Imports { get; set; } = new();
    public List<string> Symbols { get; set; } = new();
    public List<ApiEndpoint> Endpoints { get; set; } = new();
    public List<string> RelatedFiles { get; set; } = new();

    // Filtering & Skipped guidance
    public bool ShouldInclude { get; set; } = true;
    public string? SkipReason { get; set; }
    public string? HowToInclude { get; set; }

    // Source Preservation Guarantee
    public string OriginalSha256 { get; set; } = string.Empty;
    public string ExportedSha256 { get; set; } = string.Empty;
    public bool IntegrityPass => string.IsNullOrEmpty(OriginalSha256) || OriginalSha256 == ExportedSha256;

    // Huge File Policy
    public bool IsSummarized { get; set; }
    public string? SummaryReason { get; set; }
    public string? SummaryContent { get; set; }
}
