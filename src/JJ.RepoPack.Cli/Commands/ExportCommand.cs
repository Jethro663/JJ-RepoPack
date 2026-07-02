using System;
using System.CommandLine;
using System.IO;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Exporting;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using Spectre.Console;

namespace JJ.RepoPack.Cli.Commands;

public static class ExportCommand
{
    public static Command GetCommand()
    {
        var dirArg = new Argument<string>("directory", () => ".", "Target directory to export");
        var modeOpt = new Option<string>("--mode", () => "current-state", "Export mode (current-state, ai-context, bug-report)");
        var budgetOpt = new Option<string>("--budget", () => "unlimited", "Token budget limit (e.g. 8k, 32k, 128k, 300k, unlimited)");
        var outputOpt = new Option<string>("--output", () => "CURRENT_REPO_STATE.md", "Output markdown file path");
        var noJjignoreOpt = new Option<bool>("--no-jjignore", "Ignore .jjignore file rules");
        var noGitignoreOpt = new Option<bool>("--no-gitignore", "Ignore .gitignore file rules");

        var cmd = new Command("export", "Export codebase into a token-optimized Markdown context pack");
        cmd.AddArgument(dirArg);
        cmd.AddOption(modeOpt);
        cmd.AddOption(budgetOpt);
        cmd.AddOption(outputOpt);
        cmd.AddOption(noJjignoreOpt);
        cmd.AddOption(noGitignoreOpt);

        cmd.SetHandler(async (string dir, string mode, string budget, string output, bool noJjignore, bool noGitignore) =>
        {
            var targetDir = Path.GetFullPath(dir);
            if (!Directory.Exists(targetDir))
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] Directory not found: {targetDir}");
                return;
            }

            var scanOptions = new ScanOptions
            {
                RootPath = targetDir,
                RespectJjignore = !noJjignore,
                RespectGitignore = !noGitignore
            };

            var exportOptions = new ExportOptions
            {
                ExportMode = mode,
                TokenBudget = budget,
                OutputPath = output
            };

            var scanner = new RepositoryScanner(scanOptions);
            var exporter = new MarkdownExporter(exportOptions);
            ProjectInfo info = null!;

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync($"[yellow]Scanning repository and generating markdown pack ({budget})...[/]", async ctx =>
                {
                    info = await scanner.ScanAsync();
                    await exporter.ExportToFileAsync(info);
                });

            var outPath = Path.GetFullPath(output);
            var fi = new FileInfo(outPath);

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[bold green]✔ Export Successful![/]");
            AnsiConsole.MarkupLine($"[grey]Output File:[/] [bold cyan]{outPath}[/]");
            AnsiConsole.MarkupLine($"[grey]File Size:[/] {fi.Length / 1024.0:N1} KB");
            AnsiConsole.MarkupLine($"[grey]Mode:[/] {mode} | [grey]Budget:[/] {budget}");
            AnsiConsole.MarkupLine($"[grey]Total Files Scanned:[/] {info.TotalFiles} | [grey]Estimated Tokens:[/] ~{info.EstimatedTokens:N0}");
            AnsiConsole.WriteLine();
        }, dirArg, modeOpt, budgetOpt, outputOpt, noJjignoreOpt, noGitignoreOpt);

        return cmd;
    }
}
