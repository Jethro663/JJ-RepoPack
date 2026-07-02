using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Security;
using JJ.RepoPack.Core.Tokenization;
using JJ.RepoPack.Core.Analysis;

namespace JJ.RepoPack.Core.Scanning;

public class RepositoryScanner
{
    private readonly ScanOptions _options;

    public RepositoryScanner(ScanOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task<ProjectInfo> ScanAsync()
    {
        var root = Path.GetFullPath(_options.RootPath);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException($"Directory not found: {root}");

        var info = new ProjectInfo
        {
            RootPath = root,
            ProjectName = new DirectoryInfo(root).Name
        };

        var ignoreMatcher = new IgnoreMatcher(root, _options.RespectJjignore, _options.RespectGitignore);
        foreach (var pat in _options.ExcludePatterns)
        {
            ignoreMatcher.AddPattern(pat);
        }

        var candidateFiles = new List<string>();
        var sensitiveExcluded = new List<string>();

        void WalkDirectory(string currentDir)
        {
            try
            {
                var dirInfo = new DirectoryInfo(currentDir);
                if ((dirInfo.Attributes & FileAttributes.ReparsePoint) != 0) return; // ignore symlink loops

                foreach (var file in dirInfo.GetFiles())
                {
                    if ((file.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    if (file.Length > _options.MaxFileSize) continue;

                    var relPath = Path.GetRelativePath(root, file.FullName).Replace('\\', '/');
                    if (ignoreMatcher.IsExcludedFile(file.Name, relPath)) continue;

                    if (_options.ExcludeSensitiveFiles && SecretDetector.IsSensitiveFile(file.Name))
                    {
                        sensitiveExcluded.Add(relPath);
                        continue;
                    }

                    if (!FileTypeRegistry.IsKnownTextFile(file.Name)) continue;

                    if (_options.IncludeExtensions.Count > 0)
                    {
                        var ext = file.Extension;
                        if (!string.IsNullOrEmpty(ext) && !_options.IncludeExtensions.Contains(ext) &&
                            !_options.IncludeExtensions.Contains("." + ext.TrimStart('.')))
                        {
                            continue;
                        }
                    }

                    candidateFiles.Add(file.FullName);
                }

                foreach (var sub in dirInfo.GetDirectories())
                {
                    if ((sub.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    var relDir = Path.GetRelativePath(root, sub.FullName).Replace('\\', '/');
                    if (ignoreMatcher.IsExcludedDirectory(sub.Name, relDir)) continue;

                    WalkDirectory(sub.FullName);
                }
            }
            catch { /* ignore unreadable directories */ }
        }

        WalkDirectory(root);

        var scannedFiles = new List<ScannedFile>();
        var filesByType = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        var tasks = candidateFiles.Select(async fullPath =>
        {
            try
            {
                var content = await File.ReadAllTextAsync(fullPath);
                if (_options.ExcludeSensitiveFiles && SecretDetector.ContainsSensitiveContent(content))
                {
                    lock (sensitiveExcluded)
                    {
                        sensitiveExcluded.Add(Path.GetRelativePath(root, fullPath).Replace('\\', '/'));
                    }
                    return null;
                }

                var relPath = Path.GetRelativePath(root, fullPath).Replace('\\', '/');
                var fileName = Path.GetFileName(fullPath);
                var ext = Path.GetExtension(fullPath);
                var group = FileTypeRegistry.GetGroupForExtension(ext);

                var fileObj = new ScannedFile
                {
                    FullPath = fullPath,
                    RelativePath = relPath,
                    Extension = ext,
                    FileName = fileName,
                    DirectoryPath = Path.GetDirectoryName(relPath)?.Replace('\\', '/') ?? "",
                    Content = content,
                    LineCount = GetLineCount(content),
                    CharacterCount = content.Length,
                    EstimatedTokens = TokenEstimator.EstimateTokens(content)
                };

                fileObj.Role = FileRoleClassifier.ClassifyRole(fileObj);
                fileObj.ImportanceScore = ImportanceScorer.ScoreFile(fileObj);
                fileObj.Endpoints = ApiRouteExtractor.ExtractEndpoints(fileObj);
                fileObj.Symbols = SymbolExtractor.ExtractSymbols(fileObj);

                return fileObj;
            }
            catch
            {
                return null;
            }
        });

        var results = await Task.WhenAll(tasks);
        foreach (var res in results)
        {
            if (res == null) continue;
            scannedFiles.Add(res);
            var group = FileTypeRegistry.GetGroupForExtension(res.Extension);
            if (!filesByType.ContainsKey(group)) filesByType[group] = 0;
            filesByType[group]++;
        }

        info.Files = scannedFiles.OrderBy(f => f.RelativePath).ToList();
        info.TotalFiles = info.Files.Count;
        info.TotalLines = info.Files.Sum(f => f.LineCount);
        info.TotalCharacters = info.Files.Sum(f => f.CharacterCount);
        info.EstimatedTokens = info.Files.Sum(f => f.EstimatedTokens);
        info.FilesByType = filesByType;
        info.ExcludedSensitiveFiles = sensitiveExcluded.OrderBy(p => p).ToList();

        info.DetectedTechnologies = FrameworkDetector.DetectTechnologies(root, info.Files);
        info.ApiEndpoints = info.Files.SelectMany(f => f.Endpoints).ToList();
        info.EntryPoints = info.Files.Where(f => f.IsEntryPoint).Select(f => f.RelativePath).ToList();

        return info;
    }

    private static int GetLineCount(string content)
    {
        if (string.IsNullOrEmpty(content)) return 0;
        int count = 1;
        foreach (char c in content)
        {
            if (c == '\n') count++;
        }
        return count;
    }
}
