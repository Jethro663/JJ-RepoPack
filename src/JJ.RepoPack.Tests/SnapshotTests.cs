using System;
using System.IO;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Exporting;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using Xunit;

namespace JJ.RepoPack.Tests;

public class SnapshotTests : IDisposable
{
    private readonly string _testDir;

    public SnapshotTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "JJ_Snapshot_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDir))
            try { Directory.Delete(_testDir, true); } catch { }
    }

    [Fact]
    public async Task MarkdownExporter_ExportToFileAsync_GeneratesCompleteGoldenSnapshot()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, "Program.cs"), "using System;\nclass Program { static void Main() { Console.WriteLine(\"Hello\"); } }");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "README.md"), "# Test Project\nSample doc.");

        var scanOpts = new ScanOptions { RootPath = _testDir };
        var scanner = new RepositoryScanner(scanOpts);
        var info = await scanner.ScanAsync();
        info.ProjectName = "GoldenTestProject";

        var outPath = Path.Combine(_testDir, "output.md");
        var exportOpts = new ExportOptions
        {
            ExportMode = "ai-context",
            TokenBudget = "unlimited",
            OutputPath = outPath
        };

        var exporter = new MarkdownExporter(exportOpts);
        await exporter.ExportToFileAsync(info);

        Assert.True(File.Exists(outPath));
        var content = await File.ReadAllTextAsync(outPath);

        Assert.Contains("# GoldenTestProject — AI Assistant Context Pack", content);
        Assert.Contains("### Repository Tree Map (`repo-map.json`)", content);
        Assert.Contains("Program.cs", content);
        Assert.Contains("README.md", content);
        Assert.Contains("## Prioritized Source Code for AI", content);
        Assert.Contains("class Program", content);
    }

    [Fact]
    public async Task TemplateEngine_AllowSecrets_InjectsDangerBanner()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, "app.cs"), "class App {}");
        var scanOpts = new ScanOptions { RootPath = _testDir };
        var scanner = new RepositoryScanner(scanOpts);
        var info = await scanner.ScanAsync();
        info.ProjectName = "SecTestProject";

        var exportOpts = new ExportOptions
        {
            ExportMode = "security-audit",
            AllowSecrets = true
        };

        var rendered = TemplateEngine.RenderTemplate(info, exportOpts);

        Assert.Contains("[!DANGER]", rendered);
        Assert.Contains("CRITICAL WARNING", rendered);
        Assert.Contains("# SecTestProject — Security Audit Pack", rendered);
    }

    [Fact]
    public async Task TemplateEngine_OnlyChangedFiles_InjectsDiffScopeBanner()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, "app.cs"), "class App {}");
        var scanOpts = new ScanOptions { RootPath = _testDir };
        var scanner = new RepositoryScanner(scanOpts);
        var info = await scanner.ScanAsync();
        info.ProjectName = "BugTestProject";

        var exportOpts = new ExportOptions
        {
            ExportMode = "bug-report",
            OnlyChangedFiles = true,
            ChangedSinceRef = "main"
        };

        var rendered = TemplateEngine.RenderTemplate(info, exportOpts);

        Assert.Contains("Diff Scope:** Changed files only (since `main`)", rendered);
        Assert.Contains("# BugTestProject — Bug Report & Troubleshooting Context", rendered);
    }

    [Theory]
    [InlineData("current-state")]
    [InlineData("ai-context")]
    [InlineData("bug-report")]
    [InlineData("architecture-review")]
    [InlineData("api-documentation")]
    [InlineData("onboarding-guide")]
    [InlineData("security-audit")]
    [InlineData("refactor-planning")]
    [InlineData("test-generation")]
    [InlineData("migration-plan")]
    [InlineData("performance-optimization")]
    public async Task TemplateEngine_AllModes_RenderSuccessfullyWithoutExceptions(string mode)
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, "service.cs"), "public class Service {}");
        var scanOpts = new ScanOptions { RootPath = _testDir };
        var scanner = new RepositoryScanner(scanOpts);
        var info = await scanner.ScanAsync();

        var exportOpts = new ExportOptions
        {
            ExportMode = mode,
            TokenBudget = "128k"
        };

        var rendered = TemplateEngine.RenderTemplate(info, exportOpts);

        Assert.NotNull(rendered);
        Assert.NotEmpty(rendered);
        Assert.Contains("Service", rendered);
    }
}
