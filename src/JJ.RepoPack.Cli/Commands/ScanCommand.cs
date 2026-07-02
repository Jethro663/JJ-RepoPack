using System;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using Spectre.Console;

namespace JJ.RepoPack.Cli.Commands;

public static class ScanCommand
{
    public static Command GetCommand()
    {
        var dirArg = new Argument<string>("directory", () => ".", "Target directory to scan");
        var noJjignoreOpt = new Option<bool>("--no-jjignore", "Ignore .jjignore file rules");
        var noGitignoreOpt = new Option<bool>("--no-gitignore", "Ignore .gitignore file rules");
        var includeOpt = new Option<string[]>("--include", "File extensions to include (e.g. .cs .ts)");

        var cmd = new Command("scan", "Scan a repository and display structure, stack, and token statistics");
        cmd.AddArgument(dirArg);
        cmd.AddOption(noJjignoreOpt);
        cmd.AddOption(noGitignoreOpt);
        cmd.AddOption(includeOpt);

        cmd.SetHandler(async (string dir, bool noJjignore, bool noGitignore, string[] include) =>
        {
            var targetDir = Path.GetFullPath(dir);
            if (!Directory.Exists(targetDir))
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] Directory not found: {targetDir}");
                return;
            }

            var options = new ScanOptions
            {
                RootPath = targetDir,
                RespectJjignore = !noJjignore,
                RespectGitignore = !noGitignore
            };

            if (include != null && include.Length > 0)
            {
                foreach (var inc in include) options.IncludeExtensions.Add(inc);
            }

            var scanner = new RepositoryScanner(options);
            ProjectInfo info = null!;

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync("[yellow]Scanning repository codebase...[/]", async ctx =>
                {
                    info = await scanner.ScanAsync();
                });

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[bold cyan]Project Scan Results:[/] {info.ProjectName}");
            AnsiConsole.MarkupLine($"[grey]Path:[/] {info.RootPath}");
            AnsiConsole.WriteLine();

            // Stats Table
            var statsTable = new Table().Border(TableBorder.Rounded);
            statsTable.AddColumn("Metric");
            statsTable.AddColumn("Value");
            statsTable.AddRow("Total Files Included", $"[bold green]{info.TotalFiles:N0}[/]");
            statsTable.AddRow("Total Lines of Code", $"[bold green]{info.TotalLines:N0}[/]");
            statsTable.AddRow("Total Characters", $"{info.TotalCharacters:N0}");
            statsTable.AddRow("Estimated AI Tokens", $"[bold yellow]~{info.EstimatedTokens:N0}[/]");
            statsTable.AddRow("Excluded Secret Files", $"[bold red]{info.ExcludedSensitiveFiles.Count}[/]");
            AnsiConsole.Write(statsTable);
            AnsiConsole.WriteLine();

            // Types Table
            if (info.FilesByType.Count > 0)
            {
                var typeTable = new Table().Border(TableBorder.Simple);
                typeTable.AddColumn("File Category");
                typeTable.AddColumn("Count");
                foreach (var kvp in info.FilesByType.OrderByDescending(k => k.Value))
                {
                    typeTable.AddRow($"[cyan]{kvp.Key}[/]", $"{kvp.Value:N0}");
                }
                AnsiConsole.Write(typeTable);
                AnsiConsole.WriteLine();
            }

            if (info.ExcludedSensitiveFiles.Count > 0)
            {
                AnsiConsole.MarkupLine("[bold red]🔒 Excluded Sensitive Files (Secrets Detected):[/]");
                foreach (var sec in info.ExcludedSensitiveFiles.Take(5))
                {
                    AnsiConsole.MarkupLine($"  - [grey]{sec}[/]");
                }
                if (info.ExcludedSensitiveFiles.Count > 5)
                {
                    AnsiConsole.MarkupLine($"  - [grey]...and {info.ExcludedSensitiveFiles.Count - 5} more.[/]");
                }
                AnsiConsole.WriteLine();
            }

            AnsiConsole.MarkupLine($"[grey]Tip: Use [/][bold cyan]jjx export . --budget 128k[/][grey] to generate a context pack.[/]");
        }, dirArg, noJjignoreOpt, noGitignoreOpt, includeOpt);

        return cmd;
    }
}
