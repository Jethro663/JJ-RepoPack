# JJ RepoPack (formerly JD-Code Exporter)

> **Linux-first AI-context builder for developer manual coding workflows.**
> Migrate codebases into structured, token-optimized, AI-ready Markdown context packs without surrendering control to coding agents.

---

## 1. Vision & Core Philosophy

```txt
Code manually.
Export intelligently.
Ask AI clearly.
Stay in control.
```

JJ RepoPack scans a codebase, understands its structure, filters out noise, tags important files, estimates AI context tokens, and exports clean Markdown packs for LLM chat workflows. It is **not** an autonomous coding agent that edits your codebase directly—it is a high-precision context builder that puts you in control.

---

## 2. Project Architecture

This repository is undergoing a complete Linux-first rebuild targeting **.NET 8/9**:
- `src/JJ.RepoPack.Core/`: Standalone C# library handling directory scanning, `.jjignore` rules, symbol/route extraction, token estimation, and Markdown generation.
- `src/JJ.RepoPack.Cli/`: Terminal command-line tool (`jjx`) for scripting and headless context export.
- `src/JJ.RepoPack.Gui/`: Cross-platform Avalonia UI desktop application for visual inspection and export.
- `src/JJ.RepoPack.Tests/`: Automated xUnit test suite for core verification.
- `templates/`: Specialized Markdown export templates for 11 targeted AI workflows (bug reporting, refactor planning, architecture review, etc.).
- `JD-Code Exporter/`: Historical Windows WinForms prototype (baseline reference).

---

## 3. Command-Line Usage (`jjx`)

```bash
# Initialize project configuration (.jjignore and .jjpack.json)
jjx init .

# Scan repository and display detected stack, file count, and token estimation
jjx scan .

# Export full current repo state to Markdown
jjx export . --mode current-state --output CURRENT_REPO_STATE.md

# Export with token budget cap (8k, 32k, 128k, 300k)
jjx export . --budget 128k --mode ai-context

# Export bug report context for LLM troubleshooting
jjx export . --mode bug-report --output BUG_REPORT.md
```

---

## 4. Building & Running on Linux

### Prerequisites
- .NET 8.0 SDK (installed locally via `~/.dotnet/dotnet` or system package manager)

### Run Unit Tests
```bash
~/.dotnet/dotnet test src/JJ.RepoPack.Tests/JJ.RepoPack.Tests.csproj
```

### Build & Run CLI
```bash
~/.dotnet/dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- --help
```

---

## 5. License
MIT License. Created by JakiDustin / AI Code Exporter Team.
