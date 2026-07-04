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
        var outputOpt = new Option<string>("--output", () => "CURRENT_REPO_STATE.md", "Output markdown file path");

        var cmd = new Command("export", "Export codebase into a token-optimized Markdown context pack");
        cmd.AddArgument(dirArg);
        CliOptions.AddAllOptions(cmd, outputOpt);

        cmd.SetHandler(async (System.CommandLine.Invocation.InvocationContext ctx) =>
        {
            var dir = ctx.ParseResult.GetValueForArgument(dirArg);
            var targetDir = Path.GetFullPath(dir);
            if (!Directory.Exists(targetDir))
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] Directory not found: {targetDir}");
                return;
            }

            var (scanOptions, exportOptions) = await CliOptions.BuildOptionsAsync(ctx, targetDir, "current-state");
            var output = ctx.ParseResult.GetValueForOption(outputOpt) ?? "CURRENT_REPO_STATE.md";
            exportOptions.OutputPath = output;

            var scanner = new RepositoryScanner(scanOptions);
            ProjectInfo info = null!;

            var isObsidian = string.Equals(exportOptions.Format, "obsidian", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(exportOptions.Format, "obsidian-graph", StringComparison.OrdinalIgnoreCase);

            if (isObsidian)
            {
                var targetVault = Path.GetFullPath(exportOptions.OutputDir ?? Path.Combine(targetDir, "obsidian_vault"));
                await AnsiConsole.Status()
                    .Spinner(Spinner.Known.Dots)
                    .StartAsync($"[yellow]Scanning repository and generating 3D Obsidian Mind Map ({exportOptions.TokenBudget})...[/]", async ctx =>
                    {
                        info = await scanner.ScanAsync();
                        var graphExporter = new ObsidianGraphExporter();
                        await graphExporter.ExportGraphAsync(info, targetVault, exportOptions);
                    });

                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine($"[bold green]✔ 3D Obsidian Mind Map Export Successful![/]");
                AnsiConsole.MarkupLine($"[grey]Knowledge Vault Directory:[/] [bold cyan]{targetVault}[/]");
                AnsiConsole.MarkupLine($"[grey]Mode:[/] {exportOptions.ExportMode} | [grey]Budget:[/] {exportOptions.TokenBudget}");
                AnsiConsole.MarkupLine($"[grey]Total Files Scanned:[/] {info.TotalFiles} | [grey]Estimated Tokens:[/] ~{info.EstimatedTokens:N0}");
                AnsiConsole.WriteLine();
                return;
            }

            var exporter = new MarkdownExporter(exportOptions);
            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync($"[yellow]Scanning repository and generating markdown pack ({exportOptions.TokenBudget})...[/]", async ctx =>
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
            AnsiConsole.MarkupLine($"[grey]Mode:[/] {exportOptions.ExportMode} | [grey]Budget:[/] {exportOptions.TokenBudget}");
            AnsiConsole.MarkupLine($"[grey]Total Files Scanned:[/] {info.TotalFiles} | [grey]Estimated Tokens:[/] ~{info.EstimatedTokens:N0}");
            AnsiConsole.WriteLine();
        });

        return cmd;
    }
}
