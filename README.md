# JJ RepoPack — AI Context Builder for Developer Workflows

> **Linux-first AI-context builder for developer manual coding workflows.**
> Migrate codebases into structured, token-optimized, AI-ready Markdown context packs without surrendering control to coding agents.

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](src/JJ.RepoPack.sln)
[![Platform](https://img.shields.io/badge/platform-Linux%20%7C%20macOS%20%7C%20Windows-blue)](docs/usage.md)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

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

## 2. Project Architecture & Layering

The project follows a **"Core First, CLI Second, GUI Third, AI Optional"** architectural model built on **.NET 8**:

```mermaid
graph TD
    CLI["CLI (jjx) — Terminal & Scripting"]
    GUI["GUI — Avalonia Desktop Application"]
    Core["JJ.RepoPack.Core — Scanning, Analysis & Export Engine"]
    AI["Local AI Layer — Ollama & Offline Deterministic Fallback"]

    CLI --> Core
    GUI --> Core
    Core --> AI
```

### Components
- **`src/JJ.RepoPack.Core/`**: Standalone C# engine library handling directory scanning, `.jjignore` filtering, symbol & route extraction, secret detection, token estimation, and Markdown export.
- **`src/JJ.RepoPack.Cli/`**: Terminal command-line tool (`jjx`) built with `Spectre.Console` for rich terminal diagnostics and headless CI/CD automation.
- **`src/JJ.RepoPack.Gui/`**: Cross-platform Avalonia UI desktop application featuring MVVM data binding, custom themes, stack badges, and 1-click clipboard preview.
- **`src/JJ.RepoPack.Tests/`**: Comprehensive automated xUnit test suite covering scanners, role classifiers, route extractors, symbol extractors, and AI providers.
- **`docs/`**: Detailed documentation manuals:
  - [Usage Guide (`docs/usage.md`)](docs/usage.md)
  - [Specialized AI Export Modes (`docs/export-modes.md`)](docs/export-modes.md)
  - [Technical Architecture (`docs/architecture.md`)](docs/architecture.md)

---

## 3. Command-Line Usage (`jjx`)

```bash
# Initialize project configuration (.jjignore and .jjpack.json)
~/.dotnet/dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- init .

# Scan repository and display detected stack, file count, and token estimation
~/.dotnet/dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- scan .

# Export full current repo state to Markdown
~/.dotnet/dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- export . --mode current-state --output CURRENT_REPO_STATE.md

# Export with token budget cap (8k, 32k, 128k, 300k, unlimited)
~/.dotnet/dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- export . --budget 128k --mode ai-context

# Export bug report context for LLM troubleshooting
~/.dotnet/dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- export . --mode bug-report --output BUG_REPORT.md

# Check system health and environment diagnostics
~/.dotnet/dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- doctor
```

---

## 4. Desktop GUI Usage

Launch the Avalonia UI application on your Linux desktop:

```bash
~/.dotnet/dotnet run --project src/JJ.RepoPack.Gui/JJ.RepoPack.Gui.csproj
```

### Key Features:
- **Asynchronous Folder Selection**: Browse or paste any project directory path.
- **Stack & Technology Detection**: Automatically detects ASP.NET Core, React, Next.js, Vue, FastAPI, Django, Rust, Go, and more.
- **Role Classification & Scoring**: Categorizes code into `Entry Point`, `Controller/Handler`, `Model/Schema`, `Service/Logic`, and assigns token budget priority scores.
- **Secret Protection**: Identifies and excludes API keys, tokens, and credentials automatically before export.
- **11 Specialized AI Modes**: Tailor your export for bug reports, refactoring, security audits, onboarding, or Swagger/API docs.
- **Instant Clipboard Export**: Preview your context pack in real-time and copy directly to your clipboard for instant pasting into ChatGPT, Claude, Gemini, or local Ollama.

---

## 5. Building & Testing

### Run Automated Unit Tests
```bash
~/.dotnet/dotnet test src/JJ.RepoPack.sln
```

### Build Entire Solution
```bash
~/.dotnet/dotnet build src/JJ.RepoPack.sln -c Release
```

---

## 6. License
MIT License. Created by JakiDustin & the JJ RepoPack Team.
