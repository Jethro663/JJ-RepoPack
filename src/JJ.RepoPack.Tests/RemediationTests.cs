using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Exporting;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using JJ.RepoPack.Core.Tokenization;
using Xunit;

namespace JJ.RepoPack.Tests;

public class RemediationTests : IDisposable
{
    private readonly string _testDir;

    public RemediationTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "JJ_RepoPack_RemediationTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDir))
        {
            try { Directory.Delete(_testDir, true); } catch { }
        }
    }

    [Fact]
    public void TokenEstimator_NamedBudgets_WorkCorrectly()
    {
        Assert.Equal(8_000, TokenEstimator.GetBudgetLimit("tiny"));
        Assert.Equal(32_000, TokenEstimator.GetBudgetLimit("small"));
        Assert.Equal(64_000, TokenEstimator.GetBudgetLimit("medium"));
        Assert.Equal(128_000, TokenEstimator.GetBudgetLimit("large"));
        Assert.Equal(300_000, TokenEstimator.GetBudgetLimit("huge"));
        Assert.Equal(int.MaxValue, TokenEstimator.GetBudgetLimit("unlimited"));
        Assert.Equal(50_000, TokenEstimator.GetBudgetLimit("50k"));
        Assert.Equal(2_000_000, TokenEstimator.GetBudgetLimit("2m"));
    }

    [Fact]
    public void ImportanceScorer_ExplainableScoring_ReturnsReasons()
    {
        var file = new ScannedFile
        {
            FileName = "README.md",
            RelativePath = "README.md",
            Role = "Documentation",
            IsEntryPoint = true
        };

        int score = ImportanceScorer.ScoreFile(file);
        Assert.True(score > 80);
        Assert.NotEmpty(file.ImportanceReasons);
        Assert.Contains(file.ImportanceReasons, r => r.Contains("README", StringComparison.OrdinalIgnoreCase) || r.Contains("documentation", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task RepositoryScanner_ComputesSha256_And_AppliesLargeFilePolicy()
    {
        var srcDir = Path.Combine(_testDir, "src");
        Directory.CreateDirectory(srcDir);

        var normalPath = Path.Combine(srcDir, "app.cs");
        var normalCode = "using System;\nclass App { }";
        await File.WriteAllTextAsync(normalPath, normalCode);

        // Generate huge file (>30k tokens = >120k chars)
        var hugePath = Path.Combine(srcDir, "huge.cs");
        var hugeCode = "using System;\nclass Huge {\n" + new string('/', 150_000) + "\n}";
        await File.WriteAllTextAsync(hugePath, hugeCode);

        var options = new ScanOptions
        {
            RootPath = _testDir,
            SummarizeLargeFiles = true
        };

        var scanner = new RepositoryScanner(options);
        var info = await scanner.ScanAsync();

        var appFile = info.Files.FirstOrDefault(f => f.FileName == "app.cs");
        Assert.NotNull(appFile);
        Assert.NotEmpty(appFile.OriginalSha256);
        Assert.Equal(appFile.OriginalSha256, appFile.ExportedSha256);
        Assert.False(appFile.IsSummarized);

        var hugeFile = info.Files.FirstOrDefault(f => f.FileName == "huge.cs");
        Assert.NotNull(hugeFile);
        Assert.NotEmpty(hugeFile.OriginalSha256);
        Assert.True(hugeFile.IsSummarized);
        Assert.Contains("Huge file", hugeFile.SummaryReason);
        Assert.Contains("--full-file", hugeFile.HowToInclude);
    }

    [Fact]
    public void TemplateEngine_RendersSecurityAndBudgetReports()
    {
        var info = new ProjectInfo
        {
            ProjectName = "AuditApp",
            TotalFiles = 2,
            Files = new List<ScannedFile>
            {
                new ScannedFile { FileName = "main.cs", RelativePath = "main.cs", Extension = ".cs", Content = "class Main {}", EstimatedTokens = 10, ImportanceScore = 90, OriginalSha256 = "1234abcd", ExportedSha256 = "1234abcd" },
                new ScannedFile { FileName = "big.cs", RelativePath = "big.cs", Extension = ".cs", Content = "class Big {}", EstimatedTokens = 5000, ImportanceScore = 10 }
            },
            ExcludedSensitiveFiles = new List<string> { ".env.production" }
        };

        var opts = new ExportOptions
        {
            TokenBudget = "100", // Will include main.cs, skip big.cs
            IncludeSkippedReport = true,
            IncludeSecurityReport = true
        };

        var rendered = TemplateEngine.RenderTemplate(info, opts);

        Assert.Contains("## Token Budget & Skipped Files Report", rendered);
        Assert.Contains("## Security & Secret Scan Report", rendered);
        Assert.Contains(".env.production", rendered);
        Assert.Contains("--allow-secrets", rendered);
        Assert.Contains("Original SHA256", rendered);
        Assert.Contains("Integrity:** PASS", rendered);
    }

    [Fact]
    public void TemplateEngine_All11Modes_RenderStandardizedSectionsAndConfidence()
    {
        var info = new ProjectInfo
        {
            ProjectName = "FullTestApp",
            TotalFiles = 3,
            Files = new List<ScannedFile>
            {
                new ScannedFile { FileName = "app.cs", RelativePath = "src/app.cs", Extension = ".cs", Content = "class App {}", EstimatedTokens = 10, ImportanceScore = 90, OriginalSha256 = "1234abcd", ExportedSha256 = "1234abcd", Role = "Service/Logic" },
                new ScannedFile { FileName = "model.cs", RelativePath = "src/model.cs", Extension = ".cs", Content = "class Model {}", EstimatedTokens = 10, ImportanceScore = 80, OriginalSha256 = "5678efgh", ExportedSha256 = "5678efgh", Role = "Model/Schema" },
                new ScannedFile { FileName = "app.test.cs", RelativePath = "test/app.test.cs", Extension = ".cs", Content = "class AppTest {}", EstimatedTokens = 10, ImportanceScore = 70, OriginalSha256 = "9012ijkl", ExportedSha256 = "9012ijkl", Role = "Test/Spec" }
            },
            DetectedTechnologies = new List<DetectedTechnology>
            {
                new DetectedTechnology { Name = ".NET / C#", Category = "Platform", Evidence = "*.csproj found", Confidence = 100 }
            },
            EntryPoints = new List<string> { "src/app.cs" },
            ApiEndpoints = new List<ApiEndpoint>
            {
                new ApiEndpoint { Method = "GET", Path = "/api/health", Handler = "GetHealth", File = "src/app.cs" }
            }
        };

        var modes = new[]
        {
            "current-state", "ai-context", "bug-report", "architecture-review",
            "api-documentation", "onboarding-guide", "security-audit", "refactor-planning",
            "test-generation", "migration-plan", "performance-optimization"
        };

        foreach (var mode in modes)
        {
            var opts = new ExportOptions { ExportMode = mode, TokenBudget = "unlimited" };
            var rendered = TemplateEngine.RenderTemplate(info, opts);

            Assert.Contains("# FullTestApp —", rendered);
            Assert.Contains("## Suggested AI System Prompt", rendered);
            Assert.Contains("## Detected Stack & Repository Structure", rendered);
            Assert.Contains("| Confidence |", rendered);
            Assert.Contains("100%", rendered);
            Assert.Contains("### Repository Tree Map (`repo-map.json`)", rendered);
            Assert.Contains("### Architecture Summary & Entry Points", rendered);
            Assert.Contains("### API Surface & HTTP Endpoints", rendered);
            Assert.Contains("### Database, Schemas & Models", rendered);
            Assert.Contains("### Test Coverage Map", rendered);
        }
    }
}

