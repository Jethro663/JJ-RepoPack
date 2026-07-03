using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace JJ.RepoPack.Core.Models;

public class RepoPackConfig
{
    [JsonPropertyName("defaultMode")]
    public string? DefaultMode { get; set; } = "current-state";

    [JsonPropertyName("defaultBudget")]
    public string? DefaultBudget { get; set; } = "128k";

    [JsonPropertyName("includeExtensions")]
    public List<string>? IncludeExtensions { get; set; } = new();

    [JsonPropertyName("excludePatterns")]
    public List<string>? ExcludePatterns { get; set; } = new();

    [JsonPropertyName("includeFiles")]
    public List<string>? IncludeFiles { get; set; } = new();

    [JsonPropertyName("excludeFiles")]
    public List<string>? ExcludeFiles { get; set; } = new();

    [JsonPropertyName("fullFiles")]
    public List<string>? FullFiles { get; set; } = new();

    [JsonPropertyName("excludeSensitiveFiles")]
    public bool ExcludeSensitiveFiles { get; set; } = true;

    [JsonPropertyName("allowSecrets")]
    public bool AllowSecrets { get; set; }

    [JsonPropertyName("largeFileThreshold")]
    public int LargeFileThreshold { get; set; } = 15_000;

    [JsonPropertyName("summarizeLargeFiles")]
    public bool SummarizeLargeFiles { get; set; } = true;

    [JsonPropertyName("includeLargeFiles")]
    public bool IncludeLargeFiles { get; set; }

    [JsonPropertyName("onlyChangedFiles")]
    public bool OnlyChangedFiles { get; set; }

    [JsonPropertyName("changedSinceRef")]
    public string? ChangedSinceRef { get; set; } = "HEAD~1";
}
