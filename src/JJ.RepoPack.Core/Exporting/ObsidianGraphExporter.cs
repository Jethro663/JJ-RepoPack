using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Tokenization;

namespace JJ.RepoPack.Core.Exporting;

/// <summary>
/// Exports the codebase as an interconnected multi-file Obsidian knowledge vault ("Obsidian Mind-Link").
/// Organizes files by architectural role and injects wikilinks to create an interactive 3D graph view.
/// </summary>
public class ObsidianGraphExporter
{
    private static readonly string[] RoleFolders =
    {
        "entry_points", "controllers", "services", "models", "tests", "configs_and_docs", "other"
    };

    public async Task ExportGraphAsync(ProjectInfo info, string targetDir, ExportOptions options)
    {
        if (string.IsNullOrWhiteSpace(targetDir))
            throw new ArgumentException("Target directory cannot be null or empty", nameof(targetDir));

        var fullTargetDir = Path.GetFullPath(targetDir);
        if (!Directory.Exists(fullTargetDir))
        {
            Directory.CreateDirectory(fullTargetDir);
        }

        // Clean target subdirectories to prevent stale nodes from lingering
        foreach (var folder in RoleFolders)
        {
            var subPath = Path.Combine(fullTargetDir, folder);
            if (Directory.Exists(subPath))
            {
                foreach (var oldFile in Directory.GetFiles(subPath, "*.md"))
                {
                    try { File.Delete(oldFile); } catch { /* Ignore cleanup lock exceptions */ }
                }
            }
            else
            {
                Directory.CreateDirectory(subPath);
            }
        }

        var (included, skipped, totalTokens) = TokenEstimator.FilterByBudget(info.Files, options.TokenBudget);

        // Build lookup map for wikilink resolution
        var fileToFolder = new Dictionary<ScannedFile, string>();
        var fileToSanitizedName = new Dictionary<ScannedFile, string>();
        var symbolToFile = new Dictionary<string, ScannedFile>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in included)
        {
            var folder = GetRoleFolder(file);
            var sanitized = SanitizeFilename(file.RelativePath);
            fileToFolder[file] = folder;
            fileToSanitizedName[file] = sanitized;

            foreach (var sym in file.Symbols)
            {
                if (!string.IsNullOrWhiteSpace(sym) && sym.Length > 2)
                {
                    symbolToFile[sym] = file;
                }
            }
        }

