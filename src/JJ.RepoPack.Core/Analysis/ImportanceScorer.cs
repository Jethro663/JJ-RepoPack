using System;
using System.Collections.Generic;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Analysis;

public static class ImportanceScorer
{
    public static int ScoreFile(ScannedFile file)
    {
        var name = file.FileName;
        var role = file.Role;
        var reasons = new List<string>();
        int score = 50;

        // Top priority documentation
        if (name.Equals("README.md", StringComparison.OrdinalIgnoreCase))
        {
            reasons.Add("Primary project documentation (README): 100");
            file.ImportanceReasons = reasons;
            file.ImportanceScore = 100;
            return 100;
        }
        if (name.Equals("ARCHITECTURE.md", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("CURRENT_REPO_STATE.md", StringComparison.OrdinalIgnoreCase))
        {
            reasons.Add("Core architecture / state documentation: 95");
            file.ImportanceReasons = reasons;
            file.ImportanceScore = 95;
            return 95;
        }

        if (file.IsEntryPoint || role == "Entry Point")
        {
            score = 95;
            reasons.Add("Application entry point: 95");
        }
        else if (name.Equals("package.json", StringComparison.OrdinalIgnoreCase) ||
                 name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) ||
                 name.EndsWith(".sln", StringComparison.OrdinalIgnoreCase) ||
                 name.Equals("Cargo.toml", StringComparison.OrdinalIgnoreCase) ||
                 name.Equals("go.mod", StringComparison.OrdinalIgnoreCase) ||
                 name.Equals("requirements.txt", StringComparison.OrdinalIgnoreCase))
        {
            score = 90;
            reasons.Add("Primary dependency / build manifest: 90");
        }
        else
        {
            switch (role)
            {
                case "Controller/Handler":
                    score = 85;
                    reasons.Add("Controller / API Route handler: 85");
                    break;
                case "Service/Logic":
                    score = 80;
                    reasons.Add("Core service / business logic: 80");
                    break;
                case "Model/Schema":
                    score = 75;
                    reasons.Add("Data model / schema definition: 75");
                    break;
                case "UI/Component":
                    score = 70;
                    reasons.Add("UI component / view: 70");
                    break;
                case "Configuration":
                    score = 60;
                    reasons.Add("Configuration / settings file: 60");
                    break;
                case "Documentation":
                    score = 45;
                    reasons.Add("Supporting documentation: 45");
                    break;
                case "Test/Spec":
                    score = 40;
                    reasons.Add("Test / specification file: 40");
                    break;
                default:
                    reasons.Add("Base source code score: 50");
                    break;
            }
        }

        if (file.Endpoints.Count > 0)
        {
            int boost = Math.Min(file.Endpoints.Count * 5, 15);
            score += boost;
            reasons.Add($"Defines {file.Endpoints.Count} API endpoint(s): +{boost}");
        }

        if (file.Symbols.Count > 10)
        {
            score += 5;
            reasons.Add("High symbol density (>10 symbols): +5");
        }

        // Penalties for large files or generated files
        if (name.EndsWith(".min.js", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".map", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".designer.cs", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith("package-lock.json", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith("yarn.lock", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith("pnpm-lock.yaml", StringComparison.OrdinalIgnoreCase))
        {
            score -= 50;
            reasons.Add("Generated / lock file penalty: -50");
        }
        else if (file.EstimatedTokens > 30_000)
        {
            score -= 20;
            reasons.Add("Huge file penalty (>30k tokens): -20");
        }
        else if (file.EstimatedTokens > 10_000)
        {
            score -= 10;
            reasons.Add("Large file penalty (>10k tokens): -10");
        }

        score = Math.Clamp(score, 0, 100);
        file.ImportanceReasons = reasons;
        file.ImportanceScore = score;
        return score;
    }
}
