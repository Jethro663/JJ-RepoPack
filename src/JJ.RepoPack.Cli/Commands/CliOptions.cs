using System;
using System.CommandLine;
using System.CommandLine.Invocation;
using System.IO;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Cli.Commands;

public static class CliOptions
{
    public static readonly Option<string> ModeOpt = new("--mode", () => "current-state", "Export mode (current-state, ai-context, bug-report, etc.)");
    public static readonly Option<string> BudgetOpt = new("--budget", () => "unlimited", "Token budget limit (e.g. 8k, 32k, 128k, 300k, unlimited)");
    public static readonly Option<string> FormatOpt = new("--format", () => "single-md", "Export format (single-md or obsidian)");
    public static readonly Option<string?> OutputDirOpt = new("--output-dir", "Output directory for multi-file graph exports (default: ./obsidian_vault)");
    public static readonly Option<bool> NoJjignoreOpt = new("--no-jjignore", "Ignore .jjignore file rules");
    public static readonly Option<bool> NoGitignoreOpt = new("--no-gitignore", "Ignore .gitignore file rules");
    public static readonly Option<bool> AllowSecretsOpt = new("--allow-secrets", "Explicitly allow exporting sensitive files and secrets");
    public static readonly Option<string[]> IncludeFileOpt = new(new[] { "--include-file", "-i" }, "Manually include specific file paths (can be specified multiple times)");
    public static readonly Option<string[]> ExcludeFileOpt = new(new[] { "--exclude-file", "-e" }, "Manually exclude specific file paths (can be specified multiple times)");
    public static readonly Option<string[]> FullFileOpt = new("--full-file", "Force specific files to be exported completely without summarization");
    public static readonly Option<bool> IncludeLargeOpt = new("--include-large", "Include large files in export");
    public static readonly Option<int?> LargeThresholdOpt = new("--large-file-threshold", "Token count threshold for classifying large files (default: 15000)");
    public static readonly Option<bool> NoSummarizeLargeOpt = new("--no-summarize-large", "Disable summarization for large files");
    public static readonly Option<bool> ChangedOnlyOpt = new("--changed-only", "Only export files changed since Git reference");
    public static readonly Option<string> ChangedSinceOpt = new("--changed-since", () => "HEAD~1", "Git reference for --changed-only comparison");

    public static void AddAllOptions(Command cmd, Option<string>? outputOpt = null, Option<string[]>? includeExtOpt = null)
    {
        cmd.AddOption(ModeOpt);
        cmd.AddOption(BudgetOpt);
        cmd.AddOption(FormatOpt);
        cmd.AddOption(OutputDirOpt);
        if (outputOpt != null) cmd.AddOption(outputOpt);
        if (includeExtOpt != null) cmd.AddOption(includeExtOpt);
        cmd.AddOption(NoJjignoreOpt);
        cmd.AddOption(NoGitignoreOpt);
        cmd.AddOption(AllowSecretsOpt);
        cmd.AddOption(IncludeFileOpt);
        cmd.AddOption(ExcludeFileOpt);
        cmd.AddOption(FullFileOpt);
        cmd.AddOption(IncludeLargeOpt);
        cmd.AddOption(LargeThresholdOpt);
        cmd.AddOption(NoSummarizeLargeOpt);
        cmd.AddOption(ChangedOnlyOpt);
        cmd.AddOption(ChangedSinceOpt);
    }

    public static async Task<(ScanOptions ScanOpts, ExportOptions ExportOpts)> BuildOptionsAsync(InvocationContext ctx, string targetDir, string? defaultMode = null)
    {
        var config = await ConfigLoader.LoadFromDirectoryAsync(targetDir);
        var scanOpts = ConfigLoader.CreateScanOptions(config, targetDir);
        var exportOpts = ConfigLoader.CreateExportOptions(config);

        if (defaultMode != null && string.IsNullOrEmpty(config.DefaultMode))
        {
            exportOpts.ExportMode = defaultMode;
        }

        var mode = ctx.ParseResult.GetValueForOption(ModeOpt);
        if (!string.IsNullOrEmpty(mode) && (ctx.ParseResult.FindResultFor(ModeOpt) != null || string.IsNullOrEmpty(config.DefaultMode)))
        {
            exportOpts.ExportMode = mode;
        }

        var budget = ctx.ParseResult.GetValueForOption(BudgetOpt);
        if (!string.IsNullOrEmpty(budget) && (ctx.ParseResult.FindResultFor(BudgetOpt) != null || string.IsNullOrEmpty(config.DefaultBudget)))
        {
            exportOpts.TokenBudget = budget;
        }

        var format = ctx.ParseResult.GetValueForOption(FormatOpt);
        if (!string.IsNullOrEmpty(format)) exportOpts.Format = format;

        var outDir = ctx.ParseResult.GetValueForOption(OutputDirOpt);
        if (!string.IsNullOrEmpty(outDir)) exportOpts.OutputDir = outDir;

        if (ctx.ParseResult.GetValueForOption(NoJjignoreOpt)) scanOpts.RespectJjignore = false;
        if (ctx.ParseResult.GetValueForOption(NoGitignoreOpt)) scanOpts.RespectGitignore = false;

        if (ctx.ParseResult.GetValueForOption(AllowSecretsOpt))
        {
            scanOpts.AllowSecrets = true;
            scanOpts.ExcludeSensitiveFiles = false;
            exportOpts.AllowSecrets = true;
        }

        var incFiles = ctx.ParseResult.GetValueForOption(IncludeFileOpt);
        if (incFiles != null)
        {
            foreach (var f in incFiles)
                if (!string.IsNullOrWhiteSpace(f)) scanOpts.IncludeFiles.Add(f.Replace('\\', '/'));
        }

        var excFiles = ctx.ParseResult.GetValueForOption(ExcludeFileOpt);
        if (excFiles != null)
        {
            foreach (var f in excFiles)
                if (!string.IsNullOrWhiteSpace(f)) scanOpts.ExcludeFiles.Add(f.Replace('\\', '/'));
        }

        var fullFiles = ctx.ParseResult.GetValueForOption(FullFileOpt);
        if (fullFiles != null)
        {
            foreach (var f in fullFiles)
                if (!string.IsNullOrWhiteSpace(f)) scanOpts.FullFilePaths.Add(f.Replace('\\', '/'));
        }

        if (ctx.ParseResult.GetValueForOption(IncludeLargeOpt)) scanOpts.IncludeLargeFiles = true;

        var threshold = ctx.ParseResult.GetValueForOption(LargeThresholdOpt);
        if (threshold.HasValue) scanOpts.LargeFileThreshold = threshold.Value;

        if (ctx.ParseResult.GetValueForOption(NoSummarizeLargeOpt)) scanOpts.SummarizeLargeFiles = false;

        if (ctx.ParseResult.GetValueForOption(ChangedOnlyOpt))
        {
            scanOpts.OnlyChangedFiles = true;
            exportOpts.OnlyChangedFiles = true;
        }

        if (ctx.ParseResult.FindResultFor(ChangedSinceOpt) != null)
        {
            var changedSince = ctx.ParseResult.GetValueForOption(ChangedSinceOpt) ?? "HEAD~1";
            scanOpts.ChangedSinceRef = changedSince;
            exportOpts.ChangedSinceRef = changedSince;
        }

        return (scanOpts, exportOpts);
    }
}
