using System.Collections.Generic;
using JJ.RepoPack.Core.Exporting;
using JJ.RepoPack.Core.Models;
using Xunit;

namespace JJ.RepoPack.Tests;

public class AiPromptRegistryTests
{
    private static readonly string[] KebabModes =
    {
        "current-state", "ai-context", "bug-report", "architecture-review",
        "api-documentation", "onboarding-guide", "security-audit", "refactor-planning",
        "test-generation", "migration-plan", "performance-optimization"
    };

    [Fact]
    public void GetSuperPrompt_All11KebabModes_ReturnValidDistinctPrompts()
    {
        var info = new ProjectInfo { ProjectName = "TestProject_v1" };
        var prompts = new HashSet<string>();

        foreach (var mode in KebabModes)
        {
            var prompt = AiPromptRegistry.GetSuperPrompt(mode, info);

            Assert.NotNull(prompt);
            Assert.NotEmpty(prompt);
            Assert.Contains("> **Assigned Persona:**", prompt);
            Assert.Contains("> **Core Operational Safety Rules:**", prompt);
            Assert.Contains("TestProject_v1", prompt);

            prompts.Add(prompt);
        }

        // Ensure all 11 modes produce unique super prompts
        Assert.Equal(11, prompts.Count);
    }

    [Fact]
    public void GetSuperPrompt_SnakeCaseModes_MatchKebabCaseModes()
    {
        var info = new ProjectInfo { ProjectName = "TestProject_v1" };

        var pairs = new Dictionary<string, string>
        {
            { "current-state", "current_repo_state" },
            { "ai-context", "ai_context" },
            { "bug-report", "bug_report" },
            { "architecture-review", "architecture_review" },
            { "api-documentation", "api_documentation" },
            { "onboarding-guide", "onboarding_guide" },
            { "security-audit", "security_audit" },
            { "refactor-planning", "refactor_planning" },
            { "test-generation", "test_generation" },
            { "migration-plan", "migration_plan" },
            { "performance-optimization", "performance_optimization" }
        };

        foreach (var (kebab, snake) in pairs)
        {
            var kebabPrompt = AiPromptRegistry.GetSuperPrompt(kebab, info);
            var snakePrompt = AiPromptRegistry.GetSuperPrompt(snake, info);

            Assert.Equal(kebabPrompt, snakePrompt);
        }
    }

    [Fact]
    public void GetSuperPrompt_NullOrUnknownMode_ReturnsDefaultCurrentStatePrompt()
    {
        var info = new ProjectInfo { ProjectName = "FallbackProject" };

        var defaultPrompt = AiPromptRegistry.GetSuperPrompt("current-state", info);
        var nullPrompt = AiPromptRegistry.GetSuperPrompt(null, info);
        var unknownPrompt = AiPromptRegistry.GetSuperPrompt("unknown-custom-mode", info);

        Assert.Equal(defaultPrompt, nullPrompt);
        Assert.Equal(defaultPrompt, unknownPrompt);
        Assert.Contains("Senior Codebase Analyst & Technical Assistant", nullPrompt);
    }
}
