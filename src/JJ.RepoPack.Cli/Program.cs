using System;
using System.CommandLine;
using System.Threading.Tasks;
using JJ.RepoPack.Cli.Commands;

namespace JJ.RepoPack.Cli;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var rootCommand = new RootCommand("JJ RepoPack (jjx) — Linux-first AI-context builder for developer manual coding workflows.");

        rootCommand.AddCommand(InitCommand.GetCommand());
        rootCommand.AddCommand(ScanCommand.GetCommand());
        rootCommand.AddCommand(ExportCommand.GetCommand());
        rootCommand.AddCommand(MapCommand.GetCommand());
        rootCommand.AddCommand(PreviewCommand.GetCommand());
        rootCommand.AddCommand(DoctorCommand.GetCommand());

        return await rootCommand.InvokeAsync(args);
    }
}
