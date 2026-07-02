using System;
using System.CommandLine;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Spectre.Console;

namespace JJ.RepoPack.Cli.Commands;

public static class DoctorCommand
{
    public static Command GetCommand()
    {
        var cmd = new Command("doctor", "Check system environment, tools, and repository diagnostics");

        cmd.SetHandler(() =>
        {
            AnsiConsole.MarkupLine("[bold cyan]JJ RepoPack Diagnostics (jjx doctor)[/]");
            AnsiConsole.WriteLine();

            var table = new Table().Border(TableBorder.Rounded);
            table.AddColumn("Check");
            table.AddColumn("Status");
            table.AddColumn("Details");

            // OS
            table.AddRow("Operating System", "[green]✔ OK[/]", $"{RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");

            // .NET Runtime
            table.AddRow(".NET Runtime", "[green]✔ OK[/]", $"{RuntimeInformation.FrameworkDescription}");

            // Git
            bool gitOk = false;
            string gitVer = "Not found";
            try
            {
                var psi = new ProcessStartInfo("git", "--version")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var proc = Process.Start(psi);
                if (proc != null)
                {
                    gitVer = proc.StandardOutput.ReadToEnd().Trim();
                    proc.WaitForExit();
                    gitOk = proc.ExitCode == 0;
                }
            }
            catch { }
            table.AddRow("Git Version Control", gitOk ? "[green]✔ OK[/]" : "[yellow]⚠ Missing[/]", gitVer);

            // Current Repo
            var currDir = Directory.GetCurrentDirectory();
            bool isGitRepo = Directory.Exists(Path.Combine(currDir, ".git"));
            table.AddRow("Git Repository", isGitRepo ? "[green]✔ Detected[/]" : "[grey]- None[/]", currDir);

            bool hasJjignore = File.Exists(Path.Combine(currDir, ".jjignore"));
            table.AddRow(".jjignore Rules", hasJjignore ? "[green]✔ Present[/]" : "[yellow]⚠ Missing[/]", hasJjignore ? "Custom ignore rules configured" : "Run 'jjx init' to create");

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        });

        return cmd;
    }
}
