using System;
using System.Linq;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Models;
using Xunit;

namespace JJ.RepoPack.Tests;

public class RoleAndImportanceTests
{
    private static ScannedFile MakeFile(string name, string? relPath = null, string? content = null, int tokens = 100)
    {
        return new ScannedFile
        {
            FileName = name,
            Extension = System.IO.Path.GetExtension(name),
            RelativePath = relPath ?? name,
            Content = content ?? "",
            EstimatedTokens = tokens
        };
    }

    [Fact]
    public void ClassifyRole_Documentation_ReadmeAndDocs()
    {
        Assert.Equal("Documentation", FileRoleClassifier.ClassifyRole(MakeFile("README.md")));
        Assert.Equal("Documentation", FileRoleClassifier.ClassifyRole(MakeFile("guide.md", "docs/guide.md")));
        Assert.Equal("Documentation", FileRoleClassifier.ClassifyRole(MakeFile("LICENSE")));
    }

    [Fact]
    public void ClassifyRole_Configuration_ConfigAndSettings()
    {
        Assert.Equal("Configuration", FileRoleClassifier.ClassifyRole(MakeFile("package.json")));
        Assert.Equal("Configuration", FileRoleClassifier.ClassifyRole(MakeFile("appsettings.json")));
        Assert.Equal("Configuration", FileRoleClassifier.ClassifyRole(MakeFile("tsconfig.json")));
        Assert.Equal("Configuration", FileRoleClassifier.ClassifyRole(MakeFile("Dockerfile")));
        Assert.Equal("Configuration", FileRoleClassifier.ClassifyRole(MakeFile(".gitignore")));
    }

    [Fact]
    public void ClassifyRole_EntryPoint_ProgramAndMain()
    {
        Assert.Equal("Entry Point", FileRoleClassifier.ClassifyRole(MakeFile("Program.cs")));
        Assert.Equal("Entry Point", FileRoleClassifier.ClassifyRole(MakeFile("main.go")));
        Assert.Equal("Entry Point", FileRoleClassifier.ClassifyRole(MakeFile("index.js")));
        Assert.Equal("Entry Point", FileRoleClassifier.ClassifyRole(MakeFile("main.rs")));
    }

    [Fact]
    public void ClassifyRole_TestSpec_TestFiles()
    {
        Assert.Equal("Test/Spec", FileRoleClassifier.ClassifyRole(MakeFile("UserServiceTests.cs")));
        Assert.Equal("Test/Spec", FileRoleClassifier.ClassifyRole(MakeFile("app.spec.ts")));
        Assert.Equal("Test/Spec", FileRoleClassifier.ClassifyRole(MakeFile("test_calc.py")));
    }

    [Fact]
    public void ClassifyRole_ControllerHandler_ControllersAndRoutes()
    {
        Assert.Equal("Controller/Handler", FileRoleClassifier.ClassifyRole(MakeFile("UserController.cs", "Controllers/UserController.cs")));
        Assert.Equal("Controller/Handler", FileRoleClassifier.ClassifyRole(MakeFile("auth.route.ts")));
        Assert.Equal("Controller/Handler", FileRoleClassifier.ClassifyRole(MakeFile("api.js", "routes/api.js")));
    }

    [Fact]
    public void ClassifyRole_ModelSchema_ModelsAndEntities()
    {
        Assert.Equal("Model/Schema", FileRoleClassifier.ClassifyRole(MakeFile("UserDto.cs")));
        Assert.Equal("Model/Schema", FileRoleClassifier.ClassifyRole(MakeFile("UserEntity.cs")));
        Assert.Equal("Model/Schema", FileRoleClassifier.ClassifyRole(MakeFile("schema.prisma")));
    }

    [Fact]
    public void ClassifyRole_ServiceLogic_ServicesAndUtils()
    {
        Assert.Equal("Service/Logic", FileRoleClassifier.ClassifyRole(MakeFile("AuthService.cs")));
        Assert.Equal("Service/Logic", FileRoleClassifier.ClassifyRole(MakeFile("StringHelper.cs")));
        Assert.Equal("Service/Logic", FileRoleClassifier.ClassifyRole(MakeFile("ValidationUtils.ts")));
    }

    [Fact]
    public void ClassifyRole_UIComponent_ViewsAndAxaml()
    {
        Assert.Equal("UI/Component", FileRoleClassifier.ClassifyRole(MakeFile("MainWindow.axaml")));
        Assert.Equal("UI/Component", FileRoleClassifier.ClassifyRole(MakeFile("Button.jsx")));
        Assert.Equal("UI/Component", FileRoleClassifier.ClassifyRole(MakeFile("Header.vue")));
    }

    [Fact]
    public void ClassifyRole_SourceCode_Fallback()
    {
        Assert.Equal("Source Code", FileRoleClassifier.ClassifyRole(MakeFile("Worker.cs", "src/Worker.cs")));
    }

