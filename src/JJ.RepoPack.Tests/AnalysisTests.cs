using System.Collections.Generic;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Exporting;
using JJ.RepoPack.Core.Models;
using Xunit;

namespace JJ.RepoPack.Tests;

public class AnalysisTests
{
    [Fact]
    public void FileRoleClassifier_ClassifiesCorrectly()
    {
        var f1 = new ScannedFile { FileName = "README.md", Extension = ".md", RelativePath = "README.md" };
        var f2 = new ScannedFile { FileName = "Program.cs", Extension = ".cs", RelativePath = "src/Program.cs" };
        var f3 = new ScannedFile { FileName = "UserController.cs", Extension = ".cs", RelativePath = "src/Controllers/UserController.cs" };
        var f4 = new ScannedFile { FileName = "UserDto.cs", Extension = ".cs", RelativePath = "src/Models/UserDto.cs" };

        Assert.Equal("Documentation", FileRoleClassifier.ClassifyRole(f1));
        Assert.Equal("Entry Point", FileRoleClassifier.ClassifyRole(f2));
        // IsEntryPoint is now set by RepositoryScanner based on role, not as a classifier side effect
        Assert.Equal("Controller/Handler", FileRoleClassifier.ClassifyRole(f3));
        Assert.Equal("Model/Schema", FileRoleClassifier.ClassifyRole(f4));
    }

    [Fact]
    public void ImportanceScorer_PrioritizesReadmeAndEntryPoint()
    {
        var f1 = new ScannedFile { FileName = "README.md", Role = "Documentation" };
        var f2 = new ScannedFile { FileName = "Program.cs", Role = "Entry Point", IsEntryPoint = true };
        var f3 = new ScannedFile { FileName = "Utils.cs", Role = "Service/Logic" };

        Assert.Equal(100, ImportanceScorer.ScoreFile(f1));
        Assert.Equal(95, ImportanceScorer.ScoreFile(f2));
        Assert.Equal(80, ImportanceScorer.ScoreFile(f3));
    }

    [Fact]
    public void ApiRouteExtractor_ExtractsAspNetCoreRoutes()
    {
        var code = @"
        [HttpGet(""/api/users"")]
        public IActionResult GetUsers() {}
        app.MapPost(""/api/login"", Handler);
        ";
        var file = new ScannedFile { FileName = "UserController.cs", Extension = ".cs", RelativePath = "UserController.cs", Content = code };
        var routes = ApiRouteExtractor.ExtractEndpoints(file);

        Assert.Equal(2, routes.Count);
        Assert.Contains(routes, r => r.Method == "GET" && r.Path == "/api/users");
        Assert.Contains(routes, r => r.Method == "POST" && r.Path == "/api/login");
    }

    [Fact]
    public void SymbolExtractor_ExtractsSymbols()
    {
        var code = @"
        public class UserService {
            public void CreateUser() {}
        }
        public interface IUserRepository {}
        ";
        var file = new ScannedFile { FileName = "UserService.cs", Extension = ".cs", RelativePath = "UserService.cs", Content = code };
        var symbols = SymbolExtractor.ExtractSymbols(file);

        Assert.Contains("UserService", symbols);
        Assert.Contains("CreateUser", symbols);
        Assert.Contains("IUserRepository", symbols);
    }

    [Fact]
    public void TemplateEngine_RendersSpecializedTemplates()
    {
        var info = new ProjectInfo
        {
            ProjectName = "TestApp",
            TotalFiles = 1,
            EstimatedTokens = 100,
            Files = new List<ScannedFile>
            {
                new ScannedFile { FileName = "Program.cs", RelativePath = "Program.cs", Extension = ".cs", Role = "Entry Point", IsEntryPoint = true, Content = "class Program {}" }
            },
            EntryPoints = new List<string> { "Program.cs" }
        };

        var opts = new ExportOptions { ExportMode = "bug-report", TokenBudget = "unlimited" };
        var rendered = TemplateEngine.RenderTemplate(info, opts);

        Assert.Contains("# TestApp — Bug Report", rendered);
        Assert.Contains("🚀 **Entry Point:** `Program.cs`", rendered);
    }
}
