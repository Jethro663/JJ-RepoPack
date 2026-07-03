using System;
using System.CommandLine;
using System.IO;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Analysis;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using Spectre.Console;

namespace JJ.RepoPack.Cli.Commands;

public static class MapCommand
{
    public static Command GetCommand()
    {
        var dirArg = new Argument<string>("directory", () => ".", "Target directory to map");
        var formatOpt = new Option<string>("--format", () => "ascii", "Output format: 'ascii', 'json', or 'both'");
        var outputOpt = new Option<string?>("--output", "File path to save output (e.g. repo-map.json or repo-map.txt)");
        var noJjignoreOpt = new Option<bool>("--no-jjignore", "Ignore .jjignore file rules");
        var noGitignoreOpt = new Option<bool>("--no-gitignore", "Ignore .gitignore file rules");

        var cmd = new Command("map", "Generate a repository structure map (ASCII tree or JSON map)");
        cmd.AddArgument(dirArg);
        cmd.AddOption(formatOpt);
        cmd.AddOption(outputOpt);
        cmd.AddOption(noJjignoreOpt);
        cmd.AddOption(noGitignoreOpt);

        cmd.SetHandler(async (string dir, string format, string? output, bool noJjignore, bool noGitignore) =>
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

            var scanner = new RepositoryScanner(scanOptions);
            ProjectInfo info = null!;

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync("[yellow]Scanning repository codebase for map generation...[/]", async ctx =>
                {
                    info = await scanner.ScanAsync();
                });

            string asciiTree = RepoMapGenerator.GenerateAsciiTree(info);
            string jsonMap = RepoMapGenerator.GenerateJsonMap(info);

            bool showAscii = format.Equals("ascii", StringComparison.OrdinalIgnoreCase) || format.Equals("both", StringComparison.OrdinalIgnoreCase);
            bool showJson = format.Equals("json", StringComparison.OrdinalIgnoreCase) || format.Equals("both", StringComparison.OrdinalIgnoreCase);

            if (showAscii)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine($"[bold cyan]Repository Tree Map (ASCII):[/] {info.ProjectName}");
                AnsiConsole.Write(new Panel(asciiTree) { Border = BoxBorder.Rounded });
            }

            if (showJson && string.IsNullOrEmpty(output))
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine($"[bold cyan]Repository Map (JSON):[/] {info.ProjectName}");
                AnsiConsole.WriteLine(jsonMap);
            }

            if (!string.IsNullOrEmpty(output))
            {
                string contentToWrite = format.Equals("json", StringComparison.OrdinalIgnoreCase) ? jsonMap :
                                        (format.Equals("ascii", StringComparison.OrdinalIgnoreCase) ? asciiTree :
                                        asciiTree + "\n--- JSON MAP ---\n" + jsonMap);
                await File.WriteAllTextAsync(output, contentToWrite);
                AnsiConsole.MarkupLine($"[green]✓ Map saved to:[/] {Path.GetFullPath(output)}");
            }
        }, dirArg, formatOpt, outputOpt, noJjignoreOpt, noGitignoreOpt);

        return cmd;
    }
}
