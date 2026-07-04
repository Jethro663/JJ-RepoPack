using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using JJ.RepoPack.Core.Security;
using JJ.RepoPack.Core.Tokenization;
using Xunit;

namespace JJ.RepoPack.Tests;

public class ScannerTests : IDisposable
{
    private readonly string _testDir;

    public ScannerTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "JJ_RepoPack_Test_" + Guid.NewGuid().ToString("N"));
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
    public void FileTypeRegistry_DetectsKnownFiles()
    {
        Assert.True(FileTypeRegistry.IsKnownTextFile("main.cs"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("app.ts"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("Dockerfile"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("package.json"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("image.png"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("app.exe"));
    }

    [Fact]
    public void SecretDetector_DetectsSensitiveFilesAndContent()
    {
        Assert.True(SecretDetector.IsSensitiveFile(".env"));
        Assert.True(SecretDetector.IsSensitiveFile(".env.local"));
        Assert.True(SecretDetector.IsSensitiveFile("id_rsa.pem"));
        Assert.True(SecretDetector.IsSensitiveFile("credentials.json"));
        Assert.False(SecretDetector.IsSensitiveFile("index.ts"));

        var safeContent = "const x = 42;";
        var secretContent = "const API_KEY = \"mock_secret_key_1234567890abcdef1234567890abcdef\";";

        Assert.False(SecretDetector.ContainsSensitiveContent(safeContent));
        Assert.True(SecretDetector.ContainsSensitiveContent(secretContent));
    }

    [Fact]
    public void TokenEstimator_FiltersByBudget()
    {
        var files = new[]
        {
            new ScannedFile { RelativePath = "a.cs", CharacterCount = 400, EstimatedTokens = 100, ImportanceScore = 100 },
            new ScannedFile { RelativePath = "b.cs", CharacterCount = 400, EstimatedTokens = 100, ImportanceScore = 50 },
            new ScannedFile { RelativePath = "c.cs", CharacterCount = 400, EstimatedTokens = 100, ImportanceScore = 10 }
        };

        var (included, skipped, totalTokens) = TokenEstimator.FilterByBudget(files, "250"); // 250 tokens budget
        Assert.Equal(2, included.Count);
        Assert.Single(skipped);
        Assert.Contains(included, f => f.RelativePath == "a.cs");
        Assert.Contains(included, f => f.RelativePath == "b.cs");
        Assert.Equal("c.cs", skipped.First().RelativePath);
    }

    [Fact]
    public async Task RepositoryScanner_ScansAndFiltersNoise()
    {
        // Setup test workspace
        var srcDir = Path.Combine(_testDir, "src");
        var nodeModules = Path.Combine(_testDir, "node_modules");
        Directory.CreateDirectory(srcDir);
        Directory.CreateDirectory(nodeModules);

        await File.WriteAllTextAsync(Path.Combine(srcDir, "main.cs"), "using System;\nclass Program { static void Main() {} }");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "README.md"), "# Test Project");
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".env"), "API_KEY=secret_123456789");
        await File.WriteAllTextAsync(Path.Combine(nodeModules, "index.js"), "console.log('noise');");

        var options = new ScanOptions
        {
            RootPath = _testDir,
            ExcludeSensitiveFiles = true
        };

        var scanner = new RepositoryScanner(options);
        var info = await scanner.ScanAsync();

        Assert.Equal(_testDir, info.RootPath);
        Assert.Equal(2, info.TotalFiles); // main.cs and README.md
        Assert.Contains(info.Files, f => f.FileName == "main.cs");
        Assert.Contains(info.Files, f => f.FileName == "README.md");
        Assert.DoesNotContain(info.Files, f => f.FileName == "index.js"); // node_modules excluded
        Assert.DoesNotContain(info.Files, f => f.FileName == ".env"); // secret excluded
        Assert.Single(info.ExcludedSensitiveFiles);
    }
}
