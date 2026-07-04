namespace JJ.RepoPack.Core.Models;

public class ExportOptions
{
    public string ExportMode { get; set; } = "current-state";
    public string TokenBudget { get; set; } = "unlimited"; // e.g. 8k, 32k, 128k, 300k, unlimited
    public string OutputPath { get; set; } = "CURRENT_REPO_STATE.md";
    public string Format { get; set; } = "single-md"; // e.g. single-md, obsidian
    public string? OutputDir { get; set; }
    public bool OnlyChangedFiles { get; set; }
    public string ChangedSinceRef { get; set; } = "HEAD~1";
    public bool IncludeLineNumbers { get; set; }
    public bool IncludeSkippedReport { get; set; } = true;
    public bool IncludeLargeFilesReport { get; set; } = true;
    public bool IncludeSecurityReport { get; set; } = true;
    public bool AllowSecrets { get; set; }
}
