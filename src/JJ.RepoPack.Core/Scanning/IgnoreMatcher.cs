using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JJ.RepoPack.Core.Scanning;

public class IgnoreMatcher
{
    private readonly HashSet<string> _ignorePatterns = new(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> DefaultExcludedDirs = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".svn", ".hg", "node_modules", "vendor", "dist", "build", "out", "target",
        "bin", "obj", "coverage", ".next", ".nuxt", ".cache", ".parcel-cache", ".vite",
        ".idea", ".vscode", ".vs", "__pycache__", ".pytest_cache", ".mypy_cache", ".gradle", ".mvn"
    };

    private static readonly string[] DefaultExcludedSuffixes = new[]
    {
        ".lock", ".min.js", ".min.css", ".map", ".designer.cs", ".g.cs", ".g.i.cs",
        ".dll", ".exe", ".so", ".dylib", ".zip", ".tar", ".gz", ".png", ".jpg", ".jpeg",
        ".gif", ".webp", ".ico", ".pdf", ".docx", ".sqlite", ".db", ".suo", ".user"
    };

    public IgnoreMatcher(string rootPath, bool respectJjignore = true, bool respectGitignore = true)
    {
        if (respectJjignore)
        {
            LoadIgnoreFile(Path.Combine(rootPath, ".jjignore"));
        }
        if (respectGitignore)
        {
            LoadIgnoreFile(Path.Combine(rootPath, ".gitignore"));
        }
    }

    private void LoadIgnoreFile(string filePath)
    {
        if (!File.Exists(filePath)) return;
        try
        {
            foreach (var line in File.ReadAllLines(filePath))
            {
                var trimmed = line.Trim();
                if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("#"))
                {
                    _ignorePatterns.Add(trimmed.Replace('\\', '/').TrimEnd('/'));
                }
            }
        }
        catch { /* ignore unreadable ignore files */ }
    }

    public void AddPattern(string pattern)
    {
        if (string.IsNullOrWhiteSpace(pattern)) return;
        var trimmed = pattern.Trim();
        if (!trimmed.StartsWith("#"))
            _ignorePatterns.Add(trimmed.Replace('\\', '/').TrimEnd('/'));
    }

    public bool IsExcludedDirectory(string dirName, string relativePath)
    {
        if (DefaultExcludedDirs.Contains(dirName)) return true;
        var normalizedRel = relativePath.Replace('\\', '/').Trim('/');
        foreach (var pat in _ignorePatterns)
        {
            if (pat.Equals(dirName, StringComparison.OrdinalIgnoreCase) ||
                normalizedRel.Equals(pat, StringComparison.OrdinalIgnoreCase) ||
                normalizedRel.StartsWith(pat + "/", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsExcludedFile(string fileName, string relativePath)
    {
        if (fileName.Contains(".generated.", StringComparison.OrdinalIgnoreCase)) return true;
        foreach (var suffix in DefaultExcludedSuffixes)
        {
            if (fileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) return true;
        }

        var normalizedRel = relativePath.Replace('\\', '/').Trim('/');
        foreach (var pat in _ignorePatterns)
        {
            if (pat.StartsWith("*."))
            {
                var ext = pat.Substring(1);
                if (fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) return true;
            }
            else if (pat.Equals(fileName, StringComparison.OrdinalIgnoreCase) ||
                     normalizedRel.Equals(pat, StringComparison.OrdinalIgnoreCase) ||
                     normalizedRel.EndsWith("/" + pat, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}