        // Write individual code files with YAML frontmatter and wikilinks
        foreach (var file in included)
        {
            var folder = fileToFolder[file];
            var sanitized = fileToSanitizedName[file];
            var outPath = Path.Combine(fullTargetDir, folder, sanitized + ".md");

            var contentToExport = file.IsSummarized ? (file.SummaryContent ?? file.Content) : file.Content;
            var exportedSha = file.ExportedSha256;
            if (string.IsNullOrEmpty(exportedSha))
            {
                using var sha = SHA256.Create();
                exportedSha = Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(contentToExport))).ToLowerInvariant();
            }

            // Resolve dependencies / wikilinks
            var depWikilinks = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var other in included)
            {
                if (other == file) continue;
                var otherNameNoExt = Path.GetFileNameWithoutExtension(other.FileName);
                if (file.Content.Contains(otherNameNoExt, StringComparison.OrdinalIgnoreCase))
                {
                    depWikilinks.Add($"[[{fileToFolder[other]}/{fileToSanitizedName[other]}]]");
                }
            }
            foreach (var sym in file.Symbols)
            {
                if (symbolToFile.TryGetValue(sym, out var depFile) && depFile != file)
                {
                    depWikilinks.Add($"[[{fileToFolder[depFile]}/{fileToSanitizedName[depFile]}]]");
                }
            }

            var sbFile = new StringBuilder();
            sbFile.AppendLine("---");
            sbFile.AppendLine($"file: \"{file.RelativePath}\"");
            sbFile.AppendLine($"role: \"{file.Role}\"");
            sbFile.AppendLine($"importance_score: {file.ImportanceScore}");
            sbFile.AppendLine($"tokens: {file.EstimatedTokens}");
            sbFile.AppendLine($"sha256: \"{exportedSha}\"");
            if (depWikilinks.Count > 0)
            {
                sbFile.AppendLine("dependencies:");
                foreach (var link in depWikilinks.OrderBy(x => x))
                    sbFile.AppendLine($"  - \"{link}\"");
            }
            else
            {
                sbFile.AppendLine("dependencies: []");
            }
            sbFile.AppendLine("---");
            sbFile.AppendLine();
            sbFile.AppendLine($"# `{file.RelativePath}`");
            sbFile.AppendLine();
            sbFile.AppendLine($"* **Role:** {file.Role} | **Importance:** {file.ImportanceScore} | **Tokens:** ~{file.EstimatedTokens:N0}");
            sbFile.AppendLine($"* **SHA256:** `{exportedSha}`");
            if (file.Symbols.Count > 0)
                sbFile.AppendLine($"* **Symbols:** {string.Join(", ", file.Symbols.Take(10))}");
            sbFile.AppendLine();
            if (depWikilinks.Count > 0)
            {
                sbFile.AppendLine("## Dependencies & Wikilinks");
                sbFile.AppendLine();
                foreach (var link in depWikilinks.OrderBy(x => x))
                    sbFile.AppendLine($"* {link}");
                sbFile.AppendLine();
            }
            sbFile.AppendLine("## Source Code");
            sbFile.AppendLine();
            sbFile.Append(GetSafeFencedBlock(contentToExport, GetLang(file.Extension)));
            sbFile.AppendLine();

            await File.WriteAllTextAsync(outPath, sbFile.ToString(), Encoding.UTF8);
        }

        // Write 01_ARCHITECTURE_TREE.md
        var sbTree = new StringBuilder();
        sbTree.AppendLine($"# {info.ProjectName} — Architecture & Stack Tree");
        sbTree.AppendLine();
        if (info.DetectedTechnologies.Count > 0)
        {
            sbTree.AppendLine("| Technology | Category | Confidence | Evidence |");
            sbTree.AppendLine("| --- | --- | --- | --- |");
            foreach (var t in info.DetectedTechnologies)
                sbTree.AppendLine($"| **{t.Name}** | {t.Category} | {t.Confidence}% | `{t.Evidence}` |");
            sbTree.AppendLine();
        }
        sbTree.AppendLine("### Repository Tree Map (`repo-map.json`)");
        sbTree.AppendLine("```txt");
        sbTree.Append(RepoMapGenerator.GenerateAsciiTree(info));
        sbTree.AppendLine("```");
        await File.WriteAllTextAsync(Path.Combine(fullTargetDir, "01_ARCHITECTURE_TREE.md"), sbTree.ToString(), Encoding.UTF8);

        // Write 02_TOKEN_AND_SECURITY_REPORT.md
        var sbRep = new StringBuilder();
        sbRep.AppendLine($"# {info.ProjectName} — Token & Security Report");
        sbRep.AppendLine();
        sbRep.AppendLine($"* **Token Budget Limit:** `{options.TokenBudget}`");
        sbRep.AppendLine($"* **Included Files:** {included.Count} (~{included.Sum(f => f.EstimatedTokens):N0} tokens)");
        sbRep.AppendLine($"* **Skipped Files:** {skipped.Count + info.ExcludedSensitiveFiles.Count}");
        sbRep.AppendLine();
        if (options.IncludeSecurityReport)
        {
            sbRep.AppendLine("## Security & Secret Scan");
            sbRep.AppendLine();
            if (info.ExcludedSensitiveFiles.Count > 0)
            {
                sbRep.AppendLine($"* 🔒 **Excluded Secrets/Credentials:** {info.ExcludedSensitiveFiles.Count} file(s) safely excluded.");
            }
            else
            {
                sbRep.AppendLine("* ✔ **Security Scan:** No sensitive credential files detected.");
            }
            sbRep.AppendLine();
        }
        await File.WriteAllTextAsync(Path.Combine(fullTargetDir, "02_TOKEN_AND_SECURITY_REPORT.md"), sbRep.ToString(), Encoding.UTF8);

        // Write 00_README_AND_OVERVIEW.md (The Root Index)
        var sbIndex = new StringBuilder();
        sbIndex.AppendLine($"# 🧠 {info.ProjectName} — Obsidian Knowledge Graph");
        sbIndex.AppendLine();
        sbIndex.AppendLine($"> **Mode:** `{options.ExportMode}` | **Format:** `obsidian-graph` | **Generated:** {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC  ");
        sbIndex.AppendLine($"> **Files Included:** {included.Count} / {info.TotalFiles} ({skipped.Count} skipped due to budget)  ");
        sbIndex.AppendLine($"> **Estimated Tokens:** ~{totalTokens:N0}");
        sbIndex.AppendLine();
        sbIndex.AppendLine("## Core Reports & Visualizations");
        sbIndex.AppendLine();
        sbIndex.AppendLine("* 🌲 [[01_ARCHITECTURE_TREE]] — ASCII repository tree map and detected tech stack badges");
        sbIndex.AppendLine("* 🔒 [[02_TOKEN_AND_SECURITY_REPORT]] — Token budget breakdown and sensitive file exclusion report");
        sbIndex.AppendLine();
        sbIndex.Append(AiPromptRegistry.GetSuperPrompt(options.ExportMode, info));
        sbIndex.AppendLine();
        sbIndex.AppendLine("---");
        sbIndex.AppendLine();
        sbIndex.AppendLine("## Codebase Knowledge Graph Nodes");
        sbIndex.AppendLine();
        sbIndex.AppendLine("| Wikilink | Original File Path | Role | Tokens |");
        sbIndex.AppendLine("| --- | --- | --- | --- |");
        foreach (var file in included.OrderByDescending(f => f.ImportanceScore).ThenBy(f => f.RelativePath))
        {
            var folder = fileToFolder[file];
            var sanitized = fileToSanitizedName[file];
            sbIndex.AppendLine($"| [[{folder}/{sanitized}]] | `{file.RelativePath}` | `{file.Role}` | ~{file.EstimatedTokens:N0} |");
        }
        sbIndex.AppendLine();

        await File.WriteAllTextAsync(Path.Combine(fullTargetDir, "00_README_AND_OVERVIEW.md"), sbIndex.ToString(), Encoding.UTF8);
    }

    public static string GetRoleFolder(ScannedFile file)
    {
        if (file.IsEntryPoint || string.Equals(file.Role, "Entry Point", StringComparison.OrdinalIgnoreCase))
            return "entry_points";
        if (string.Equals(file.Role, "Controller/Handler", StringComparison.OrdinalIgnoreCase))
            return "controllers";
        if (string.Equals(file.Role, "Service/Logic", StringComparison.OrdinalIgnoreCase))
            return "services";
        if (string.Equals(file.Role, "Model/Schema", StringComparison.OrdinalIgnoreCase))
            return "models";
        if (string.Equals(file.Role, "Test/Spec", StringComparison.OrdinalIgnoreCase))
            return "tests";
        if (string.Equals(file.Role, "Configuration", StringComparison.OrdinalIgnoreCase) || string.Equals(file.Role, "Documentation", StringComparison.OrdinalIgnoreCase))
            return "configs_and_docs";

        return "other";
    }

    public static string SanitizeFilename(string relativePath)
    {
        var clean = relativePath
            .Replace('\\', '_')
            .Replace('/', '_')
            .Replace('.', '_')
            .Replace('-', '_')
            .Replace(' ', '_');
        return clean;
    }

    private static string GetSafeFencedBlock(string content, string lang)
    {
        int maxBackticks = 2;
        int current = 0;
        foreach (char c in content)
        {
            if (c == '`')
            {
                current++;
                if (current > maxBackticks) maxBackticks = current;
            }
            else
            {
                current = 0;
            }
        }
        int fenceLen = Math.Max(3, maxBackticks + 1);
        string fence = new string('`', fenceLen);
        return $"{fence}{lang}\n{content.TrimEnd()}\n{fence}\n";
    }

    private static string GetLang(string ext) => ext.ToLowerInvariant() switch
    {
        ".cs" => "csharp",
        ".js" => "javascript",
        ".ts" => "typescript",
        ".py" => "python",
        ".go" => "go",
        ".rs" => "rust",
        ".json" => "json",
        ".md" => "markdown",
        _ => "txt"
    };
}
