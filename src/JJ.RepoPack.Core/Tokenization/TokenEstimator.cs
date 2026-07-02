using System;
using System.Collections.Generic;
using System.Linq;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Tokenization;

public static class TokenEstimator
{
    public static int EstimateTokens(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        // Standard code estimation: ~4 chars per token
        return text.Length / 4;
    }

    public static int GetBudgetLimit(string budgetStr)
    {
        if (string.IsNullOrWhiteSpace(budgetStr) || budgetStr.Equals("unlimited", StringComparison.OrdinalIgnoreCase))
            return int.MaxValue;

        var clean = budgetStr.Trim().ToLowerInvariant();
        if (clean.EndsWith("k"))
        {
            if (int.TryParse(clean.Substring(0, clean.Length - 1), out int k))
                return k * 1000;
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
                included.Add(file);
                currentTokens += file.EstimatedTokens;
            }
            else
            {
                skipped.Add(file);
            }
        }

        // Re-sort included by path for clean export reading order
        return (included.OrderBy(f => f.RelativePath).ToList(), skipped, currentTokens);
    }
}
