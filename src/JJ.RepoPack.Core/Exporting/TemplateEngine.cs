using System;
using System.Collections.Generic;
using System.Linq;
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

    private static void AppendHeader(StringBuilder sb, string title, string mode, ProjectInfo info, int includedCount, int skippedCount, int totalTokens, string budget)
    {
        sb.AppendLine($"# {info.ProjectName} — {title}");
        sb.AppendLine();
        sb.AppendLine($"> **Mode:** `{mode}` | **Generated:** {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC  ");
        sb.AppendLine($"> **Files Included:** {includedCount} / {info.TotalFiles} ({skippedCount} skipped due to budget)  ");
        sb.AppendLine($"> **Estimated Tokens:** ~{totalTokens:N0} (Budget: {budget})");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
    }

    private static void AppendStackAndTree(StringBuilder sb, ProjectInfo info)
    {
        sb.AppendLine("## 1. Detected Stack & Repository Structure");
        sb.AppendLine();
        if (info.DetectedTechnologies.Count > 0)
        {
            sb.AppendLine("| Technology | Category | Evidence |");
            sb.AppendLine("| --- | --- | --- |");
            foreach (var t in info.DetectedTechnologies)
                sb.AppendLine($"| **{t.Name}** | {t.Category} | `{t.Evidence}` |");
            sb.AppendLine();
        }
        sb.AppendLine("### Repository Tree Map (`repo-map.json`)");
        sb.AppendLine("```txt");
        sb.Append(RepoMapGenerator.GenerateAsciiTree(info));
        sb.AppendLine("```");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
    }

    private static void AppendSourceFiles(StringBuilder sb, IEnumerable<ScannedFile> files, string sectionTitle = "Source Code Contents")
    {
        sb.AppendLine($"## {sectionTitle}");
        sb.AppendLine();
        foreach (var file in files)
        {
            sb.AppendLine($"### `{file.RelativePath}`");
            sb.AppendLine();
            sb.AppendLine($"* **Role:** {file.Role} | **Importance:** {file.ImportanceScore} | **Tokens:** ~{file.EstimatedTokens:N0}");
            if (file.Symbols.Count > 0)
                sb.AppendLine($"* **Symbols:** {string.Join(", ", file.Symbols.Take(10))}");
            sb.AppendLine();
            sb.AppendLine($"```{GetLang(file.Extension)}");
            sb.AppendLine(file.Content.TrimEnd());
            sb.AppendLine("```");
            sb.AppendLine();
        }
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

    // 1. current_repo_state
    private static string RenderCurrentRepoState(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "Current Repository State", "current-state", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        AppendStackAndTree(sb, info);
        if (info.ApiEndpoints.Count > 0)
        {
            sb.AppendLine("## 2. API Endpoints");
            sb.AppendLine();
            sb.AppendLine("| Method | Path | Handler | File |");
            sb.AppendLine("| --- | --- | --- | --- |");
            foreach (var ep in info.ApiEndpoints)
                sb.AppendLine($"| **{ep.Method}** | `{ep.Path}` | `{ep.Handler}` | `{ep.File}` |");
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
        }
        AppendSourceFiles(sb, included);
        return sb.ToString();
    }

    // 2. ai_context
    private static string RenderAiContext(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "AI Assistant Context Pack", "ai-context", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        AppendStackAndTree(sb, info);
        AppendSourceFiles(sb, included.OrderByDescending(f => f.ImportanceScore), "Prioritized Source Code for AI");
        return sb.ToString();
    }

    // 3. bug_report
    private static string RenderBugReport(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "Bug Report & Troubleshooting Context", "bug-report", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        sb.AppendLine("## 1. Issue Context & Entry Points");
        sb.AppendLine();
        foreach (var ep in info.EntryPoints)
            sb.AppendLine($"- 🚀 **Entry Point:** `{ep}`");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        var bugFiles = included.Where(f => f.IsEntryPoint || f.Role == "Controller/Handler" || f.Role == "Service/Logic" || f.Role == "Test/Spec").ToList();
        AppendSourceFiles(sb, bugFiles.Count > 0 ? bugFiles : included, "Relevant Execution & Test Files");
        return sb.ToString();
    }

    // 4. architecture_review
    private static string RenderArchitectureReview(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "System Architecture Review", "architecture-review", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        AppendStackAndTree(sb, info);
        var archFiles = included.Where(f => f.Role == "Documentation" || f.Role == "Configuration" || f.Role == "Entry Point" || f.Role == "Model/Schema").ToList();
        AppendSourceFiles(sb, archFiles.Count > 0 ? archFiles : included, "Architectural Blueprints & Schemas");
        return sb.ToString();
    }

    // 5. api_documentation
    private static string RenderApiDocumentation(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "API Surface & Endpoint Documentation", "api-documentation", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        sb.AppendLine("## 1. All Detected HTTP Endpoints");
        sb.AppendLine();
        sb.AppendLine("| Method | Path | Handler | Source File |");
        sb.AppendLine("| --- | --- | --- | --- |");
        foreach (var ep in info.ApiEndpoints)
            sb.AppendLine($"| **{ep.Method}** | `{ep.Path}` | `{ep.Handler}` | `{ep.File}` |");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        var apiFiles = included.Where(f => f.Role == "Controller/Handler" || f.Role == "Model/Schema").ToList();
        AppendSourceFiles(sb, apiFiles.Count > 0 ? apiFiles : included, "API Controllers & Data Schemas");
        return sb.ToString();
    }

    // 6. onboarding_guide
    private static string RenderOnboardingGuide(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "Developer Onboarding Guide", "onboarding-guide", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        AppendStackAndTree(sb, info);
        var docsAndEntry = included.Where(f => f.Role == "Documentation" || f.IsEntryPoint).ToList();
        AppendSourceFiles(sb, docsAndEntry.Count > 0 ? docsAndEntry : included, "Core Readmes & Entry Points");
        return sb.ToString();
    }

    // 7. security_audit
    private static string RenderSecurityAudit(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "Security Audit Pack", "security-audit", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        sb.AppendLine("## 1. Security Summary & Excluded Secrets");
        sb.AppendLine();
        sb.AppendLine($"* **Total Secrets Excluded Safely:** {info.ExcludedSensitiveFiles.Count}");
        foreach (var sec in info.ExcludedSensitiveFiles)
            sb.AppendLine($"  * 🔒 `{sec}`");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        var secFiles = included.Where(f => f.Role == "Controller/Handler" || f.Role == "Configuration" || f.Content.Contains("Auth", StringComparison.OrdinalIgnoreCase)).ToList();
        AppendSourceFiles(sb, secFiles.Count > 0 ? secFiles : included, "Auth, Routing & Config Files");
        return sb.ToString();
    }

    // 8. refactor_planning
    private static string RenderRefactorPlanning(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        RenderAiContext(info, included, skipped, totalTokens, opts);

    // 9. test_generation
    private static string RenderTestGeneration(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "Unit Test Generation Context", "test-generation", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        var testAndServices = included.Where(f => f.Role == "Test/Spec" || f.Role == "Service/Logic").ToList();
        AppendSourceFiles(sb, testAndServices.Count > 0 ? testAndServices : included, "Services & Existing Test Specs");
        return sb.ToString();
    }

    // 10. migration_plan
    private static string RenderMigrationPlan(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts) =>
        RenderCurrentRepoState(info, included, skipped, totalTokens, opts);

    // 11. performance_optimization
    private static string RenderPerformanceOptimization(ProjectInfo info, List<ScannedFile> included, List<ScannedFile> skipped, int totalTokens, ExportOptions opts)
    {
        var sb = new StringBuilder();
        AppendHeader(sb, "Performance Optimization Audit", "performance-optimization", info, included.Count, skipped.Count, totalTokens, opts.TokenBudget);
        var perfFiles = included.Where(f => f.Role == "Service/Logic" || f.Role == "Controller/Handler").ToList();
        AppendSourceFiles(sb, perfFiles.Count > 0 ? perfFiles : included, "Core Execution Logic & Loops");
        return sb.ToString();
    }
}
