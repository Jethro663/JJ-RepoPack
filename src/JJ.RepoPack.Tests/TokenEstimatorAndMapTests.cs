using System;
using System.Collections.Generic;
using System.Linq;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Tokenization;
using Xunit;

namespace JJ.RepoPack.Tests;

public class TokenEstimatorAndMapTests
{
    [Fact]
    public void TokenEstimator_EstimateTokens_EmptyString_ReturnsZero()
    {
        Assert.Equal(0, TokenEstimator.EstimateTokens(""));
    }

    [Fact]
    public void TokenEstimator_EstimateTokens_NullString_ReturnsZero()
    {
        Assert.Equal(0, TokenEstimator.EstimateTokens(null!));
    }

    [Fact]
    public void TokenEstimator_EstimateTokens_Text_ApproximatesLengthDividedByFour()
    {
        var text = new string('a', 400);
        Assert.Equal(100, TokenEstimator.EstimateTokens(text));
    }

    [Fact]
    public void TokenEstimator_GetBudgetLimit_NamedBudgets()
    {
        Assert.Equal(8_000, TokenEstimator.GetBudgetLimit("tiny"));
        Assert.Equal(32_000, TokenEstimator.GetBudgetLimit("small"));
        Assert.Equal(64_000, TokenEstimator.GetBudgetLimit("medium"));
        Assert.Equal(128_000, TokenEstimator.GetBudgetLimit("large"));
        Assert.Equal(300_000, TokenEstimator.GetBudgetLimit("huge"));
        Assert.Equal(int.MaxValue, TokenEstimator.GetBudgetLimit("unlimited"));
    }

    [Fact]
    public void TokenEstimator_GetBudgetLimit_NumericWithK()
    {
        Assert.Equal(10_000, TokenEstimator.GetBudgetLimit("10k"));
        Assert.Equal(50_000, TokenEstimator.GetBudgetLimit("50K"));
    }

    [Fact]
    public void TokenEstimator_GetBudgetLimit_NumericWithM()
    {
        Assert.Equal(1_000_000, TokenEstimator.GetBudgetLimit("1m"));
        Assert.Equal(2_000_000, TokenEstimator.GetBudgetLimit("2M"));
    }

    [Fact]
    public void TokenEstimator_GetBudgetLimit_RawNumbers()
    {
        Assert.Equal(15_000, TokenEstimator.GetBudgetLimit("15000"));
        Assert.Equal(500, TokenEstimator.GetBudgetLimit("500"));
    }

    [Fact]
    public void TokenEstimator_GetBudgetLimit_InvalidString_ReturnsMaxValue()
    {
        Assert.Equal(int.MaxValue, TokenEstimator.GetBudgetLimit("unknown_model"));
        Assert.Equal(int.MaxValue, TokenEstimator.GetBudgetLimit("   "));
    }

    [Fact]
    public void TokenEstimator_FilterByBudget_Unlimited_IncludesAll()
    {
        var files = new List<ScannedFile>
        {
            new() { FileName = "a.cs", EstimatedTokens = 50_000, ImportanceScore = 80 },
            new() { FileName = "b.cs", EstimatedTokens = 60_000, ImportanceScore = 70 }
        };

        var (included, skipped, total) = TokenEstimator.FilterByBudget(files, "unlimited");

        Assert.Equal(2, included.Count);
        Assert.Empty(skipped);
        Assert.Equal(110_000, total);
        Assert.All(included, f => Assert.True(f.ShouldInclude));
    }

