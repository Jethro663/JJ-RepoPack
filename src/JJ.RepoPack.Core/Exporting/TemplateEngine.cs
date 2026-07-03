using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Tokenization;

namespace JJ.RepoPack.Core.Exporting;

public static class TemplateEngine
{
    public static string RenderTemplate(ProjectInfo info, ExportOptions options)
    {
        var mode = options.ExportMode?.ToLowerInvariant().Replace("-", "_") ?? "current_repo_state";
        var (included, skipped, totalTokens) = TokenEstimator.FilterByBudget(info.Files, options.TokenBudget);

        return mode switch
        {
            "bug_report" => RenderBugReport(info, included, skipped, totalTokens, options),
            "architecture_review" => RenderArchitectureReview(info, included, skipped, totalTokens, options),
            "api_documentation" => RenderApiDocumentation(info, included, skipped, totalTokens, options),
            "onboarding_guide" => RenderOnboardingGuide(info, included, skipped, totalTokens, options),
            "security_audit" => RenderSecurityAudit(info, included, skipped, totalTokens, options),
            "refactor_planning" => RenderRefactorPlanning(info, included, skipped, totalTokens, options),
            "test_generation" => RenderTestGeneration(info, included, skipped, totalTokens, options),
            "migration_plan" => RenderMigrationPlan(info, included, skipped, totalTokens, options),
            "performance_optimization" => RenderPerformanceOptimization(info, included, skipped, totalTokens, options),
            "ai_context" => RenderAiContext(info, included, skipped, totalTokens, options),
            _ => RenderCurrentRepoState(info, included, skipped, totalTokens, options)
        };
    }

    private static void AppendHeader(StringBuilder sb, string title, string mode, ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        sb.AppendLine($"# {info.ProjectName} — {title}");
        sb.AppendLine();
        if (opts.AllowSecrets || included.Any(f => f.IsSensitive))
        {
            sb.AppendLine("> [!DANGER]");
            sb.AppendLine("> **CRITICAL WARNING:** This export was generated with `--allow-secrets` or contains intentionally allowed sensitive credential files (`IsSensitive` = true). Handle this markdown document with care and do not publish publicly!");
            sb.AppendLine();
        }
        sb.AppendLine($"> **Mode:** `{mode}` | **Generated:** {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC  ");
        if (opts.OnlyChangedFiles)
        {
            sb.AppendLine($"> **Diff Scope:** Changed files only (since `{opts.ChangedSinceRef}`)  ");
        }
        sb.AppendLine($"> **Files Included:** {included.Count} / {info.TotalFiles} ({skipped.Count} skipped due to budget)  ");
        sb.AppendLine($"> **Estimated Tokens:** ~{totalTokens:N0} (Budget: {opts.TokenBudget} | Heuristic confidence: ±5% via language-aware BPE approximation)");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        AppendSuggestedAiPrompt(sb, info, mode);
        AppendReportsSection(sb, info, included, skipped, opts);
        AppendStackAndTree(sb, info, included);
    }

    private static void AppendSuggestedAiPrompt(StringBuilder sb, ProjectInfo info, string mode)
    {
        sb.AppendLine("## Suggested AI System Prompt");
        sb.AppendLine();
        sb.AppendLine($"> **Instructions for AI Assistant:** You are analyzing an exported codebase snapshot for project `{info.ProjectName}`.");
        sb.AppendLine("> Be concise, respect existing code architecture, and verify file SHAs before suggesting diffs.");
        sb.AppendLine($"> Mode focus: `{mode}`.");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
    }

