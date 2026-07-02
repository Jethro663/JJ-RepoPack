using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Tokenization;

namespace JJ.RepoPack.Core.Exporting;

public class MarkdownExporter
{
    private readonly ExportOptions _options;

    public MarkdownExporter(ExportOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public Task<string> GenerateExportAsync(ProjectInfo info)
    {
        var (included, skipped, totalTokens) = TokenEstimator.FilterByBudget(info.Files, _options.TokenBudget);

        var sb = new StringBuilder();
        sb.AppendLine($"# {info.ProjectName} — Repository Context Export");
        sb.AppendLine();
        sb.AppendLine($"> **Export Mode:** {_options.ExportMode}  ");
        sb.AppendLine($"> **Generated:** {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC  ");
        sb.AppendLine($"> **Files Included:** {included.Count} / {info.TotalFiles} ({skipped.Count} skipped due to token budget)  ");
        sb.AppendLine($"> **Estimated Tokens:** {totalTokens:N0} (Budget: {_options.TokenBudget})");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        // 1. Executive Summary & Stack
        sb.AppendLine("## 1. Project Overview & Detected Stack");
        sb.AppendLine();
        if (info.DetectedTechnologies.Count > 0)
        {
            sb.AppendLine("| Technology | Category | Evidence |");
            sb.AppendLine("| --- | --- | --- |");
            foreach (var tech in info.DetectedTechnologies)
            {
                sb.AppendLine($"| **{tech.Name}** | {tech.Category} | `{tech.Evidence}` |");
            }
        }
        else
        {
            sb.AppendLine("*No specific frameworks detected; standard source codebase.*");
        }
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        // 2. File Manifest
        sb.AppendLine("## 2. File Manifest");
        sb.AppendLine();
        sb.AppendLine("| File | Role | Lines | Tokens | Importance |");
        sb.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (var file in included)
        {
            sb.AppendLine($"| `{file.RelativePath}` | {file.Role} | {file.LineCount:N0} | {file.EstimatedTokens:N0} | {file.ImportanceScore} |");
        }
        sb.AppendLine();
        if (skipped.Count > 0)
        {
            sb.AppendLine("### Skipped Files (Token Budget Exceeded)");
            foreach (var s in skipped)
            {
                sb.AppendLine($"- `{s.RelativePath}` ({s.Role}, {s.EstimatedTokens:N0} tokens)");
            }
            sb.AppendLine();
        }
        if (info.ExcludedSensitiveFiles.Count > 0)
        {
            sb.AppendLine("### Excluded Sensitive Files / Secrets");
            foreach (var s in info.ExcludedSensitiveFiles)
            {
                sb.AppendLine($"- 🔒 `{s}` (Excluded by SecretDetector)");
            }
            sb.AppendLine();
        }
        sb.AppendLine("---");
        sb.AppendLine();

        // 3. API Surface (if any)
        if (info.ApiEndpoints.Count > 0)
        {
            sb.AppendLine("## 3. Detected API Endpoints");
            sb.AppendLine();
            sb.AppendLine("| Method | Path | Handler | File |");
            sb.AppendLine("| --- | --- | --- | --- |");
            foreach (var ep in info.ApiEndpoints)
            {
                sb.AppendLine($"| **{ep.Method}** | `{ep.Path}` | `{ep.Handler}` | `{ep.File}` |");
            }
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
        }

        // 4. Source Files
        sb.AppendLine("## 4. Source Code Contents");
        sb.AppendLine();
        foreach (var file in included)
        {
            sb.AppendLine($"### `{file.RelativePath}`");
            sb.AppendLine();
            sb.AppendLine($"* **Role:** {file.Role} | **Importance:** {file.ImportanceScore} | **Tokens:** ~{file.EstimatedTokens:N0}");
            if (file.Symbols.Count > 0)
            {
                sb.AppendLine($"* **Symbols:** {string.Join(", ", file.Symbols.Take(10))}");
            }
            if (file.Imports.Count > 0)
            {
                sb.AppendLine($"* **Imports:** {string.Join(", ", file.Imports.Take(6))}");
            }
            sb.AppendLine();
            var lang = GetLanguageTag(file.Extension);
            sb.AppendLine($"```{lang}");
            sb.AppendLine(file.Content.TrimEnd());
            sb.AppendLine("```");
            sb.AppendLine();
        }

        return Task.FromResult(sb.ToString());
    }

    public async Task ExportToFileAsync(ProjectInfo info)
    {
        var markdown = await GenerateExportAsync(info);
        var outPath = Path.GetFullPath(_options.OutputPath);
        var dir = Path.GetDirectoryName(outPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        await File.WriteAllTextAsync(outPath, markdown, Encoding.UTF8);
    }

    private static string GetLanguageTag(string ext)
    {
        return ext.ToLowerInvariant() switch
        {
            ".cs" => "csharp",
            ".js" => "javascript",
            ".jsx" => "jsx",
            ".ts" => "typescript",
            ".tsx" => "tsx",
            ".py" => "python",
            ".java" => "java",
            ".go" => "go",
            ".rs" => "rust",
            ".rb" => "ruby",
            ".php" => "php",
            ".html" => "html",
            ".css" => "css",
            ".scss" => "scss",
            ".json" => "json",
            ".yaml" or ".yml" => "yaml",
            ".xml" => "xml",
            ".md" => "markdown",
            ".sh" => "bash",
            ".c" or ".h" => "c",
            ".cpp" or ".hpp" or ".cc" => "cpp",
            _ => "txt"
        };
    }
}
