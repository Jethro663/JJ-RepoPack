using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using JJ.RepoPack.Core.Tokenization;
using Xunit;

namespace JJ.RepoPack.Tests;

public class ConfigAndTargetingTests : IDisposable
{
    private readonly string _testDir;

    public ConfigAndTargetingTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "JJ_ConfigTargeting_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDir))
            try { Directory.Delete(_testDir, true); } catch { }
    }

    [Fact]
    public async Task ConfigLoader_LoadsJjpackJson_AndMapsToOptions()
    {
        var configJson = @"{
          ""defaultMode"": ""ai-context"",
          ""defaultBudget"": ""300k"",
          ""allowSecrets"": true,
          ""includeFiles"": [ ""special.txt"" ],
          ""excludeFiles"": [ ""ignore_me.cs"" ],
          ""fullFiles"": [ ""important.cs"" ],
          ""largeFileThreshold"": 25000
        }";
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".jjpack.json"), configJson);

        var config = await ConfigLoader.LoadFromDirectoryAsync(_testDir);
        Assert.Equal("ai-context", config.DefaultMode);
        Assert.Equal("300k", config.DefaultBudget);
        Assert.True(config.AllowSecrets);
        Assert.Contains("special.txt", config.IncludeFiles!);
        Assert.Contains("ignore_me.cs", config.ExcludeFiles!);
        Assert.Contains("important.cs", config.FullFiles!);
        Assert.Equal(25000, config.LargeFileThreshold);

        var scanOpts = ConfigLoader.CreateScanOptions(config, _testDir);
        Assert.True(scanOpts.AllowSecrets);
        Assert.False(scanOpts.ExcludeSensitiveFiles);
        Assert.Contains("special.txt", scanOpts.IncludeFiles);
        Assert.Contains("ignore_me.cs", scanOpts.ExcludeFiles);
        Assert.Contains("important.cs", scanOpts.FullFilePaths);
        Assert.Equal(25000, scanOpts.LargeFileThreshold);

        var exportOpts = ConfigLoader.CreateExportOptions(config);
        Assert.Equal("ai-context", exportOpts.ExportMode);
        Assert.Equal("300k", exportOpts.TokenBudget);
        Assert.True(exportOpts.AllowSecrets);
    }

    [Fact]
    public async Task RepositoryScanner_ExcludeFiles_PreventsInclusion()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, "normal.cs"), "public class Normal {}");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "excluded.cs"), "public class Excluded {}");

        var opts = new ScanOptions
        {
            RootPath = _testDir,
            ExcludeFiles = { "excluded.cs" }
        };

        var scanner = new RepositoryScanner(opts);
        var info = await scanner.ScanAsync();

        Assert.Contains(info.Files, f => f.FileName == "normal.cs");
        Assert.DoesNotContain(info.Files, f => f.FileName == "excluded.cs");
    }

    [Fact]
    public async Task RepositoryScanner_IncludeFiles_OverridesIgnores_AndAssignsTopPriority()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".gitignore"), "ignored.cs\n");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "ignored.cs"), "public class Ignored {}");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "normal.cs"), "public class Normal {}");

        var opts = new ScanOptions
        {
            RootPath = _testDir,
            RespectGitignore = true,
            IncludeFiles = { "ignored.cs" }
        };

        var scanner = new RepositoryScanner(opts);
        var info = await scanner.ScanAsync();

        var ignoredFile = info.Files.FirstOrDefault(f => f.FileName == "ignored.cs");
        Assert.NotNull(ignoredFile);
        Assert.Equal(10000, ignoredFile!.ImportanceScore);
        Assert.Contains("Manually targeted via --include-file", ignoredFile.ImportanceReasons);
    }

    [Fact]
    public async Task RepositoryScanner_AllowSecrets_IncludesSensitiveFiles_WithIsSensitiveFlag()
    {
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".env"), "SECRET_KEY=12345");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "app.cs"), "public class App {}");

        var opts = new ScanOptions
        {
            RootPath = _testDir,
            ExcludeSensitiveFiles = false,
            AllowSecrets = true
        };

        var scanner = new RepositoryScanner(opts);
        var info = await scanner.ScanAsync();

        var envFile = info.Files.FirstOrDefault(f => f.FileName == ".env");
        Assert.NotNull(envFile);
        Assert.True(envFile!.IsSensitive);
        Assert.Empty(info.ExcludedSensitiveFiles);
    }
}
