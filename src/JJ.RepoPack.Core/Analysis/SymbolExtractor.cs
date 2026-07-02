using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Analysis;

public static class SymbolExtractor
{
    private static readonly Regex CSharpSymbolRegex = new(
        @"(?:public|internal|protected|private|static|async|abstract|sealed|partial|class|struct|interface|record|enum)\s+(?:class|struct|interface|record|enum|void|int|string|bool|Task<[^>]+>|Task|List<[^>]+>|[A-Z][A-Za-z0-9_]*)\s+([A-Z][A-Za-z0-9_]*)\s*(?:<[^>]+>)?\s*(?:\(|:|\{)",
        RegexOptions.Compiled);

    private static readonly Regex JsTsSymbolRegex = new(
        @"(?:export\s+)?(?:default\s+)?(?:class|interface|type|function|const|let|var)\s+([A-Z][A-Za-z0-9_]*)\s*(?:<[^>]+>)?\s*(?:=|:|\{|\()",
        RegexOptions.Compiled);

    private static readonly Regex PythonSymbolRegex = new(
        @"^(?:async\s+)?(?:def|class)\s+([A-Za-z0-9_]+)\s*(?:\(|\:)",
        RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex GoSymbolRegex = new(
        @"^(?:func|type)\s+([A-Z][A-Za-z0-9_]*)\s*(?:\(|struct|interface)",
        RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex RustSymbolRegex = new(
        @"(?:pub\s+)?(?:struct|enum|trait|fn)\s+([A-Z][A-Za-z0-9_]*)\s*(?:<[^>]+>)?\s*(?:\(|\{|;)",
        RegexOptions.Compiled);

    public static List<string> ExtractSymbols(ScannedFile file)
    {
        var symbols = new HashSet<string>();
        if (string.IsNullOrEmpty(file.Content)) return new List<string>();

        var ext = file.Extension.ToLowerInvariant();
        Regex? regex = ext switch
        {
            ".cs" => CSharpSymbolRegex,
            ".js" or ".jsx" or ".ts" or ".tsx" => JsTsSymbolRegex,
            ".py" => PythonSymbolRegex,
            ".go" => GoSymbolRegex,
            ".rs" => RustSymbolRegex,
            _ => null
        };

        if (regex != null)
        {
            foreach (Match m in regex.Matches(file.Content))
            {
                var sym = m.Groups[1].Value.Trim();
                if (!string.IsNullOrEmpty(sym) && sym.Length > 1 && !IsReservedWord(sym))
                {
                    symbols.Add(sym);
                }
            }
        }

        return new List<string>(symbols);
    }

    private static bool IsReservedWord(string word)
    {
        return word switch
        {
            "if" or "else" or "for" or "while" or "return" or "new" or "this" or "void" or "int" or "string" or "bool" or "true" or "false" or "null" or "undefined" => true,
            _ => false
        };
    }
}
