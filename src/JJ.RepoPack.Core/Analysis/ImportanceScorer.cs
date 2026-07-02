using System;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Analysis;

public static class ImportanceScorer
{
    public static int ScoreFile(ScannedFile file)
    {
        var name = file.FileName;
        var role = file.Role;

        // Top priority documentation
        if (name.Equals("README.md", StringComparison.OrdinalIgnoreCase)) return 100;
        if (name.Equals("ARCHITECTURE.md", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("CURRENT_REPO_STATE.md", StringComparison.OrdinalIgnoreCase)) return 95;

        if (file.IsEntryPoint || role == "Entry Point") return 95;

        // Configuration manifests
        if (name.Equals("package.json", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".sln", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("Cargo.toml", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("go.mod", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("requirements.txt", StringComparison.OrdinalIgnoreCase))
        {
            return 90;
        }

        return role switch
        {
            "Controller/Handler" => 85,
            "Service/Logic" => 80,
            "Model/Schema" => 75,
            "UI/Component" => 70,
            "Configuration" => 60,
            "Source Code" => 50,
            "Documentation" => 45,
            "Test/Spec" => 40,
            _ => 50
        };
    }
}