    [Fact]
    public void TokenEstimator_FilterByBudget_StrictBudget_SkipsLowImportanceFiles()
    {
        var files = new List<ScannedFile>
        {
            new() { FileName = "readme.md", RelativePath = "readme.md", EstimatedTokens = 5_000, ImportanceScore = 100 },
            new() { FileName = "main.cs", RelativePath = "main.cs", EstimatedTokens = 10_000, ImportanceScore = 95 },
            new() { FileName = "test.cs", RelativePath = "test.cs", EstimatedTokens = 20_000, ImportanceScore = 30 }
        };

        var (included, skipped, total) = TokenEstimator.FilterByBudget(files, "16k");

        Assert.Equal(2, included.Count);
        Assert.Single(skipped);
        Assert.Contains(included, f => f.FileName == "readme.md");
        Assert.Contains(included, f => f.FileName == "main.cs");
        Assert.Contains(skipped, f => f.FileName == "test.cs");
        Assert.Equal(15_000, total);
    }

    [Fact]
    public void TokenEstimator_FilterByBudget_SetsSkipReasonAndHowToInclude()
    {
        var files = new List<ScannedFile>
        {
            new() { FileName = "huge.cs", RelativePath = "src/huge.cs", EstimatedTokens = 50_000, ImportanceScore = 50 }
        };

        var (_, skipped, _) = TokenEstimator.FilterByBudget(files, "10k");

        var skippedFile = skipped.Single();
        Assert.False(skippedFile.ShouldInclude);
        Assert.Equal("budget_limit", skippedFile.SkipReason);
        Assert.Contains("src/huge.cs", skippedFile.HowToInclude);
    }

    [Fact]
    public void RepoMapGenerator_GenerateAsciiTree_IncludesProjectName()
    {
        var info = new ProjectInfo { ProjectName = "MyCoolRepo", Files = new List<ScannedFile>() };
        var tree = RepoMapGenerator.GenerateAsciiTree(info);
        Assert.StartsWith("MyCoolRepo/", tree.TrimStart());
    }

    [Fact]
    public void RepoMapGenerator_GenerateAsciiTree_IncludesFilesWithRoleAndTokens()
    {
        var info = new ProjectInfo
        {
            ProjectName = "TestRepo",
            Files = new List<ScannedFile>
            {
                new() { FileName = "Program.cs", DirectoryPath = "", Role = "Entry Point", EstimatedTokens = 150 },
                new() { FileName = "Service.cs", DirectoryPath = "src", Role = "Service/Logic", EstimatedTokens = 300 }
            }
        };

        var tree = RepoMapGenerator.GenerateAsciiTree(info);

        Assert.Contains("Program.cs (Entry Point, ~150 tokens)", tree);
        Assert.Contains("── src/", tree);
        Assert.Contains("Service.cs (Service/Logic, ~300 tokens)", tree);
    }

    [Fact]
    public void RepoMapGenerator_GenerateJsonMap_ReturnsValidStructuredJson()
    {
        var info = new ProjectInfo
        {
            ProjectName = "JsonRepo",
            TotalFiles = 1,
            EstimatedTokens = 500,
            Files = new List<ScannedFile>
            {
                new() { RelativePath = "src/app.cs", Role = "Source Code", EstimatedTokens = 500, ImportanceScore = 85 }
            }
        };

        var json = RepoMapGenerator.GenerateJsonMap(info);

        Assert.StartsWith("{", json.TrimStart());
        Assert.EndsWith("}", json.TrimEnd());
        Assert.Contains("\"projectName\": \"JsonRepo\"", json);
        Assert.Contains("\"totalFiles\": 1", json);
        Assert.Contains("\"totalTokens\": 500", json);
    }

    [Fact]
    public void RepoMapGenerator_GenerateJsonMap_IncludesAllFileProperties()
    {
        var info = new ProjectInfo
        {
            ProjectName = "Test",
            Files = new List<ScannedFile>
            {
                new() { RelativePath = "lib/utils.js", Role = "Service/Logic", EstimatedTokens = 120, ImportanceScore = 75 }
            }
        };

        var json = RepoMapGenerator.GenerateJsonMap(info);

        Assert.Contains("\"path\": \"lib/utils.js\"", json);
        Assert.Contains("\"role\": \"Service/Logic\"", json);
        Assert.Contains("\"tokens\": 120", json);
        Assert.Contains("\"importance\": 75", json);
    }
}
