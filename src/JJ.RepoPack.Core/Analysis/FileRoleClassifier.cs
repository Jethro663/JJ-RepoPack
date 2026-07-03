using System;
using System.IO;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Analysis;

public static class FileRoleClassifier
{
    public static string ClassifyRole(ScannedFile file)
    {
        var name = file.FileName ?? "";
        var ext = (file.Extension ?? "").ToLowerInvariant();
        var path = "/" + (file.RelativePath ?? name).Replace('\\', '/').TrimStart('/').ToLowerInvariant();

        // 1. Documentation
        if (ext == ".md" || ext == ".txt" || ext == ".rst" || ext == ".adoc" ||
            name.StartsWith("README", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("LICENSE", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("CONTRIBUTING", StringComparison.OrdinalIgnoreCase))
            return "Documentation";

        // 2. Configuration & Build
        if (ext == ".json" || ext == ".toml" || ext == ".yaml" || ext == ".yml" || ext == ".ini" || ext == ".env" ||
            name.StartsWith("appsettings", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith(".git", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith(".jj", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("package.json", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("tsconfig.json", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("Dockerfile", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("Makefile", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) ||
            name.EndsWith(".sln", StringComparison.OrdinalIgnoreCase))
        {
            return "Configuration";
        }

        // 3. Tests
        if (name.Contains("test", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("spec", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/tests/") || path.Contains("/test/") || path.Contains("/specs/"))
        {
            return "Test/Spec";
        }

        // 4. Entry Point
        if (name.Equals("Program.cs", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("Startup.cs", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("index.js", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("index.ts", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("main.py", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("app.py", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("main.go", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("main.rs", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("App.tsx", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("App.vue", StringComparison.OrdinalIgnoreCase))
        {
            return "Entry Point";
        }

        // 5. Controller / API Handler
        if (name.Contains("Controller", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Handler", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Route", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Endpoint", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/controllers/") || path.Contains("/api/") || path.Contains("/routes/"))
        {
            return "Controller/Handler";
        }

        // 6. Model / Schema / DTO
        if (name.Contains("Model", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Dto", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Schema", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Entity", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/models/") || path.Contains("/dtos/") || path.Contains("/entities/"))
        {
            return "Model/Schema";
        }

        // 7. UI Component
        if (ext == ".jsx" || ext == ".tsx" || ext == ".vue" || ext == ".svelte" || ext == ".html" || ext == ".css" || ext == ".scss" || ext == ".axaml" || ext == ".xaml" ||
            name.Contains("Component", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("View", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Form", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/components/") || path.Contains("/views/") || path.Contains("/ui/"))
        {
            return "UI/Component";
        }

        // 8. Service / Core Logic
        if (name.Contains("Service", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Manager", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Provider", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Scanner", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Engine", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Helper", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Util", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/services/") || path.Contains("/core/") || path.Contains("/utils/"))
        {
            return "Service/Logic";
        }

        return "Source Code";
    }
}
