using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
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

        for (int gi = 0; gi < filesByDir.Count; gi++)
        {
            var group = filesByDir[gi];
            bool isLastGroup = gi == filesByDir.Count - 1;
            string dirPrefix = isLastGroup ? "└── " : "├── ";
            string childPrefix = isLastGroup ? "    " : "│   ";

            if (group.Key != ".")
            {
                sb.AppendLine($"{dirPrefix}{group.Key}/");
                var files = group.OrderBy(f => f.FileName).ToList();
                for (int fi = 0; fi < files.Count; fi++)
                {
                    var file = files[fi];
                    string filePrefix = fi == files.Count - 1 ? "└── " : "├── ";
                    sb.AppendLine($"{childPrefix}{filePrefix}{file.FileName} ({file.Role}, ~{file.EstimatedTokens} tokens)");
                }
            }
            else
            {
                var files = group.OrderBy(f => f.FileName).ToList();
                for (int fi = 0; fi < files.Count; fi++)
                {
                    var file = files[fi];
                    // Root-level files: check if this is the very last item overall
                    bool isLastRootFile = isLastGroup && fi == files.Count - 1;
                    string filePrefix = isLastRootFile ? "└── " : "├── ";
                    sb.AppendLine($"{filePrefix}{file.FileName} ({file.Role}, ~{file.EstimatedTokens} tokens)");
                }
            }
        }

        return sb.ToString();
    }

    public static string GenerateJsonMap(ProjectInfo info)
    {
        var mapObject = new
        {
            projectName = info.ProjectName,
            totalFiles = info.TotalFiles,
            totalTokens = info.EstimatedTokens,
            files = info.Files.Select(f => new
            {
                path = f.RelativePath,
                role = f.Role,
                tokens = f.EstimatedTokens,
                importance = f.ImportanceScore
            }).ToArray()
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        return JsonSerializer.Serialize(mapObject, options);
    }
}
