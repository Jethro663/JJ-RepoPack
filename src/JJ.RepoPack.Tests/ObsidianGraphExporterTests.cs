using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Exporting;
using JJ.RepoPack.Core.Models;
using Xunit;

namespace JJ.RepoPack.Tests;

public class ObsidianGraphExporterTests : IDisposable
{
    private readonly string _testDir;

    public ObsidianGraphExporterTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "JJ_ObsidianGraphTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDir))
        {
            try { Directory.Delete(_testDir, true); } catch { }
        }
    }

    [Theory]
    [InlineData("src/Services/UserService.cs", "src_Services_UserService_cs")]
    [InlineData("models\\User.cs", "models_User_cs")]
    [InlineData("index.d.ts", "index_d_ts")]
    [InlineData("app - spec .js", "app___spec__js")]
    public void SanitizeFilename_RemovesSpecialCharacters(string input, string expected)
    {
        var actual = ObsidianGraphExporter.SanitizeFilename(input);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Entry Point", true, "entry_points")]
    [InlineData("Controller/Handler", false, "controllers")]
    [InlineData("Service/Logic", false, "services")]
    [InlineData("Model/Schema", false, "models")]
    [InlineData("Test/Spec", false, "tests")]
    [InlineData("Configuration", false, "configs_and_docs")]
    [InlineData("Documentation", false, "configs_and_docs")]
    [InlineData("Unknown Role", false, "other")]
    public void GetRoleFolder_MapsRolesCorrectly(string role, bool isEntryPoint, string expectedFolder)
    {
        var file = new ScannedFile { Role = role, IsEntryPoint = isEntryPoint };
        var actual = ObsidianGraphExporter.GetRoleFolder(file);
        Assert.Equal(expectedFolder, actual);
    }

    [Fact]
    public async Task ExportGraphAsync_CreatesExpectedFoldersAndWikilinks()
    {
        var info = new ProjectInfo
        {
            ProjectName = "TestRepo",
            RootPath = _testDir,
            TotalFiles = 3,
            EstimatedTokens = 1000,
            Files = new List<ScannedFile>
            {
                new()
                {
                    FileName = "Program.cs",
                    RelativePath = "Program.cs",
                    Role = "Entry Point",
                    IsEntryPoint = true,
                    Extension = ".cs",
                    Content = "class Program { static void Main() { var c = new UserController(); } }",
                    Symbols = new List<string> { "Program" },
                    ImportanceScore = 100,
                    EstimatedTokens = 20
                },
                new()
                {
                    FileName = "UserController.cs",
                    RelativePath = "Controllers/UserController.cs",
                    Role = "Controller/Handler",
                    Extension = ".cs",
                    Content = "public class UserController { public User Get() => new User(); }",
                    Symbols = new List<string> { "UserController" },
                    ImportanceScore = 90,
                    EstimatedTokens = 30
                },
                new()
                {
                    FileName = "User.cs",
                    RelativePath = "Models/User.cs",
                    Role = "Model/Schema",
                    Extension = ".cs",
                    Content = "public class User { public string Name { get; set; } }",
                    Symbols = new List<string> { "User" },
                    ImportanceScore = 80,
                    EstimatedTokens = 15
                }
            }
        };

        var exporter = new ObsidianGraphExporter();
        var options = new ExportOptions { ExportMode = "architecture-review", TokenBudget = "unlimited" };
        var vaultPath = Path.Combine(_testDir, "vault");

        await exporter.ExportGraphAsync(info, vaultPath, options);

        // Verify index file
        var indexFile = Path.Combine(vaultPath, "00_README_AND_OVERVIEW.md");
        Assert.True(File.Exists(indexFile));
        var indexContent = await File.ReadAllTextAsync(indexFile);
        Assert.Contains("Principal Systems Architect & Structural Evaluator", indexContent);
        Assert.Contains("[[01_ARCHITECTURE_TREE]]", indexContent);
        Assert.Contains("[[controllers/Controllers_UserController_cs]]", indexContent);

        // Verify controller file and wikilink dependency to User model
        var controllerFile = Path.Combine(vaultPath, "controllers", "Controllers_UserController_cs.md");
        Assert.True(File.Exists(controllerFile));
        var controllerContent = await File.ReadAllTextAsync(controllerFile);
        Assert.Contains("[[models/Models_User_cs]]", controllerContent);
        Assert.Contains("public class UserController", controllerContent);
    }

    [Fact]
    public async Task ExportGraphAsync_CleansExistingFiles()
    {
        var vaultPath = Path.Combine(_testDir, "vault_clean");
        var controllerDir = Path.Combine(vaultPath, "controllers");
        Directory.CreateDirectory(controllerDir);
        var staleFile = Path.Combine(controllerDir, "StaleDeletedFile_cs.md");
        await File.WriteAllTextAsync(staleFile, "stale content");

        var info = new ProjectInfo
        {
            ProjectName = "CleanTest",
            RootPath = _testDir,
            Files = new List<ScannedFile>
            {
                new()
                {
                    FileName = "NewController.cs",
                    RelativePath = "NewController.cs",
                    Role = "Controller/Handler",
                    Extension = ".cs",
                    Content = "class NewController {}",
                    EstimatedTokens = 10
                }
            }
        };

        var exporter = new ObsidianGraphExporter();
        await exporter.ExportGraphAsync(info, vaultPath, new ExportOptions());

        Assert.False(File.Exists(staleFile));
        Assert.True(File.Exists(Path.Combine(controllerDir, "NewController_cs.md")));
    }
}