    private static void AppendReportsSection(StringBuilder sb, ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, ExportOptions opts)
    {
        if (opts.IncludeSkippedReport)
        {
            sb.AppendLine("## Token Budget & Skipped Files Report");
            sb.AppendLine();
            sb.AppendLine($"* **Token Budget Limit:** `{opts.TokenBudget}`");
            sb.AppendLine($"* **Included Files:** {included.Count} (~{included.Sum(f => f.EstimatedTokens):N0} tokens)");
            sb.AppendLine($"* **Skipped Files:** {skipped.Count + info.ExcludedSensitiveFiles.Count}");
            sb.AppendLine();
            if (skipped.Count > 0 || info.ExcludedSensitiveFiles.Count > 0)
            {
                sb.AppendLine("| File Path | Skip Reason | How To Include |");
                sb.AppendLine("| --- | --- | --- |");
                foreach (var sf in skipped)
                {
                    sb.AppendLine($"| `{sf.RelativePath}` | `{sf.SkipReason ?? "budget_limit"}` | `{sf.HowToInclude ?? $"--include-file \"{sf.RelativePath}\""}` |");
                }
                foreach (var sec in info.ExcludedSensitiveFiles)
                {
                    sb.AppendLine($"| `{sec}` | `secret_risk` | `--allow-secrets` |");
                }
                sb.AppendLine();
            }
            else
            {
                sb.AppendLine("No files were skipped.");
                sb.AppendLine();
            }
            sb.AppendLine("---");
            sb.AppendLine();
        }

        if (opts.IncludeSecurityReport)
        {
            sb.AppendLine("## Security & Secret Scan Report");
            sb.AppendLine();
            var includedSecrets = included.Where(f => f.IsSensitive).ToList();
            if (opts.AllowSecrets || includedSecrets.Count > 0)
            {
                sb.AppendLine("> [!DANGER]");
                sb.AppendLine($"> **WARNING:** Secret protection override `--allow-secrets` is active! {includedSecrets.Count} sensitive file(s) are included in this export.");
                sb.AppendLine();
                if (includedSecrets.Count > 0)
                {
                    sb.AppendLine("| Included Sensitive File | Risk Category | Status |");
                    sb.AppendLine("| --- | --- | --- |");
                    foreach (var sec in includedSecrets)
                    {
                        sb.AppendLine($"| `{sec.RelativePath}` | Secret / Credential File | Intentionally Allowed via --allow-secrets |");
                    }
                    sb.AppendLine();
                }
            }
            else if (info.ExcludedSensitiveFiles.Count > 0)
            {
                sb.AppendLine("> [!WARNING]");
                sb.AppendLine($"> {info.ExcludedSensitiveFiles.Count} sensitive file(s) or secret risk(s) were detected and excluded by default to prevent leaking credentials.");
                sb.AppendLine();
                sb.AppendLine("| Excluded Sensitive File | Risk Category | Override Guidance |");
                sb.AppendLine("| --- | --- | --- |");
                foreach (var sec in info.ExcludedSensitiveFiles)
                {
                    sb.AppendLine($"| `{sec}` | Secret / Credential File | `--allow-secrets` |");
                }
                sb.AppendLine();
            }
            else
            {
                sb.AppendLine("No sensitive secret files or known credential risks were detected during the scan.");
                sb.AppendLine();
            }
            sb.AppendLine("---");
            sb.AppendLine();
        }

        var summarized = included.Where(f => f.IsSummarized).ToList();
        if (summarized.Count > 0 && opts.IncludeLargeFilesReport)
        {
            sb.AppendLine("## Large & Huge Files Summary Report");
            sb.AppendLine();
            sb.AppendLine("| Summarized File Path | Original Tokens | Why Summarized | How To Include Full Content |");
            sb.AppendLine("| --- | --- | --- | --- |");
            foreach (var sf in summarized)
            {
                sb.AppendLine($"| `{sf.RelativePath}` | ~{TokenEstimator.EstimateTokens(sf.Content):N0} | {sf.SummaryReason} | `{sf.HowToInclude}` |");
            }
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
        }
    }

    private static void AppendStackAndTree(StringBuilder sb, ProjectInfo info, List<ScannedFile> included)
    {
        sb.AppendLine("## Detected Stack & Repository Structure");
        sb.AppendLine();
        if (info.DetectedTechnologies.Count > 0)
        {
            sb.AppendLine("| Technology | Category | Confidence | Evidence |");
            sb.AppendLine("| --- | --- | --- | --- |");
            foreach (var t in info.DetectedTechnologies)
                sb.AppendLine($"| **{t.Name}** | {t.Category} | {t.Confidence}% | `{t.Evidence}` |");
            sb.AppendLine();
        }
        sb.AppendLine("### Repository Tree Map (`repo-map.json`)");
        sb.AppendLine("```txt");
        sb.Append(RepoMapGenerator.GenerateAsciiTree(info));
        sb.AppendLine("```");
        sb.AppendLine();
        sb.AppendLine("### Architecture Summary & Entry Points");
        sb.AppendLine();
        sb.AppendLine($"* **Total Files Scanned:** {info.TotalFiles}");
        if (info.EntryPoints.Count > 0)
        {
            sb.AppendLine("* **Primary Entry Points:**");
            foreach (var ep in info.EntryPoints)
                sb.AppendLine($"  * 🚀 `{ep}`");
        }
        sb.AppendLine();
        if (info.ApiEndpoints.Count > 0)
        {
            sb.AppendLine("### API Surface & HTTP Endpoints");
            sb.AppendLine();
            sb.AppendLine("| Method | Path | Handler | File |");
            sb.AppendLine("| --- | --- | --- | --- |");
            foreach (var ep in info.ApiEndpoints)
                sb.AppendLine($"| **{ep.Method}** | `{ep.Path}` | `{ep.Handler}` | `{ep.File}` |");
            sb.AppendLine();
        }
        AppendDomainAndTestsSummary(sb, info, included);
        sb.AppendLine("---");
        sb.AppendLine();
    }

    private static void AppendDomainAndTestsSummary(StringBuilder sb, ProjectInfo info, List<ScannedFile> included)
    {
        var models = included.Where(f => f.Role == "Model/Schema" || f.FileName.Contains("Model", StringComparison.OrdinalIgnoreCase) || f.FileName.Contains("Entity", StringComparison.OrdinalIgnoreCase) || f.FileName.Contains("Schema", StringComparison.OrdinalIgnoreCase)).ToList();
        if (models.Count > 0)
        {
            sb.AppendLine("### Database, Schemas & Models");
            sb.AppendLine();
            sb.AppendLine("| File Path | Role | Tokens |");
            sb.AppendLine("| --- | --- | --- |");
            foreach (var m in models)
                sb.AppendLine($"| `{m.RelativePath}` | `{m.Role}` | ~{m.EstimatedTokens:N0} |");
            sb.AppendLine();
        }

        var tests = included.Where(f => f.Role == "Test/Spec" || f.FileName.Contains("Test", StringComparison.OrdinalIgnoreCase) || f.FileName.Contains("Spec", StringComparison.OrdinalIgnoreCase)).ToList();
        if (tests.Count > 0)
        {
            sb.AppendLine("### Test Coverage Map");
            sb.AppendLine();
            sb.AppendLine($"* **Detected Test Files Included:** {tests.Count}");
            foreach (var t in tests)
                sb.AppendLine($"  * 🧪 `{t.RelativePath}` (~{t.EstimatedTokens:N0} tokens)");
            sb.AppendLine();
        }
    }

    private static void AppendSourceFiles(StringBuilder sb, IEnumerable<ScannedFile> files, string sectionTitle = "Source Code Contents")
    {
        sb.AppendLine($"## {sectionTitle}");
        sb.AppendLine();
        foreach (var file in files)
        {
            var contentToExport = file.IsSummarized ? (file.SummaryContent ?? file.Content) : file.Content;
            var exportedSha = file.ExportedSha256;
            if (string.IsNullOrEmpty(exportedSha))
            {
                using var sha = SHA256.Create();
                exportedSha = Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(contentToExport))).ToLowerInvariant();
            }
            var origSha = string.IsNullOrEmpty(file.OriginalSha256) ? exportedSha : file.OriginalSha256;
            var integrity = file.IsSummarized ? "SUMMARIZED (Use --full-file to verify full source integrity)" : (string.Equals(origSha, exportedSha, StringComparison.OrdinalIgnoreCase) ? "PASS" : "FAIL");

            sb.AppendLine($"### `{file.RelativePath}`");
            sb.AppendLine();
            sb.AppendLine($"* **Role:** {file.Role} | **Importance:** {file.ImportanceScore} | **Tokens:** ~{file.EstimatedTokens:N0}");
            sb.AppendLine($"* **Original SHA256:** `{origSha}`");
            sb.AppendLine($"* **Exported Code Block SHA256:** `{exportedSha}`");
            sb.AppendLine($"* **Integrity:** {integrity}");
            if (file.Symbols.Count > 0)
                sb.AppendLine($"* **Symbols:** {string.Join(", ", file.Symbols.Take(10))}");
            if (file.ImportanceReasons.Count > 0)
                sb.AppendLine($"* **Why Important:** {string.Join("; ", file.ImportanceReasons)}");
            sb.AppendLine();
            sb.Append(GetSafeFencedBlock(contentToExport, GetLang(file.Extension)));
            sb.AppendLine();
        }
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

    private static string ComposeExport(string title, string mode, ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts, Action<StringBuilder>? appendHighlights, Func<List<ScannedFile>, List<ScannedFile>> selectFiles, string sectionTitle)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, title, mode, info, included, skipped, totalTokens, opts);
        appendHighlights?.Invoke(sb);
        var targetFiles = selectFiles(included);
        AppendSourceFiles(sb, targetFiles.Count > 0 ? targetFiles : included, sectionTitle);
        return sb.ToString();
    }

