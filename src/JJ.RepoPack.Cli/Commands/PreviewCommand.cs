using System;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using JJ.RepoPack.Core.Tokenization;
using Spectre.Console;

namespace JJ.RepoPack.Cli.Commands;

public static class PreviewCommand
{
    public static Command GetCommand()
    {
        var dirArg = new Argument<string>("directory", () => ".", "Target directory to preview");

        var cmd = new Command("preview", "Preview export statistics, token usage, included/skipped files, and secrets before exporting");
        cmd.AddArgument(dirArg);
        CliOptions.AddAllOptions(cmd);

        cmd.SetHandler(async (System.CommandLine.Invocation.InvocationContext ctx) =>
        {
            var dir = ctx.ParseResult.GetValueForArgument(dirArg);
            var targetDir = Path.GetFullPath(dir);
            if (!Directory.Exists(targetDir))
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] Directory not found: {targetDir}");
                return;
            }

            var (scanOptions, exportOptions) = await CliOptions.BuildOptionsAsync(ctx, targetDir, "ai-context");
            if (ctx.ParseResult.FindResultFor(CliOptions.BudgetOpt) == null && string.IsNullOrEmpty(exportOptions.TokenBudget))
            {
                exportOptions.TokenBudget = "large";
            }

            var scanner = new RepositoryScanner(scanOptions);
            ProjectInfo info = null!;

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync($"[yellow]Scanning repository and calculating token budget ({exportOptions.TokenBudget})...[/]", async ctx =>
                {
                    info = await scanner.ScanAsync();
                });

            var (included, skipped, currentTokens) = TokenEstimator.FilterByBudget(
                info.Files.OrderByDescending(f => f.ImportanceScore), exportOptions.TokenBudget);
            int budgetLimit = TokenEstimator.GetBudgetLimit(exportOptions.TokenBudget);

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[bold cyan]Export Preview for Project:[/] [yellow]{info.ProjectName}[/]");
            AnsiConsole.MarkupLine($"[grey]Path:[/] {info.RootPath} | [grey]Mode:[/] {exportOptions.ExportMode} | [grey]Budget:[/] {exportOptions.TokenBudget} ({budgetLimit:N0} tokens)");
            AnsiConsole.WriteLine();

            // Summary grid
            var grid = new Grid();
            grid.AddColumn();
            grid.AddColumn();
            grid.AddRow("[bold green]Included Files:[/] " + $"{included.Count} (~{currentTokens:N0} tokens)", "[bold yellow]Skipped Files:[/] " + $"{skipped.Count} (~{skipped.Sum(x => x.EstimatedTokens):N0} tokens)");
            grid.AddRow("[bold blue]Total Files Scanned:[/] " + $"{info.TotalFiles} (~{info.EstimatedTokens:N0} tokens)", "[bold red]Excluded Sensitive:[/] " + $"{info.ExcludedSensitiveFiles.Count} secrets/credentials");
            AnsiConsole.Write(new Panel(grid) { Header = new PanelHeader("Pre-Export Token Summary"), Border = BoxBorder.Rounded });
            AnsiConsole.WriteLine();

            // Top 10 Included table
            if (included.Count > 0)
            {
                var incTable = new Table().Border(TableBorder.Rounded).Title("[bold green]Top Included Files (by Importance)[/]");
                incTable.AddColumn("File Path");
                incTable.AddColumn("Role");
                incTable.AddColumn("Tokens");
                incTable.AddColumn("Importance");

                foreach (var f in included.Take(10))
                {
                    incTable.AddRow(f.RelativePath, f.Role, $"~{f.EstimatedTokens:N0}", $"[cyan]{f.ImportanceScore}[/]");
                }
                AnsiConsole.Write(incTable);
                if (included.Count > 10) AnsiConsole.MarkupLine($"[grey]...and {included.Count - 10} more included files.[/]");
                AnsiConsole.WriteLine();
            }

            // Top Skipped table
            if (skipped.Count > 0)
            {
                var skipTable = new Table().Border(TableBorder.Rounded).Title("[bold yellow]Top Skipped Files (Due to Budget)[/]");
                skipTable.AddColumn("File Path");
                skipTable.AddColumn("Tokens");
                skipTable.AddColumn("Skip Reason");
                skipTable.AddColumn("How To Include");

                foreach (var f in skipped.Take(10))
                {
                    skipTable.AddRow(f.RelativePath, $"~{f.EstimatedTokens:N0}", f.SkipReason ?? "budget", f.HowToInclude ?? "");
                }
                AnsiConsole.Write(skipTable);
                if (skipped.Count > 10) AnsiConsole.MarkupLine($"[grey]...and {skipped.Count - 10} more skipped files.[/]");
                AnsiConsole.WriteLine();
            }

            // Secrets table
            if (info.ExcludedSensitiveFiles.Count > 0)
            {
                var secTable = new Table().Border(TableBorder.Rounded).Title("[bold red]Excluded Sensitive & Secret Files[/]");
                secTable.AddColumn("Excluded File Path");
                secTable.AddColumn("Risk Type");
                secTable.AddColumn("Override Guidance");

                foreach (var s in info.ExcludedSensitiveFiles)
                {
                    secTable.AddRow(s, "Secret / Credential File", "--allow-secrets");
                }
                AnsiConsole.Write(secTable);
                AnsiConsole.WriteLine();
            }

            AnsiConsole.MarkupLine("[bold green]Tip:[/] Run [white]jjx export --mode " + exportOptions.ExportMode + " --budget " + exportOptions.TokenBudget + "[/] to generate this context pack.");
        });

        return cmd;
    }
}
