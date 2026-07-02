using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Analysis;

public static class ApiRouteExtractor
{
    private static readonly Regex AspNetAttributeRegex = new(
        @"\[Http(Get|Post|Put|Delete|Patch)\s*\(\s*""([^""]+)""\s*\)\s*\]",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex AspNetMinimalRegex = new(
        @"app\.Map(Get|Post|Put|Delete|Patch)\s*\(\s*""([^""]+)""\s*,\s*([^\s,\)]+)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex ExpressRouteRegex = new(
        @"(?:app|router)\.(get|post|put|delete|patch)\s*\(\s*['""]([^'""]+)['""]\s*,\s*([^\s,\)]+)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex PythonRouteRegex = new(
        @"@(?:app|router)\.(get|post|put|delete|patch|route)\s*\(\s*['""]([^'""]+)['""]",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static List<ApiEndpoint> ExtractEndpoints(ScannedFile file)
    {
        var endpoints = new List<ApiEndpoint>();
        if (string.IsNullOrEmpty(file.Content)) return endpoints;

        var ext = file.Extension.ToLowerInvariant();
        if (ext == ".cs")
        {
            foreach (Match match in AspNetAttributeRegex.Matches(file.Content))
            {
                endpoints.Add(new ApiEndpoint
                {
                    Method = match.Groups[1].Value.ToUpperInvariant(),
                    Path = match.Groups[2].Value,
                    File = file.RelativePath,
                    Handler = "AttributeRoute"
                });
            }
            foreach (Match match in AspNetMinimalRegex.Matches(file.Content))
            {
                endpoints.Add(new ApiEndpoint
                {
                    Method = match.Groups[1].Value.ToUpperInvariant(),
                    Path = match.Groups[2].Value,
                    File = file.RelativePath,
                    Handler = match.Groups[3].Value
                });
            }
        }
        else if (ext == ".js" || ext == ".ts")
        {
            foreach (Match match in ExpressRouteRegex.Matches(file.Content))
            {
                endpoints.Add(new ApiEndpoint
                {
                    Method = match.Groups[1].Value.ToUpperInvariant(),
                    Path = match.Groups[2].Value,
                    File = file.RelativePath,
                    Handler = match.Groups[3].Value
                });
            }
        }
        else if (ext == ".py")
        {
            foreach (Match match in PythonRouteRegex.Matches(file.Content))
            {
                endpoints.Add(new ApiEndpoint
                {
                    Method = match.Groups[1].Value.ToUpperInvariant(),
                    Path = match.Groups[2].Value,
                    File = file.RelativePath,
                    Handler = "PythonRoute"
                });
            }
        }

        return endpoints;
    }
}
