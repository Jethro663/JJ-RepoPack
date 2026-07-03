using System;
using System.Collections.Generic;
using System.Linq;

namespace JJ.RepoPack.Core.Scanning;

public static class FileTypeRegistry
{
    private static readonly Dictionary<string, string[]> Groups = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Source Code", new[] { ".c", ".h", ".cpp", ".hpp", ".cc", ".cxx", ".cs", ".java", ".kt", ".kts", ".go", ".rs", ".py", ".rb", ".php", ".swift", ".scala" } },
        { "Web Frontend", new[] { ".js", ".jsx", ".ts", ".tsx", ".html", ".css", ".scss", ".sass", ".vue", ".svelte", ".astro" } },
        { "Config", new[] { ".json", ".yaml", ".yml", ".toml", ".ini", ".editorconfig", ".env", ".env.example", ".env.local", ".xml", ".gitignore", ".jjignore", ".dockerignore", ".npmignore", ".gitattributes" } },
        { "Docs", new[] { ".md", ".txt", ".rst", ".adoc" } },
        { "Build & Package", new[] { "Dockerfile", "docker-compose.yml", "Makefile", "CMakeLists.txt", "package.json", "tsconfig.json", "requirements.txt", "pyproject.toml", "Cargo.toml", "go.mod", "go.sum", "pom.xml", "build.gradle", "settings.gradle" } }
    };

    public static Dictionary<string, string[]> GetDefaultGroups() => Groups;

    public static HashSet<string> GetAllSupportedExtensions()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var exts in Groups.Values)
        {
            foreach (var ext in exts)
            {
                if (ext.StartsWith("."))
                    set.Add(ext);
                else
                    set.Add("." + ext.Split('.').Last());
            }
        }
        return set;
    }

    public static string GetGroupForExtension(string ext)
    {
        if (!ext.StartsWith(".")) ext = "." + ext;
        foreach (var kvp in Groups)
        {
            if (kvp.Value.Contains(ext, StringComparer.OrdinalIgnoreCase))
                return kvp.Key;
        }
        return "Other";
    }

    public static bool IsKnownTextFile(string fileName)
    {
        var ext = System.IO.Path.GetExtension(fileName);
        if (string.IsNullOrEmpty(ext))
        {
            var name = System.IO.Path.GetFileName(fileName);
            return name.StartsWith("README", StringComparison.OrdinalIgnoreCase) ||
                   name.StartsWith("LICENSE", StringComparison.OrdinalIgnoreCase) ||
                   name.StartsWith("CONTRIBUTING", StringComparison.OrdinalIgnoreCase) ||
                   Groups["Build & Package"].Contains(name, StringComparer.OrdinalIgnoreCase);
        }
        return GetAllSupportedExtensions().Contains(ext);
    }
}