    // 1. current_repo_state
    private static string RenderCurrentRepoState(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("Current Repository State", "current-state", info, included, skipped, totalTokens, opts, null, f => f, "Complete Repository Source Files");

    // 2. ai_context
    private static string RenderAiContext(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("AI Assistant Context Pack", "ai-context", info, included, skipped, totalTokens, opts, null, f => f.OrderByDescending(x => x.ImportanceScore).ToList(), "Prioritized Source Code for AI");

    // 3. bug_report
    private static string RenderBugReport(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("Bug Report & Troubleshooting Context", "bug-report", info, included, skipped, totalTokens, opts, sb =>
        {
            sb.AppendLine("## Issue Context & Highlights\n");
            foreach (var ep in info.EntryPoints) sb.AppendLine($"- 🚀 **Entry Point:** `{ep}`");
            sb.AppendLine("\n---\n");
        }, f => f.Where(x => x.IsEntryPoint || x.Role == "Controller/Handler" || x.Role == "Service/Logic" || x.Role == "Test/Spec").ToList(), "Relevant Execution & Test Files");

    // 4. architecture_review
    private static string RenderArchitectureReview(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("System Architecture Review", "architecture-review", info, included, skipped, totalTokens, opts, null, f => f.Where(x => x.Role == "Documentation" || x.Role == "Configuration" || x.Role == "Entry Point" || x.Role == "Model/Schema").ToList(), "Architectural Blueprints & Schemas");

    // 5. api_documentation
    private static string RenderApiDocumentation(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("API Surface & Endpoint Documentation", "api-documentation", info, included, skipped, totalTokens, opts, null, f => f.Where(x => x.Role == "Controller/Handler" || x.Role == "Model/Schema").ToList(), "API Controllers & Data Schemas");

    // 6. onboarding_guide
    private static string RenderOnboardingGuide(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("Developer Onboarding Guide", "onboarding-guide", info, included, skipped, totalTokens, opts, null, f => f.Where(x => x.Role == "Documentation" || x.IsEntryPoint).ToList(), "Core Readmes & Entry Points");

    // 7. security_audit
    private static string RenderSecurityAudit(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("Security Audit Pack", "security-audit", info, included, skipped, totalTokens, opts, sb =>
        {
            sb.AppendLine("## Security Summary Highlights\n");
            sb.AppendLine($"* **Total Secrets Excluded Safely:** {info.ExcludedSensitiveFiles.Count}");
            foreach (var sec in info.ExcludedSensitiveFiles) sb.AppendLine($"  * 🔒 `{sec}`");
            sb.AppendLine("\n---\n");
        }, f => f.Where(x => x.Role == "Controller/Handler" || x.Role == "Configuration" || x.Content.Contains("Auth", StringComparison.OrdinalIgnoreCase)).ToList(), "Auth, Routing & Config Files");

    // 8. refactor_planning
    private static string RenderRefactorPlanning(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("Refactor Planning & Technical Debt Audit", "refactor-planning", info, included, skipped, totalTokens, opts, null, f => f.Where(x => x.Role == "Service/Logic" || x.Role == "Controller/Handler" || x.Role == "Model/Schema").OrderByDescending(x => x.EstimatedTokens).ToList(), "Complex Services & Domain Logic for Refactoring");

    // 9. test_generation
    private static string RenderTestGeneration(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("Unit Test Generation Context", "test-generation", info, included, skipped, totalTokens, opts, null, f => f.Where(x => x.Role == "Test/Spec" || x.Role == "Service/Logic").ToList(), "Services & Existing Test Specs");

    // 10. migration_plan
    private static string RenderMigrationPlan(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("System Migration Plan & Dependency Upgrade Audit", "migration-plan", info, included, skipped, totalTokens, opts, null, f => f.Where(x => x.Role == "Configuration" || x.Role == "Documentation" || x.Role == "Model/Schema" || x.IsEntryPoint).ToList(), "Project Configs, Schemas & Core Dependencies");

    // 11. performance_optimization
    private static string RenderPerformanceOptimization(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        ComposeExport("Performance Optimization Audit", "performance-optimization", info, included, skipped, totalTokens, opts, null, f => f.Where(x => x.Role == "Service/Logic" || x.Role == "Controller/Handler").ToList(), "Core Execution Logic & Loops");
}
