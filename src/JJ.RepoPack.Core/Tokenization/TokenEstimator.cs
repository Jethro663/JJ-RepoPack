using System;
using System.Collections.Generic;
using System.Linq;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Tokenization;

public static class TokenEstimator
{
    public static int EstimateTokens(string text, string? extension = null)
    {
        if (string.IsNullOrEmpty(text)) return 0;

        if (!string.IsNullOrEmpty(extension))
        {
            var ext = extension.ToLowerInvariant();
            if (ext == ".md" || ext == ".txt" || ext == ".rst" || ext == ".adoc")
            {
                int words = CountWords(text);
                int byWords = (int)(words * 1.33);
                int byChars = (int)(text.Length / 3.6);
                return Math.Max(1, Math.Max(byWords, byChars));
            }
            if (IsCodeExtension(ext))
            {
                return EstimateCodeTokens(text);
            }
        }

        // Standard fallback code/text estimation: ~4 chars per token
        return text.Length / 4;
    }

    private static bool IsCodeExtension(string ext)
    {
        return ext switch
        {
            ".cs" or ".js" or ".ts" or ".jsx" or ".tsx" or ".py" or ".java" or ".go" or ".rs" or
            ".rb" or ".php" or ".c" or ".h" or ".cpp" or ".hpp" or ".cc" or ".sql" or ".sh" or
            ".json" or ".yaml" or ".yml" or ".xml" or ".html" or ".css" => true,
            _ => false
        };
    }

    private static int CountWords(string text)
    {
        int count = 0;
        bool inWord = false;
        foreach (char c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                inWord = false;
            }
            else if (!inWord)
            {
                inWord = true;
                count++;
            }
        }
        return count;
    }

    private static int EstimateCodeTokens(string text)
    {
        int compressedChars = 0;
        int consecutiveSpaces = 0;

        foreach (char c in text)
        {
            if (c == ' ' || c == '\t')
            {
                consecutiveSpaces++;
                if (consecutiveSpaces == 1 || consecutiveSpaces % 4 == 0)
                {
                    compressedChars++;
                }
            }
            else
            {
                consecutiveSpaces = 0;
                compressedChars++;
            }
        }

        return Math.Max(1, (int)(compressedChars / 3.7));
    }

    public static int GetBudgetLimit(string budgetStr)
    {
        if (string.IsNullOrWhiteSpace(budgetStr) || budgetStr.Equals("unlimited", StringComparison.OrdinalIgnoreCase))
            return int.MaxValue;

        var clean = budgetStr.Trim().ToLowerInvariant().Replace("_", "").Replace("-", "");
        return clean switch
        {
            "tiny" => 8_000,
            "small" => 32_000,
            "medium" => 64_000,
            "large" => 128_000,
            "huge" => 300_000,
            _ => ParseNumericBudget(clean)
        };
    }

    private static int ParseNumericBudget(string clean)
    {
        if (clean.EndsWith("k"))
        {
            if (int.TryParse(clean.Substring(0, clean.Length - 1), out int k))
                return k * 1000;
        }
        if (clean.EndsWith("m"))
        {
            if (int.TryParse(clean.Substring(0, clean.Length - 1), out int m))
                return m * 1_000_000;
        }
        if (int.TryParse(clean, out int val))
            return val;

        return int.MaxValue;
    }

    public static (List<ScannedFile> Included, List<ScannedFile> Skipped, int TotalTokens) FilterByBudget(
        IEnumerable<ScannedFile> files, string budgetStr)
    {
        int limit = GetBudgetLimit(budgetStr);
        if (limit == int.MaxValue)
        {
            var list = files.ToList();
            foreach (var f in list)
            {
                f.ShouldInclude = true;
                f.SkipReason = null;
            }
            int total = list.Sum(f => f.EstimatedTokens);
            return (list, new List<ScannedFile>(), total);
        }

        // Sort by ImportanceScore descending, then by path
        var sorted = files.OrderByDescending(f => f.ImportanceScore).ThenBy(f => f.RelativePath).ToList();
        var included = new List<ScannedFile>();
        var skipped = new List<ScannedFile>();
        int currentTokens = 0;

        foreach (var file in sorted)
        {
            if (currentTokens + file.EstimatedTokens <= limit)
            {
                file.ShouldInclude = true;
                file.SkipReason = null;
                included.Add(file);
                currentTokens += file.EstimatedTokens;
            }
            else
            {
                file.ShouldInclude = false;
                file.SkipReason = "budget_limit";
                file.HowToInclude = $"--include-file \"{file.RelativePath}\"";
                skipped.Add(file);
            }
        }

        // Re-sort included by path for clean export reading order
        return (included.OrderBy(f => f.RelativePath).ToList(), skipped, currentTokens);
    }
}
