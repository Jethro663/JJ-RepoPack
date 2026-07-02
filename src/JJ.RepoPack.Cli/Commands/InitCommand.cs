using System;
using System.CommandLine;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Spectre.Console;

namespace JJ.RepoPack.Cli.Commands;

public static class InitCommand
{
    public static Command GetCommand()
    {
        var dirArg = new Argument<string>("directory", () => ".", "Target directory to initialize");
        var cmd = new Command("init", "Initialize a repository for JJ RepoPack (.jjignore and .jjpack.json)");
        cmd.AddArgument(dirArg);

        cmd.SetHandler(async (string dir) =>
        {
            var targetDir = Path.GetFullPath(dir);
            if (!Directory.Exists(targetDir))
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] Directory not found: {targetDir}");
                return;
            }

            AnsiConsole.MarkupLine($"[bold cyan]Initializing JJ RepoPack in:[/] {targetDir}");

            var jjignorePath = Path.Combine(targetDir, ".jjignore");
            if (!File.Exists(jjignorePath))
            {
                var ignoreContent = @"# JJ RepoPack Ignore Rules (.jjignore)
# Add files or directories to exclude from AI context packs

# Build and IDE outputs
.vs/
bin/
obj/
*.user
*.suo
node_modules/
dist/
build/
coverage/

# Large binaries and databases
*.sqlite
*.db
*.zip
*.tar
*.gz
";
                await File.WriteAllTextAsync(jjignorePath, ignoreContent, Encoding.UTF8);
                AnsiConsole.MarkupLine("[green]✔[/] Created default [bold].jjignore[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]![/] [bold].jjignore[/] already exists, skipping.");
            }

            var jsonPath = Path.Combine(targetDir, ".jjpack.json");
            if (!File.Exists(jsonPath))
            {
                var jsonContent = @"{
  ""defaultMode"": ""current-state"",
  ""defaultBudget"": ""128k"",
  ""includeExtensions"": [],
  ""excludePatterns"": [],
  ""excludeSensitiveFiles"": true
}";
                await File.WriteAllTextAsync(jsonPath, jsonContent, Encoding.UTF8);
                AnsiConsole.MarkupLine("[green]✔[/] Created default [bold].jjpack.json[/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]![/] [bold].jjpack.json[/] already exists, skipping.");
            }

            AnsiConsole.MarkupLine("\n[bold green]Initialization complete![/] Run [cyan]jjx scan[/] to inspect the repository.");
        }, dirArg);

        return cmd;
    }
}