    [Fact]
    public void ClassifyRole_ReturnsEntryPointRole_ForProgramCs()
    {
        var f = MakeFile("Program.cs");
        var role = FileRoleClassifier.ClassifyRole(f);
        Assert.Equal("Entry Point", role);
        // IsEntryPoint is now set by RepositoryScanner based on role, not by classifier
        f.IsEntryPoint = role == "Entry Point";
        Assert.True(f.IsEntryPoint);
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_Readme_Gets100()
    {
        var f = MakeFile("README.md");
        f.Role = "Documentation";
        Assert.Equal(100, ImportanceScorer.ScoreFile(f));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_EntryPoint_Gets95()
    {
        var f = MakeFile("Program.cs");
        f.Role = "Entry Point";
        f.IsEntryPoint = true;
        Assert.Equal(95, ImportanceScorer.ScoreFile(f));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_TestFile_HasPenalty()
    {
        var f1 = MakeFile("Worker.cs"); f1.Role = "Service/Logic";
        var f2 = MakeFile("WorkerTests.cs"); f2.Role = "Test/Spec";
        Assert.True(ImportanceScorer.ScoreFile(f1) > ImportanceScorer.ScoreFile(f2));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_LargeFile_HasPenalty()
    {
        var f1 = MakeFile("Service.cs", tokens: 100); f1.Role = "Service/Logic";
        var f2 = MakeFile("HugeService.cs", tokens: 15_000); f2.Role = "Service/Logic";
        Assert.True(ImportanceScorer.ScoreFile(f1) > ImportanceScorer.ScoreFile(f2));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_DeepPath_HasPenalty()
    {
        var f1 = MakeFile("Service.cs", "src/Service.cs"); f1.Role = "Service/Logic";
        var f2 = MakeFile("Service.cs", "src/a/b/c/d/e/Service.cs"); f2.Role = "Service/Logic";
        Assert.True(ImportanceScorer.ScoreFile(f1) >= ImportanceScorer.ScoreFile(f2));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_PopulatesReasons_ForReadme()
    {
        var f = MakeFile("README.md"); f.Role = "Documentation";
        ImportanceScorer.ScoreFile(f);
        Assert.NotEmpty(f.ImportanceReasons);
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_PopulatesReasons_ForEntryPoint()
    {
        var f = MakeFile("Program.cs"); f.Role = "Entry Point"; f.IsEntryPoint = true;
        ImportanceScorer.ScoreFile(f);
        Assert.Contains(f.ImportanceReasons, r => r.Contains("Entry Point", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_PopulatesReasons_ForController()
    {
        var f = MakeFile("API.cs"); f.Role = "Controller/Handler";
        ImportanceScorer.ScoreFile(f);
        Assert.Contains(f.ImportanceReasons, r => r.Contains("Controller", StringComparison.OrdinalIgnoreCase) || r.Contains("Handler", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_PopulatesReasons_ForModel()
    {
        var f = MakeFile("Model.cs"); f.Role = "Model/Schema";
        ImportanceScorer.ScoreFile(f);
        Assert.Contains(f.ImportanceReasons, r => r.Contains("Model", StringComparison.OrdinalIgnoreCase) || r.Contains("Schema", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_PopulatesReasons_ForService()
    {
        var f = MakeFile("Logic.cs"); f.Role = "Service/Logic";
        ImportanceScorer.ScoreFile(f);
        Assert.Contains(f.ImportanceReasons, r => r.Contains("Service", StringComparison.OrdinalIgnoreCase) || r.Contains("Logic", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_PopulatesReasons_ForTest()
    {
        var f = MakeFile("Spec.cs"); f.Role = "Test/Spec";
        ImportanceScorer.ScoreFile(f);
        Assert.Contains(f.ImportanceReasons, r => r.Contains("Test", StringComparison.OrdinalIgnoreCase) || r.Contains("Spec", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_MinScoreClampedTo1()
    {
        var f = MakeFile("test.cs", "a/b/c/d/e/f/g/h/test.cs", tokens: 50_000);
        f.Role = "Test/Spec";
        int score = ImportanceScorer.ScoreFile(f);
        Assert.True(score >= 1);
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_MaxScoreClampedTo100()
    {
        var f = MakeFile("README.md", "README.md");
        f.Role = "Documentation";
        int score = ImportanceScorer.ScoreFile(f);
        Assert.True(score <= 100);
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_DotfileConfig_ScoresCorrectly()
    {
        var f = MakeFile(".gitignore"); f.Role = "Configuration";
        int score = ImportanceScorer.ScoreFile(f);
        Assert.True(score > 30 && score <= 90);
    }

    [Fact]
    public void ImportanceScorer_ScoreFile_PackageJson_ScoresHigh()
    {
        var f = MakeFile("package.json"); f.Role = "Configuration";
        int score = ImportanceScorer.ScoreFile(f);
        Assert.True(score >= 70);
    }
}
