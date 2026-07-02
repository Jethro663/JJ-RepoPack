using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Analysis;

public static class RepoMapGenerator
{
    public static string GenerateAsciiTree(ProjectInfo info)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{info.ProjectName}/");

        var filesByDir = info.Files
            .GroupBy(f => string.IsNullOrEmpty(f.DirectoryPath) ? "." : f.DirectoryPath)
            .OrderBy(g => g.Key)
            .ToList();

        foreach (var group in filesByDir)
        {
            if (group.Key != ".")
            {
                sb.AppendLine($"├── {group.Key}/");
                foreach (var file in group.OrderBy(f => f.FileName))
                {
                    sb.AppendLine($"│   ├── {file.FileName} ({file.Role}, ~{file.EstimatedTokens} tokens)");
                }
            }
            else
            {
                foreach (var file in group.OrderBy(f => f.FileName))
                {
                    sb.AppendLine($"├── {file.FileName} ({file.Role}, ~{file.EstimatedTokens} tokens)");
                }
            }
        }

        return sb.ToString();
    }

    public static string GenerateJsonMap(ProjectInfo info)
    {
        var sb = new StringBuilder();
        sb.AppendLine("{");
        sb.AppendLine($"  \"projectName\": \"{info.ProjectName}\",");
        sb.AppendLine($"  \"totalFiles\": {info.TotalFiles},");
        sb.AppendLine($"  \"totalTokens\": {info.EstimatedTokens},");
        sb.AppendLine("  \"files\": [");
        for (int i = 0; i < info.Files.Count; i++)
        {
            var f = info.Files[i];
            var comma = i == info.Files.Count - 1 ? "" : ",";
            sb.AppendLine($"    {{ \"path\": \"{f.RelativePath}\", \"role\": \"{f.Role}\", \"tokens\": {f.EstimatedTokens}, \"importance\": {f.ImportanceScore} }}{comma}");
        }
        sb.AppendLine("  ]");
        sb.AppendLine("}");
        return sb.ToString();
    }
}
