using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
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

        HashSet<string>? gitChangedFiles = null;
        if (_options.OnlyChangedFiles)
        {
            gitChangedFiles = GetGitChangedFiles(root, _options.ChangedSinceRef);
        }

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
                    if (_options.ExcludeFiles.Contains(relPath) || _options.ExcludeFiles.Contains(file.Name)) continue;

                    bool isManuallyIncluded = _options.IncludeFiles.Contains(relPath) || _options.IncludeFiles.Contains(file.Name);

                    if (!isManuallyIncluded)
                    {
                        if (gitChangedFiles != null &&
                            !gitChangedFiles.Contains(relPath) &&
                            !gitChangedFiles.Contains(relPath.Replace('/', '\\')))
                        {
                            continue;
                        }

                        if (ignoreMatcher.IsExcludedFile(file.Name, relPath)) continue;
                    }

                    bool isSensitiveName = SecretDetector.IsSensitiveFile(file.Name);
                    if (isSensitiveName && _options.ExcludeSensitiveFiles && !_options.AllowSecrets)
                    {
                        sensitiveExcluded.Add(relPath);
                        continue;
                    }

                    if (!isManuallyIncluded && !(isSensitiveName && _options.AllowSecrets))
                    {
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
                    }

                    candidateFiles.Add(file.FullName);
                }

                foreach (var sub in dirInfo.GetDirectories())
                {
                    if ((sub.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    var relDir = Path.GetRelativePath(root, sub.FullName).Replace('\\', '/');
                    bool hasIncludedChild = _options.IncludeFiles.Any(f => f.StartsWith(relDir + "/", StringComparison.OrdinalIgnoreCase) || f.StartsWith(relDir + "\\", StringComparison.OrdinalIgnoreCase));
                    if (!hasIncludedChild && ignoreMatcher.IsExcludedDirectory(sub.Name, relDir)) continue;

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
                var relPath = Path.GetRelativePath(root, fullPath).Replace('\\', '/');
                var fileName = Path.GetFileName(fullPath);

                bool isSensitive = SecretDetector.IsSensitiveFile(fileName) || SecretDetector.ContainsSensitiveContent(content);
                if (isSensitive && _options.ExcludeSensitiveFiles && !_options.AllowSecrets)
                {
                    lock (sensitiveExcluded)
                    {
                        sensitiveExcluded.Add(relPath);
                    }
                    return null;
                }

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
                    EstimatedTokens = TokenEstimator.EstimateTokens(content, ext),
                    IsSensitive = isSensitive
                };

                var shaHex = ComputeSha256(content);
                fileObj.OriginalSha256 = shaHex;
                fileObj.ExportedSha256 = shaHex;

                fileObj.Role = FileRoleClassifier.ClassifyRole(fileObj);
                fileObj.IsEntryPoint = fileObj.Role == "Entry Point";
                fileObj.ImportanceScore = ImportanceScorer.ScoreFile(fileObj);
                if (_options.IncludeFiles.Contains(relPath) || _options.IncludeFiles.Contains(fileName))
                {
                    fileObj.ImportanceScore = 10000;
                    fileObj.ImportanceReasons.Add("Manually targeted via --include-file");
                }
                fileObj.Endpoints = ApiRouteExtractor.ExtractEndpoints(fileObj);
                fileObj.Symbols = SymbolExtractor.ExtractSymbols(fileObj);

                ApplyLargeFilePolicy(fileObj, _options);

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

    private static void ApplyLargeFilePolicy(ScannedFile file, ScanOptions options)
    {
        if (options.IncludeLargeFiles) return;
        if (options.FullFilePaths.Contains(file.RelativePath) || options.FullFilePaths.Contains(file.FileName)) return;
        if (!options.SummarizeLargeFiles) return;

        if (file.EstimatedTokens > 30_000)
        {
            file.IsSummarized = true;
            file.SummaryReason = $"Huge file ({file.EstimatedTokens:N0} tokens > 30k limit). Summarized by default to save token budget.";
            file.SummaryContent = GenerateLargeFileSummary(file);
            file.EstimatedTokens = TokenEstimator.EstimateTokens(file.SummaryContent, file.Extension);
            file.HowToInclude = $"--full-file \"{file.RelativePath}\"";
            file.ExportedSha256 = ComputeSha256(file.SummaryContent);
        }
        else if (file.EstimatedTokens >= 15_000)
        {
            file.IsSummarized = true;
            file.SummaryReason = $"Large file ({file.EstimatedTokens:N0} tokens between 15k-30k threshold). Summarized + structure included.";
            file.SummaryContent = GenerateLargeFileSummary(file);
            file.EstimatedTokens = TokenEstimator.EstimateTokens(file.SummaryContent, file.Extension);
            file.HowToInclude = $"--full-file \"{file.RelativePath}\"";
            file.ExportedSha256 = ComputeSha256(file.SummaryContent);
        }
        else if (file.EstimatedTokens >= options.LargeFileThreshold && file.ImportanceScore < 70)
        {
            file.IsSummarized = true;
            file.SummaryReason = $"Large file ({file.EstimatedTokens:N0} tokens >= {options.LargeFileThreshold:N0} threshold with importance {file.ImportanceScore} < 70). Summarized.";
            file.SummaryContent = GenerateLargeFileSummary(file);
            file.EstimatedTokens = TokenEstimator.EstimateTokens(file.SummaryContent, file.Extension);
            file.HowToInclude = $"--full-file \"{file.RelativePath}\"";
            file.ExportedSha256 = ComputeSha256(file.SummaryContent);
        }
    }

    private static string GenerateLargeFileSummary(ScannedFile file)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"/* [JJ RepoPack Large File Summary]");
        sb.AppendLine($" * File: {file.RelativePath}");
        sb.AppendLine($" * Type: {file.Role} ({file.Extension})");
        sb.AppendLine($" * Approximate Size: {file.LineCount:N0} lines, ~{file.EstimatedTokens:N0} original tokens");
        sb.AppendLine($" * Why Summarized: {file.SummaryReason}");
        sb.AppendLine($" * How To Include Full Content: Use CLI flag --full-file \"{file.RelativePath}\" or --include-large");
        sb.AppendLine($" *");
        if (file.Symbols.Count > 0)
        {
            sb.AppendLine($" * Main Symbols / Components ({file.Symbols.Count}):");
            foreach (var sym in file.Symbols.Take(25))
                sb.AppendLine($" *   - {sym}");
        }
        if (file.Endpoints.Count > 0)
        {
            sb.AppendLine($" * Defined API Endpoints ({file.Endpoints.Count}):");
            foreach (var ep in file.Endpoints.Take(15))
                sb.AppendLine($" *   - {ep.Method} {ep.Path}");
        }
        sb.AppendLine($" * */");
        sb.AppendLine();
        sb.AppendLine($"// First 30 lines of file structure:");
        var lines = file.Content.Split('\n');
        foreach (var line in lines.Take(30))
        {
            sb.AppendLine(line.TrimEnd());
        }
        if (lines.Length > 30)
        {
            sb.AppendLine($"// ... ({lines.Length - 30:N0} lines truncated in summary) ...");
        }
        return sb.ToString();
    }

    private static string ComputeSha256(string content)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private HashSet<string>? GetGitChangedFiles(string root, string sinceRef)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "git",
                Arguments = $"diff --name-only {(string.IsNullOrWhiteSpace(sinceRef) ? "HEAD~1" : sinceRef)}",
                WorkingDirectory = root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc == null) return null;
            var output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit();
            if (proc.ExitCode != 0)
            {
                psi.Arguments = "diff --name-only";
                using var proc2 = System.Diagnostics.Process.Start(psi);
                if (proc2 != null)
                {
                    output = proc2.StandardOutput.ReadToEnd();
                    proc2.WaitForExit();
                }
            }
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var trimmed = line.Trim().Replace('\\', '/');
                if (!string.IsNullOrEmpty(trimmed)) set.Add(trimmed);
            }
            return set;
        }
        catch
        {
            return null;
        }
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
