using System.Collections.Generic;

namespace JJ.RepoPack.Core.Models;

public class ScanOptions
{
    public string RootPath { get; set; } = string.Empty;
    public bool RespectGitignore { get; set; } = true;
    public bool RespectJjignore { get; set; } = true;
    public HashSet<string> IncludeExtensions { get; set; } = new(System.StringComparer.OrdinalIgnoreCase);
    public HashSet<string> ExcludePatterns { get; set; } = new(System.StringComparer.OrdinalIgnoreCase);
    public bool ExcludeSensitiveFiles { get; set; } = true;
    public long MaxFileSize { get; set; } = 1024 * 1024; // 1 MB default limit
}
