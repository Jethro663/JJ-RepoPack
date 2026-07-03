using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace JJ.RepoPack.Core.Models;

public static class ConfigLoader
{
    public static async Task<RepoPackConfig> LoadFromDirectoryAsync(string rootPath)
    {
        if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
        {
            return new RepoPackConfig();
        }

        var candidates = new[] { ".jjpack.json", "jjx.json", ".repopack.json" };
        foreach (var name in candidates)
        {
            var fullPath = Path.Combine(rootPath, name);
            if (File.Exists(fullPath))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(fullPath);
                    var opts = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        ReadCommentHandling = JsonCommentHandling.Skip,
                        AllowTrailingCommas = true
                    };
                    var config = JsonSerializer.Deserialize<RepoPackConfig>(json, opts);
                    if (config != null)
                    {
                        return config;
                    }
                }
                catch
                {
                    // If config parsing fails, fallback to default config
                }
            }
        }

        return new RepoPackConfig();
    }

    /// <summary>
    /// Synchronous convenience method. Prefer LoadFromDirectoryAsync when possible.
    /// </summary>
    public static RepoPackConfig LoadFromDirectory(string rootPath)
    {
        // Use Task.Run to avoid deadlocks in UI synchronization contexts
        return Task.Run(() => LoadFromDirectoryAsync(rootPath)).GetAwaiter().GetResult();
    }

    public static ScanOptions CreateScanOptions(RepoPackConfig config, string targetDir)
    {
        var scanOptions = new ScanOptions
        {
            RootPath = targetDir,
            ExcludeSensitiveFiles = config.ExcludeSensitiveFiles && !config.AllowSecrets,
            AllowSecrets = config.AllowSecrets,
            LargeFileThreshold = config.LargeFileThreshold,
            SummarizeLargeFiles = config.SummarizeLargeFiles,
            IncludeLargeFiles = config.IncludeLargeFiles,
            OnlyChangedFiles = config.OnlyChangedFiles,
            ChangedSinceRef = config.ChangedSinceRef ?? "HEAD~1"
        };

        if (config.IncludeExtensions != null)
        {
            foreach (var ext in config.IncludeExtensions)
                if (!string.IsNullOrWhiteSpace(ext)) scanOptions.IncludeExtensions.Add(ext);
        }
        if (config.ExcludePatterns != null)
        {
            foreach (var pat in config.ExcludePatterns)
                if (!string.IsNullOrWhiteSpace(pat)) scanOptions.ExcludePatterns.Add(pat);
        }
        if (config.IncludeFiles != null)
        {
            foreach (var f in config.IncludeFiles)
                if (!string.IsNullOrWhiteSpace(f)) scanOptions.IncludeFiles.Add(f.Replace('\\', '/'));
        }
        if (config.ExcludeFiles != null)
        {
            foreach (var f in config.ExcludeFiles)
                if (!string.IsNullOrWhiteSpace(f)) scanOptions.ExcludeFiles.Add(f.Replace('\\', '/'));
        }
        if (config.FullFiles != null)
        {
            foreach (var f in config.FullFiles)
                if (!string.IsNullOrWhiteSpace(f)) scanOptions.FullFilePaths.Add(f.Replace('\\', '/'));
        }

        return scanOptions;
    }

    public static ExportOptions CreateExportOptions(RepoPackConfig config)
    {
        return new ExportOptions
        {
            ExportMode = config.DefaultMode ?? "current-state",
            TokenBudget = config.DefaultBudget ?? "128k",
            AllowSecrets = config.AllowSecrets,
            OnlyChangedFiles = config.OnlyChangedFiles,
            ChangedSinceRef = config.ChangedSinceRef ?? "HEAD~1"
        };
    }
}
