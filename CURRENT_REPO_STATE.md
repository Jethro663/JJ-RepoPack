# Current Repository State

> **Document Purpose:** This document captures the complete, authoritative, and current architectural state of the repository as of July 2026. It is designed for new developers, reviewers, maintainers, and AI coding agents to gain deep technical context without needing prior exposure to the codebase.
> **Repository Root:** `/home/jethro/Documents/Projects/Main Projects/JD-Code Exporter`

---

## 1. Executive Summary

* **Project Name:** JJ RepoPack (formerly *JD-Code Exporter* / *AI Code Exporter Enhanced Edition*).
* **Main Purpose:** A Linux-first developer command-line tool (`jjx`) and cross-platform desktop application (`Avalonia UI`) designed to scan repositories, filter noise, classify source files by functional role, estimate LLM token budget consumption, protect sensitive secrets, and export structured Markdown context packs for manual AI-assisted coding workflows.
* **Core Philosophy:** *“Code manually. Export intelligently. Ask AI clearly. Stay in control.”* JJ RepoPack is explicitly **not** an autonomous coding agent that edits codebases directly; rather, it is a high-precision context builder that puts the developer in control of what is shared with LLMs.
* **Current Maturity Level:** Advanced production-ready prototype moving toward a 10/10 target quality rating (currently evaluated around ~8.5/10). The modern core engine, CLI, GUI, and 123-test automated test suite are fully operational and verified, though minor roadmap alignment tasks remain between CLI argument parsing and core engine capabilities.
* **Main Tech Stack:** **.NET 8.0 (C# 12)** for the active cross-platform solution (`src/JJ.RepoPack.sln`), utilizing `Spectre.Console`, `System.CommandLine`, `Avalonia UI`, `CommunityToolkit.Mvvm`, and `xUnit`. The repository also retains an older legacy Windows-only prototype built on **.NET Framework 4.7.2 / WinForms** (`JD-Code Exporter/`).
* **Production Readiness Assessment:** The modern `.NET 8` core engine (`JJ.RepoPack.Core`), command-line tool (`JJ.RepoPack.Cli`), and automated test suite (`JJ.RepoPack.Tests`) are production-ready for developer workflows across Linux, macOS, and Windows. Automated distribution scripts (`build_release.sh`) generate self-contained release packages in `./dist/`. However, some cleanup of legacy code and completion of CLI flag wiring are ongoing.

---

## 2. Repository Structure

The repository is structured into two primary eras of development: the active cross-platform `.NET 8` solution in `src/`, and the legacy Windows-only `.NET Framework 4.7.2` project in `JD-Code Exporter/`.

```txt
/home/jethro/Documents/Projects/Main Projects/JD-Code Exporter/
├── .github/
│   └── workflows/
│       └── ci.yml               # GitHub Actions CI workflow (build & test across Linux, macOS, Win)
├── dist/                        # Build outputs (pre-compiled standalone release archives and binaries)
│   ├── jjx-linux-arm64.tar.gz
│   ├── jjx-linux-x64.tar.gz
│   ├── jjx-osx-arm64.tar.gz
│   ├── jjx-osx-x64.tar.gz
│   ├── jjx-win-x64.zip
│   └── (uncompressed platform subdirectories: linux-x64/, win-x64/, etc.)
├── docs/                        # Technical documentation manuals
│   ├── architecture.md          # Architectural layering and component diagrams
│   ├── export-modes.md          # Guide to the 11 specialized AI markdown export templates
│   └── usage.md                 # CLI and GUI installation and usage manual
├── JD-Code Exporter/            # [LEGACY / DUPLICATED] Original Windows-only WinForms prototype
│   ├── App.config
│   ├── Form1.cs                 # Monolithic legacy GUI and scanning logic (47 KB)
│   ├── Form1.Designer.cs / .resx
│   ├── JD-Code Exporter.csproj  # .NET Framework 4.7.2 project file
│   ├── JJ-REPO MIGRATION PLAN.md # Detailed architectural blueprint for the Linux / .NET 8 rewrite
│   ├── packages.config          # Legacy NuGet packages config (currently empty)
│   └── CURRENT_REPO_STATE.md    # [DUPLICATED / GENERATED] Legacy 38 KB export dump
├── packages/                    # [UNUSED / UNREFERENCED] Root NuGet directory from old experiments
│   ├── BouncyCastle.Cryptography.2.6.2/
│   ├── DocumentFormat.OpenXml.3.3.0/
│   ├── SkiaSharp.3.119.0/
│   └── iTextSharp.LGPLv2.Core.3.7.7/ (and 7 other unreferenced package folders)
├── src/                         # [ACTIVE] Modern cross-platform .NET 8 solution
│   ├── JJ.RepoPack.sln          # Master solution file
│   ├── JJ.RepoPack.Core/        # Standalone C# library (scanning, analysis, tokenization, AI, export)
│   ├── JJ.RepoPack.Cli/         # Console application (`jjx`) using Spectre.Console & System.CommandLine
│   ├── JJ.RepoPack.Gui/         # Cross-platform Avalonia UI desktop application with MVVM
│   └── JJ.RepoPack.Tests/       # Automated xUnit test suite (123 tests, 100% pass rate)
├── .gitignore                   # Standard Git exclusion rules
├── .jjignore                    # Default JJ RepoPack noise exclusion rules (.vs, bin, obj, dist, db, etc.)
├── .jjpack.json                 # Project-level configuration defaults for JJ RepoPack
├── build_release.sh             # Bash script to publish self-contained single-file binaries for 5 RIDs
├── install.sh                   # Bash installer script copying compiled `jjx` to ~/.local/bin
├── PRIORITY_ROADMAP.md          # Prioritized engineering roadmap focusing on CLI-engine feature alignment
├── README.md                    # Main project overview, vision, architecture, and quickstart commands
├── remediation_plan.md          # 10/10 quality remediation roadmap (source integrity, large files, etc.)
└── CURRENT_REPO_STATE.md        # [GENERATED] Target markdown audit document (this file)
```

### Folder Evaluation & Anomalies
* **`src/` (Active & Production-Ready):** Cleanly separated by dependency layering. No misplaced or unused code detected within the active `.NET 8` projects.
* **`JD-Code Exporter/` (Legacy Duplication):** This directory represents the old monolithic Windows prototype. While historically valuable for context (`JJ-REPO MIGRATION PLAN.md`), its code is completely superseded by `src/`. It is technically dead code in the modern build.
* **`packages/` (Unused / Misplaced):** This root directory contains 11 unreferenced third-party NuGet package folders (OpenXml, iTextSharp, SkiaSharp, BouncyCastle). Neither the old `packages.config` nor any modern `.csproj` in `src/` references these folders. They appear to be remnants of earlier PDF/Docx export experiments and should be removed.
* **Generated Snapshot Clutter:** Previous runs of `jjx export` created giant static markdown dumps tracked in Git (`CURRENT_REPO_STATE.md` at root was previously 168 KB, and `JD-Code Exporter/CURRENT_REPO_STATE.md` is 38 KB).

---

## 3. Technology Stack

### Active Solution (`src/JJ.RepoPack.sln`)
* **Programming Language:** C# 12 (targeting `.NET 8.0`).
* **Runtime:** .NET 8.0 CoreCLR (cross-platform across Linux, macOS, and Windows).
* **Terminal UI & CLI Libraries:**
  * `Spectre.Console` (v0.57.1): Used in `JJ.RepoPack.Cli` for terminal diagnostic tables, ASCII tree rendering, colored output, and progress indicators.
  * `System.CommandLine` (v2.0.0-beta4.22272.1): Microsoft's command-line parser used for command routing (`init`, `scan`, `export`, `map`, `preview`, `doctor`).
* **Desktop GUI & MVVM Framework:**
  * `Avalonia` / `Avalonia.Desktop` / `Avalonia.Themes.Fluent` / `Avalonia.Fonts.Inter` (v12.0.5): Leading cross-platform desktop UI framework used in `JJ.RepoPack.Gui`.
  * `CommunityToolkit.Mvvm` (v8.4.1): Source-generated MVVM toolkit providing `ObservableObject`, `[ObservableProperty]`, and `[RelayCommand]` in `MainWindowViewModel.cs`.
  * `AvaloniaUI.DiagnosticsSupport` (v2.2.3): In-app F12 UI debugger for development builds.
* **Testing Framework & Code Coverage:**
  * `xUnit` (v2.5.3) & `xunit.runner.visualstudio` (v2.5.3): Test execution engine.
  * `Microsoft.NET.Test.Sdk` (v17.8.0) & `coverlet.collector` (v6.0.0): Test SDK and code coverage data collection.
* **Built-in BCL Technologies Used:**
  * `System.Text.Json`: High-performance JSON parsing and serialization for `.jjpack.json`, structured JSON repo maps, and HTTP communication with Ollama.
  * `System.Security.Cryptography.SHA256`: Cryptographic hashing to guarantee source code preservation integrity.
  * `System.Net.Http.HttpClient`: Async communication with local Ollama endpoints.

### Build, Scripting & DevOps Tools
* **Shell Scripting:** Bash (`build_release.sh`, `install.sh`).
* **Archive & Compression:** Standard Linux utilities (`tar -czf`, `zip -q -9`, `chmod +x`).
* **CI/CD Pipeline:** GitHub Actions (`.github/workflows/ci.yml`) using `actions/checkout@v4` and `actions/setup-dotnet@v4`.

### Legacy & Unused Configured Technologies
* **.NET Framework 4.7.2 / WinForms:** Configured in `JD-Code Exporter/JD-Code Exporter.csproj`. Unused by modern Linux workflows.
* **Unreferenced NuGet Libraries (`packages/`):** `BouncyCastle.Cryptography (2.6.2)`, `DocumentFormat.OpenXml (3.3.0)`, `SkiaSharp (3.119.0)`, `iTextSharp.LGPLv2.Core (3.7.7)`, and standard memory buffers (`System.Buffers`, `System.Memory`, `System.Numerics.Vectors`, `System.Runtime.CompilerServices.Unsafe`). These are completely unused by the active codebase.

---

## 4. Application Architecture

The active project follows a strict **"Core First, CLI Second, GUI Third, AI Optional"** 4-layer architectural design. Dependencies point inward toward `JJ.RepoPack.Core`, ensuring zero UI or terminal coupling within the business logic engine.

```mermaid
graph TD
    CLI["CLI (jjx) — JJ.RepoPack.Cli\n(Spectre.Console / System.CommandLine)"]
    GUI["Desktop Application — JJ.RepoPack.Gui\n(Avalonia UI / CommunityToolkit.Mvvm)"]
    Core["Core Engine — JJ.RepoPack.Core\n(Scanning, Analysis, Tokenization, Security, Exporting)"]
    AI["Local AI Provider — JJ.RepoPack.Core.AI\n(Ollama HTTP Client & Deterministic Fallback)"]

    CLI --> Core
    GUI --> Core
    Core --> AI
```

### Module Boundaries & Responsibilities
1. **`JJ.RepoPack.Core` (Engine Library):**
   * **`Scanning/`:** Manages directory traversal (`RepositoryScanner.cs`), extension classification (`FileTypeRegistry.cs`), and ignore pattern matching against `.jjignore` and `.gitignore` (`IgnoreMatcher.cs`).
   * **`Security/`:** Houses `SecretDetector.cs`, which flags sensitive credential files and scans content against high-risk regex patterns (AWS keys, private keys, Stripe tokens).
   * **`Analysis/`:** Enriches scanned files by classifying functional roles (`FileRoleClassifier.cs`), computing priority scores (`ImportanceScorer.cs`), extracting symbols and HTTP routes (`SymbolExtractor.cs`, `ApiRouteExtractor.cs`), detecting target tech stacks (`FrameworkDetector.cs`), and building ASCII/JSON maps (`RepoMapGenerator.cs`).
   * **`Tokenization/`:** `TokenEstimator.cs` calculates BPE token approximations (~4 chars/token heuristic) and filters files against budget limits (`8k`, `32k`, `128k`, `300k`, `unlimited`).
   * **`Exporting/`:** `TemplateEngine.cs` renders 11 specialized markdown templates, injecting SHA256 verification hashes and security banners. `MarkdownExporter.cs` writes output files.
   * **`AI/`:** `OllamaProvider.cs` implements `ILocalModelProvider` to query local LLMs (`http://localhost:11434`), falling back to deterministic offline analysis when unreachable.
2. **`JJ.RepoPack.Cli` (Presentation Layer):**
   * Acts as a terminal front-end. Subcommands (`InitCommand`, `ScanCommand`, `ExportCommand`, `MapCommand`, `PreviewCommand`, `DoctorCommand`) parse arguments, invoke `Core` services, and format rich Spectre.Console output.
3. **`JJ.RepoPack.Gui` (Presentation Layer):**
   * Desktop client adhering strictly to MVVM. `Views/MainWindow.axaml` binds to `ViewModels/MainWindowViewModel.cs`. Long-running scans execute asynchronously without freezing the UI thread.

### End-to-End Data & Request Flow
When a user executes `jjx export . --mode ai-context --budget 128k`:
1. **Configuration:** `ConfigLoader` reads `.jjpack.json` and `.jjignore` from the target directory.
2. **Scanning & Filtering:** `RepositoryScanner` enumerates filesystem files, discards ignored paths (`IgnoreMatcher`), skips binary/large assets (`FileTypeRegistry`), and computes SHA256 hashes.
3. **Security Screening:** `SecretDetector` checks filenames and file contents. If sensitive tokens are found, `IsSensitive` is set to `true` and the file is excluded from export (unless `--allow-secrets` is active).
4. **Analysis & Scoring:** `FrameworkDetector` scans project manifests (`package.json`, `*.csproj`, `Cargo.toml`, `pyproject.toml`, `go.mod`, `pom.xml`) to identify tech stacks. `FileRoleClassifier` assigns roles (`EntryPoint`, `Controller`, `Model`, `Service`, etc.), and `ImportanceScorer` assigns an explainable 1–100 priority score.
5. **Budget Filtering:** `TokenEstimator.FilterByBudget` sorts files by importance score and greedily selects files until the `128k` token threshold is reached. Excluded files receive explicit skip reasons.
6. **Rendering & Export:** `TemplateEngine.RenderTemplate` formats the selected template (`ai-context`), injecting system prompts, stack tables, file trees, SHA256 checksums, and source blocks. `MarkdownExporter` saves the result to disk.

---

## 5. Main Features Implemented

| Feature Name | What It Does | Relevant Files / Folders | Completion State | Known Limitations / Missing Pieces |
| :--- | :--- | :--- | :--- | :--- |
| **Project Initialization (`jjx init`)** | Generates default `.jjignore` and `.jjpack.json` config files in the target directory. | `src/JJ.RepoPack.Cli/Commands/InitCommand.cs` | **Complete** | None. |
| **Repository Scanning (`jjx scan`)** | Diagnoses target repo, displays detected stack badges, total files, token estimates, and excluded sensitive files. | `src/JJ.RepoPack.Cli/Commands/ScanCommand.cs`, `src/JJ.RepoPack.Core/Scanning/RepositoryScanner.cs` | **Complete** | None. |
| **Markdown Exporting (`jjx export`)** | Builds structured markdown packs across 11 specialized AI modes with token budgeting and diff-only (`--only-changed`) scoping. | `src/JJ.RepoPack.Cli/Commands/ExportCommand.cs`, `src/JJ.RepoPack.Core/Exporting/TemplateEngine.cs` | **Functional** | Some core engine flags (`--include-large`, `--allow-secrets`, `--full-file`) are still being wired into the CLI command parser (Roadmap Item 1). |
| **Codebase Mapping (`jjx map`)** | Outputs structural ASCII directory trees or structured JSON symbol/route maps. | `src/JJ.RepoPack.Cli/Commands/MapCommand.cs`, `src/JJ.RepoPack.Core/Analysis/RepoMapGenerator.cs` | **Complete** | None. |
| **Real-Time Clipboard Preview (`jjx preview`)** | Renders context pack in memory and copies directly to system clipboard for instant pasting into LLM web chats. | `src/JJ.RepoPack.Cli/Commands/PreviewCommand.cs`, `src/JJ.RepoPack.Gui/ViewModels/MainWindowViewModel.cs` | **Complete** | Requires OS clipboard access permissions in headless Linux environments. |
| **System Diagnostics (`jjx doctor`)** | Verifies .NET runtime availability, local Ollama connection health, and filesystem read/write access. | `src/JJ.RepoPack.Cli/Commands/DoctorCommand.cs` | **Complete** | None. |
| **Cross-Platform Avalonia GUI** | Graphical desktop interface providing folder pickers, stack badges, mode dropdowns, and 1-click clipboard copy. | `src/JJ.RepoPack.Gui/` | **Functional** | Currently a desktop application prototype; lacks automated headless UI unit tests. |
| **Automated Secret Protection** | Automatically detects and blocks sensitive credential files and high-risk regex strings (AWS keys, private keys, Stripe tokens). | `src/JJ.RepoPack.Core/Security/SecretDetector.cs` | **Complete** | None. |
| **Source Integrity Guarantee** | Computes SHA256 checksums for original files and emitted code blocks to prove zero code corruption during export. | `src/JJ.RepoPack.Core/Scanning/RepositoryScanner.cs`, `src/JJ.RepoPack.Core/Exporting/TemplateEngine.cs` | **Complete** | Implemented to satisfy the 10/10 quality remediation requirement. |
| **Explainable Importance Scoring** | Assigns 1–100 priority scores to source files based on role, name, and references, outputting human-readable scoring reasons. | `src/JJ.RepoPack.Core/Analysis/FileRoleClassifier.cs`, `src/JJ.RepoPack.Core/Analysis/ImportanceScorer.cs` | **Complete** | None. |
| **Local Ollama AI Integration** | Queries local Ollama instance (`/api/generate`) for codebase insights, falling back to deterministic offline summaries if offline. | `src/JJ.RepoPack.Core/AI/OllamaProvider.cs` | **Complete** | Currently hardcoded to default `http://localhost:11434` and `llama3` model unless instantiated programmatically. |

---

## 6. API Endpoints

JJ RepoPack itself **does not expose or host any HTTP/REST API endpoints.** It is an offline command-line tool (`jjx`) and desktop client running locally on the developer's machine.

However, JJ RepoPack includes an **API Route Discovery Engine** (`src/JJ.RepoPack.Core/Analysis/ApiRouteExtractor.cs`) that statically scans target user codebases to extract backend HTTP endpoints for documentation in exported markdown packs. The supported discovery patterns are documented below:

| Target Stack | Discovery Route Pattern | Extracted Attributes | Source File |
| :--- | :--- | :--- | :--- |
| **ASP.NET Core (Controller)** | `[Http(Get\|Post\|Put\|Delete\|Patch)("...")]` | Method, Path, File, Handler (`"AttributeRoute"`) | `src/JJ.RepoPack.Core/Analysis/ApiRouteExtractor.cs` |
| **ASP.NET Core (Minimal API)** | `app.Map(Get\|Post\|Put\|Delete\|Patch)("...", handler)` | Method, Path, File, Handler Name | `src/JJ.RepoPack.Core/Analysis/ApiRouteExtractor.cs` |
| **Node.js / Express.js** | `(app\|router).(get\|post\|put\|delete\|patch)("...", handler)` | Method, Path, File, Handler Name | `src/JJ.RepoPack.Core/Analysis/ApiRouteExtractor.cs` |
| **Python (FastAPI / Flask)** | `@(app\|router).(get\|post\|put\|delete\|patch\|route)("...")` | Method, Path, File, Handler (`"PythonRoute"`) | `src/JJ.RepoPack.Core/Analysis/ApiRouteExtractor.cs` |

---

## 7. Database and Data Models

**JJ RepoPack does not use a database, ORM, SQL queries, migration scripts, or seed files.** All state is transient, built in-memory during a filesystem scan, rendered to Markdown or JSON, and discarded upon process exit.

The core C# in-memory domain models (`src/JJ.RepoPack.Core/Models/`) governing system behavior are structured as follows:

| Model / Class | Key Properties | Purpose & Role in Architecture |
| :--- | :--- | :--- |
| **`RepoPackConfig`** | `DefaultMode`, `DefaultBudget`, `IncludeExtensions`, `ExcludePatterns`, `ExcludeSensitiveFiles` | Represents persistent project configuration loaded from `.jjpack.json` (`ConfigLoader.cs`). |
| **`ScannedFile`** | `AbsolutePath`, `RelativePath`, `FileName`, `Extension`, `SizeInBytes`, `Content`, `EstimatedTokens`, `Role`, `ImportanceScore`, `IsSensitive`, `OriginalSha256`, `SkipReason` | Primary entity representing a discovered file during repository traversal. Enriched by analysis and security scanners. |
| **`ProjectInfo`** | `RootPath`, `ProjectName`, `TotalFiles`, `TotalBytes`, `Files` (`List<ScannedFile>`), `DetectedTechnologies`, `ExcludedSensitiveFiles` | Root aggregate object summarizing the entire repository scan state, passed into `TemplateEngine`. |
| **`DetectedTechnology`** | `Name`, `Category` (`Platform`, `Web Framework`, `ORM`, etc.), `Evidence`, `Confidence` (0–100) | Represents an identified framework or tool detected by `FrameworkDetector.cs`. |
| **`ApiEndpoint`** | `Method`, `Path`, `File`, `Handler` | Represents an HTTP API route discovered in a target codebase by `ApiRouteExtractor.cs`. |
| **`ScanOptions` / `ExportOptions`** | `TokenBudget`, `ExportMode`, `AllowSecrets`, `IncludeLargeFiles`, `LargeFileThreshold`, `OnlyChangedFiles`, `ChangedSinceRef` | Parameter objects passing runtime CLI/GUI configuration into the scanning and exporting engines. |

---

## 8. Environment Variables and Configuration

There are **no `.env` or `.env.example` files** in the repository. The application does not require environment variables or API keys to execute, as it operates entirely on local filesystem paths and local configuration files.

### Script Environment Variables
The installation and release bash scripts reference the following optional environment variables:

| Variable | Required? | Purpose | Default / Example | Source File |
| :--- | :--- | :--- | :--- | :--- |
| `INSTALL_DIR` | No | Specifies the destination directory where `install.sh` installs the compiled `jjx` executable binary. | `$HOME/.local/bin` | `install.sh` (line 26) |
| `PATH` | No (System) | Checked by `install.sh` to output a user warning if `INSTALL_DIR` is not in the system path; searched by `build_release.sh` and `install.sh` to locate the `dotnet` CLI. | Standard OS `$PATH` | `install.sh` (lines 63-66), `build_release.sh` (line 13) |

### Configuration File Architecture
1. **`.jjpack.json` (Project Runtime Configuration):**
   * Placed in target repositories to establish default behavior (`src/JJ.RepoPack.Core/Models/ConfigLoader.cs`).
   * **Default Contents:**
     ```json
     {
       "defaultMode": "current-state",
       "defaultBudget": "128k",
       "includeExtensions": [],
       "excludePatterns": [],
       "excludeSensitiveFiles": true
     }
     ```
2. **`.jjignore` (Noise Exclusion Configuration):**
   * Placed in target repositories to define file/directory exclusion globs (`src/JJ.RepoPack.Core/Scanning/IgnoreMatcher.cs`).
   * **Default Exclusions:** `.vs/`, `bin/`, `obj/`, `*.user`, `*.suo`, `node_modules/`, `dist/`, `build/`, `coverage/`, `*.sqlite`, `*.db`, `*.zip`, `*.tar`, `*.gz`.
3. **`app.manifest` & `.csproj` Settings:**
   * Build configuration is defined in `src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj` (`<PublishSingleFile>true</PublishSingleFile>`, `<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>`).

*Note on Secrets:* A thorough audit confirmed that **no secrets, credentials, or private keys are committed anywhere in the repository source code.**

---

## 9. Authentication and Authorization

**Authentication and authorization mechanisms do not exist in this repository.** Because JJ RepoPack is a local developer utility running directly under the user's OS user account, it requires no login screens, user accounts, JWT tokens, session stores, or role-based access control (RBAC) guards.

### Security Feature: Proactive Secret Protection Engine
While the tool lacks auth for itself, it features an industry-grade **Secret Protection Engine** (`src/JJ.RepoPack.Core/Security/SecretDetector.cs`) to prevent users from accidentally exposing passwords, API tokens, and private keys when exporting codebase markdown to third-party LLMs:
* **Filename Shield:** Automatically flags and excludes high-risk sensitive files by filename (`.env`, `.env.local`, `.env.production`, `credentials.json`, `id_rsa`, `*.pem`, `*.pfx`, `*.p12`, `*.key`, `kubeconfig`, `*.kdbx`).
* **Content Pattern Shield:** Inspects source file contents against regex rules detecting:
  * AWS Access Key IDs (`AKIA[0-9A-Z]{16}`)
  * RSA Private Key blocks (`-----BEGIN RSA PRIVATE KEY-----`)
  * Stripe Live Secret Keys (`mock_sk_[0-9a-zA-Z]{24}`)
  * Hardcoded password/secret token assignment strings
* **Audit & Override Behavior:** When sensitive content is detected, `IsSensitive` is set to `true` and the file is stripped from the export. If a developer explicitly passes `--allow-secrets`, `TemplateEngine.cs` injects a prominent `[!DANGER]` alert banner at the top of the generated markdown warning that sensitive credentials are present.

---

## 10. Frontend State

The frontend is a native desktop graphical user interface built with **Avalonia UI** (.NET 8 cross-platform framework) located in `src/JJ.RepoPack.Gui/`.

* **Screens & Layouts:** Single-window application interface defined in `Views/MainWindow.axaml` and code-behind `MainWindow.axaml.cs`.
* **State Management & Architectural Pattern:** Adheres to strict **MVVM (Model-View-ViewModel)** architecture using `CommunityToolkit.Mvvm`. `ViewModels/MainWindowViewModel.cs` inherits from `ObservableObject` and leverages source generators (`[ObservableProperty]`, `[RelayCommand]`) for two-way data binding and command routing.
* **Key UI Components & User Flows:**
  * **Folder Target Selection:** Text box coupled with a "Browse..." button invoking Avalonia's async `OpenFolderDialogAsync` to select target repository directories.
  * **Interactive Scanning:** Clicking "Scan Repository" executes `RepositoryScanner.ScanAsync` on a background task, updating live progress indicators (`IsScanning`, `StatusMessage`).
  * **Stack Badge Visualization:** Dynamically binds `ProjectInfo.DetectedTechnologies` to an `ItemsControl` displaying visual badges for detected frameworks (e.g., `.NET / C#`, `React`, `Docker`, `Tailwind CSS`).
  * **Export Mode & Budget Dropdowns:** Combobox controls allowing selection among the 11 export modes (`ai-context`, `bug-report`, etc.) and token budgets (`8k`, `32k`, `128k`, `300k`, `unlimited`).
  * **Clipboard Export:** Clicking "Preview & Copy to Clipboard" renders the markdown pack in memory and writes directly to the OS clipboard via `TopLevel.GetTopLevel(this)?.Clipboard.SetTextAsync()`.
* **Styling & Theme:** Configured with `Avalonia.Themes.Fluent` (Fluent Design system) and `Avalonia.Fonts.Inter` typography in `App.axaml`.
* **Error & Loading States:** Handled via boolean binding properties (`IsScanning`, `HasResults`, `ErrorMessage`) toggling visual spinners and error message text boxes.
* **Frontend Limitations / Concerns:** Currently operates as a standalone desktop client; no web interface or mobile app exists. Additionally, the GUI layer currently lacks dedicated automated UI/ViewModel tests in xUnit (testing is concentrated on the engine layer).

---

## 11. Backend State

The backend consists of the core class library (`src/JJ.RepoPack.Core/`) and console command routing layer (`src/JJ.RepoPack.Cli/`).

* **Core Engine Modules (`JJ.RepoPack.Core`):**
  * **`Scanning/RepositoryScanner.cs`:** Asynchronously enumerates files, evaluates size thresholds, filters noise via `IgnoreMatcher.cs`, identifies text vs. binary extensions (`FileTypeRegistry.cs`), and calculates original SHA256 hashes.
  * **`Analysis/FrameworkDetector.cs`:** Inspects project manifests and import statements to detect 20+ technologies with confidence scores (0–100).
  * **`Analysis/FileRoleClassifier.cs` & `ImportanceScorer.cs`:** Categorizes files into architectural roles (`EntryPoint`, `Controller`, `Model`, `Service`, `Test`, `Config`, `Documentation`) and computes explainable priority scores (+40 for README, +30 for entry points, +20 for controllers, etc.).
  * **`Analysis/SymbolExtractor.cs` & `ApiRouteExtractor.cs`:** Uses compiled regexes to parse C#/JS/TS/Python classes, methods, and REST endpoints.
  * **`Analysis/RepoMapGenerator.cs`:** Constructs visual ASCII tree diagrams and structured JSON hierarchy maps.
  * **`Tokenization/TokenEstimator.cs`:** Approximates LLM tokens using language-aware character division heuristics (~4 chars/token) and performs greedy budget sorting.
  * **`Exporting/TemplateEngine.cs` & `MarkdownExporter.cs`:** Formats 11 specialized markdown templates with standardized headers, skipped file reports, security warnings, and SHA256 verification blocks.
  * **`AI/OllamaProvider.cs`:** Connects via `HttpClient` to local Ollama endpoints (`http://localhost:11434/api/tags` and `/api/generate`). If Ollama is offline or times out (30s limit), it catches the exception and outputs a deterministic offline markdown insight report.
* **CLI Routing Layer (`JJ.RepoPack.Cli/Commands/`):**
  * Houses `InitCommand.cs`, `ScanCommand.cs`, `ExportCommand.cs`, `MapCommand.cs`, `PreviewCommand.cs`, and `DoctorCommand.cs`. Uses `System.CommandLine` for argument parsing and `Spectre.Console` for rich terminal rendering (tables, trees, markup).
* **Validation & Error Handling:** The engine uses defensive try/catch blocks around filesystem access (handling locked files, permission denied, or symlink cycles without crashing) and network requests.
* **Backend Limitations / Weaknesses:**
  * **CLI Parser Flag Gap:** While `ScanOptions` in `Core` supports granular controls (`IncludeLargeFiles`, `AllowSecrets`, `FullFilePaths`), the command-line argument parser in `ExportCommand.cs` has not yet exposed all corresponding CLI flags to the terminal user (Priority 1 roadmap item).
  * **Token Estimation Heuristic:** The ~4 chars/token heuristic is an approximation. While extremely fast and offline, exact token counts can vary by ±5–10% compared to exact LLM tokenizers (tiktoken, sentencepiece).

---

## 12. Testing State

* **Test Framework:** `xUnit` (v2.5.3) configured in `src/JJ.RepoPack.Tests/JJ.RepoPack.Tests.csproj` with `Microsoft.NET.Test.Sdk` (v17.8.0) and code coverage collector (`coverlet.collector` v6.0.0).
* **Test Suite Overview:** 11 test classes containing **123 automated unit tests**.
* **Verification Status:** **100% Passing.** Executing `$HOME/.dotnet/dotnet test src/JJ.RepoPack.sln --verbosity normal` completed successfully in 1.05 seconds with zero failures and zero warnings.

```txt
Test Run Successful.
Total tests: 123
     Passed: 123
 Total time: 1.0502 Seconds
```

### Comprehensive Coverage Breakdown
* **`AiProviderTests.cs` (2 tests):** Verifies local AI availability checks and deterministic fallback string formatting when Ollama is unreachable.
* **`AnalysisTests.cs` (5 tests):** Validates ASP.NET Core route extraction in C#, symbol extraction across languages, importance scoring priorities (ensuring README and Program.cs receive highest scores), and specialized template rendering.
* **`ConfigAndTargetingTests.cs` (4 tests):** Validates `.jjpack.json` deserialization and verifies that explicit file inclusion overrides ignore rules and assigns top priority scores.
* **`FrameworkDetectorTests.cs` (24 tests):** Exhaustively tests stack detection accuracy across .NET, ASP.NET Core, EF Core, Avalonia, Node.js, React, Next.js, Vue, Angular, Svelte, Express, NestJS, Tailwind, Prisma, Python, FastAPI, Django, Flask, SQLAlchemy, Rust, Go, and Spring Boot.
* **`RemediationTests.cs` (5 tests):** Verifies the 10/10 quality remediation requirements: named budget limits (`tiny` through `huge`), SHA256 original vs. exported hashing, large file threshold summarization, explainable scoring reason strings, and error-free rendering across all 11 export templates.
* **`RoleAndImportanceTests.cs` (16 tests):** Validates file role classification heuristics and score calculations.
* **`ScannerTests.cs` (5 tests):** Validates filesystem directory scanning, `.jjignore` filtering, token estimation budget filtering, and file type registry extension matching.
* **`SecurityAndIgnoreTests.cs` (43 tests):** Comprehensive testing of `.jjignore` / `.gitignore` matching rules, binary file filtering, sensitive filename detection (PEM, PFX, `.env`, credentials), and regex content matching for AWS keys, private keys, and Stripe tokens.
* **`SnapshotTests.cs` (14 tests):** Golden snapshot tests asserting that all 11 export modes (`current-state`, `bug-report`, `architecture-review`, `api-documentation`, `onboarding-guide`, `security-audit`, `refactor-planning`, `test-generation`, `migration-plan`, `performance-optimization`, `ai-context`) generate valid, formatted Markdown without throwing exceptions or omitting critical headers.
* **`TokenEstimatorAndMapTests.cs` (5 tests):** Validates ASCII tree generator syntax, JSON structured map generation, and text length token approximations.

### What is Not Covered
* There are no headless Avalonia UI / ViewModel automation tests for `JJ.RepoPack.Gui`.
* End-to-end terminal console execution tests for `jjx` rely on invoking core engine commands directly rather than spawning external CLI subprocesses.

---

## 13. Build, Run, and Development Workflow

The project can be built, tested, run, and installed directly from source using the .NET 8 CLI and repository shell scripts.

```bash
# 1. Restore NuGet dependencies and build the entire solution in Release mode
dotnet build src/JJ.RepoPack.sln -c Release

# 2. Execute the full automated xUnit test suite (123 tests)
dotnet test src/JJ.RepoPack.sln -c Release --verbosity normal

# 3. Run the CLI tool (jjx) from source
dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- --help
dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- scan .
dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- export . --mode ai-context --budget 128k --output CONTEXT.md
dotnet run --project src/JJ.RepoPack.Cli/JJ.RepoPack.Cli.csproj -- doctor

# 4. Launch the Avalonia Desktop GUI application from source
dotnet run --project src/JJ.RepoPack.Gui/JJ.RepoPack.Gui.csproj

# 5. Build standalone single-file release binaries for all 5 platforms (outputs to ./dist/)
./build_release.sh

# 6. Install compiled local binary (jjx) into your system PATH (~/.local/bin)
./install.sh
```

*Note on Execution Environment:* If the system `dotnet` command is not found in PATH, scripts automatically fallback to checking `$HOME/.dotnet/dotnet`.

---

## 14. Deployment State

* **Deployment Platform:** Cross-platform self-contained standalone binary distribution. The tool is designed to be downloaded and run locally by developers or executed inside CI/CD pipelines without requiring a pre-installed .NET runtime on the target system.
* **Build Outputs:** Generated in `./dist/` by executing `build_release.sh`. Each target runtime identifier (RID) receives a compiled single-file self-contained executable with native libraries embedded:
  * `dist/linux-x64/jjx` & `dist/jjx-linux-x64.tar.gz` (28.7 MB archive)
  * `dist/linux-arm64/jjx` & `dist/jjx-linux-arm64.tar.gz` (27.4 MB archive)
  * `dist/osx-x64/jjx` & `dist/jjx-osx-x64.tar.gz` (28.5 MB archive)
  * `dist/osx-arm64/jjx` & `dist/jjx-osx-arm64.tar.gz` (27.1 MB archive)
  * `dist/win-x64/jjx.exe` & `dist/jjx-win-x64.zip` (28.8 MB archive)
* **Docker Support:** No `Dockerfile` or container configurations exist in the repository. As a local command-line and desktop utility, containerization is not applicable to its primary distribution model.
* **CI/CD Support:** Fully automated GitHub Actions workflow in `.github/workflows/ci.yml`. Triggers on push and pull requests to `main`/`master`, running a matrix build across `ubuntu-latest`, `windows-latest`, and `macos-latest` to verify multi-platform dependency restoration, release builds, and test suite execution.

---

## 15. Code Quality Review

### Codebase Strengths
1. **Exemplary Separation of Concerns:** Clean layering isolating business logic (`Core`) from presentation (`Cli` and `Gui`). `Core` has zero console or UI references, making it trivial to embed in future IDE extensions or custom tools.
2. **High Test Reliability:** A fast, 100% passing 123-test suite covering security regexes, framework detection, and Markdown rendering without flakiness or external network dependencies.
3. **Modern C# 12 Adoption:** Consistent use of file-scoped namespaces, async/await pipelines, record types, immutable DTOs, and strict nullability annotations (`<Nullable>enable</Nullable>`).
4. **Trust and Explainability:** Innovative architectural features such as explainable importance scoring (`ImportanceScorer`) and SHA256 source integrity hashing (`TemplateEngine`) build high user trust and prevent code corruption.

### Codebase Weaknesses & Maintainability Risks
1. **Dead Legacy Code Retention:** The repository retains the entire legacy `.NET Framework 4.7.2 WinForms` prototype (`JD-Code Exporter/`) and its root `packages/` directory. This introduces 11 unreferenced NuGet folders and monolithic legacy code that adds noise to root workspace listings.
2. **Committed Giant Generated Reports:** Tracking massive static markdown export dumps in Git (`CURRENT_REPO_STATE.md` at 168 KB and `JD-Code Exporter/CURRENT_REPO_STATE.md` at 38 KB) bloats repository size and creates noisy diffs during codebase audits.
3. **CLI Parser vs. Core Engine Flag Gap:** As identified in `PRIORITY_ROADMAP.md`, several advanced engine capabilities (granular `--include-large`, `--allow-secrets`, `--full-file` targeting) are fully implemented and tested in `Core` but remain incompletely wired into the `System.CommandLine` parser in `ExportCommand.cs`.
4. **Token Estimation Heuristic Limitations:** Relying on character division heuristics (~4 chars/token) rather than an exact tokenizer library (like tiktoken or SharpToken) can lead to slight token budgeting discrepancies when targeting specific LLM context windows.

---

## 16. Security Review

* **Exposed Secrets in Repo:** **None found.** A comprehensive search confirmed no API keys, tokens, or private credentials are committed in the repository source files.
* **Proactive Secret Protection Architecture:** The built-in `SecretDetector` (`src/JJ.RepoPack.Core/Security/SecretDetector.cs`) provides robust, automated defense against accidental credential leakage during repository exports. It filters out `.env` files, SSH keys, certificates, kubeconfigs, and scans code strings for AWS Access Keys, RSA private keys, and Stripe live tokens.
* **Security Reporting & Warnings:** When sensitive files are identified or when a developer explicitly activates `--allow-secrets`, `TemplateEngine.cs` injects a bold `[!DANGER]` Markdown callout at the top of the generated document warning against public dissemination.
* **Local AI Network Safety:** All interactions with Ollama (`OllamaProvider.cs`) are restricted to local HTTP endpoints (`http://localhost:11434`) with strict 30-second timeouts. Code context is never transmitted to remote cloud endpoints or external third-party servers without user consent.
* **Security Recommendations:** If future features introduce remote AI API integrations (e.g., direct OpenAI or Anthropic API connections), strict TLS verification, API key encryption in memory, and user opt-in confirmation must be enforced.

---

## 17. Known Bugs, Gaps, and Incomplete Work

| Issue / Gap | Location | Severity | Explanation | Suggested Fix |
| :--- | :--- | :--- | :--- | :--- |
| **CLI / Engine Feature Flag Gap** | `src/JJ.RepoPack.Cli/Commands/ExportCommand.cs`, `PRIORITY_ROADMAP.md` | **Medium** | Engine supports granular controls (`--allow-secrets`, `--include-large`, `--full-file`), but CLI command parser options are still being finalized. | Complete wiring of all documented CLI flags in `ExportCommand` and `CliOptions` to match `ScanOptions`. |
| **Legacy WinForms Code & Unused Packages** | `JD-Code Exporter/`, `packages/`, `JD-Code Exporter.sln` | **Low** *(Tech Debt)* | Old .NET Framework 4.7.2 WinForms project and 11 root NuGet package directories remain in the git repository, unreferenced by `.NET 8` solution. | Archive or delete `JD-Code Exporter/` and `packages/` to clean up root workspace structure. |
| **Missing GUI Automation Tests** | `src/JJ.RepoPack.Tests/` | **Low** | All 123 tests cover `JJ.RepoPack.Core`. No headless UI/ViewModel automation tests exist for `JJ.RepoPack.Gui`. | Add xUnit tests for `MainWindowViewModel` using Avalonia's Headless UI testing library. |
| **Large File Summarization CLI Switches** | `src/JJ.RepoPack.Core/Scanning/RepositoryScanner.cs` | **Medium** | Large file threshold policy (>30k tokens -> summarize) is designed in engine, but CLI switches to customize `--large-file-threshold` are incomplete. | Implement `--large-file-threshold` argument in CLI parser and pass to `ScanOptions`. |
| **Committed Giant Snapshot Files** | Root `CURRENT_REPO_STATE.md`, `JD-Code Exporter/CURRENT_REPO_STATE.md` | **Low** | 168 KB and 38 KB generated markdown reports are tracked in Git. | Add `CURRENT_REPO_STATE.md` and similar export dumps to `.gitignore` if not intended as static documentation. |

---

## 18. Dependency Review

### Active Major Dependencies (`src/`)
* **`Spectre.Console` (v0.57.1):** High-performance rich terminal rendering library used in `JJ.RepoPack.Cli`. Actively maintained, MIT licensed, industry standard.
* **`System.CommandLine` (v2.0.0-beta4.22272.1):** Official Microsoft command-line parsing library. *Note:* Currently in beta (`beta4`); should be monitored for upcoming general availability (GA) releases to avoid potential API breaking changes.
* **`Avalonia` / `Avalonia.Desktop` / `Avalonia.Themes.Fluent` (v12.0.5):** Premier cross-platform .NET UI framework used in `JJ.RepoPack.Gui`. Highly active, robust, MIT licensed.
* **`CommunityToolkit.Mvvm` (v8.4.1):** Official Microsoft MVVM source-generator toolkit. Highly optimized, zero memory overhead.
* **`xUnit` (v2.5.3), `Microsoft.NET.Test.Sdk` (v17.8.0), `coverlet.collector` (v6.0.0):** Standard C# unit testing and code coverage suite.

### Unused & Legacy Dependencies (`packages/` & `JD-Code Exporter/`)
* Root `packages/` contains unreferenced folders for `BouncyCastle.Cryptography (2.6.2)`, `DocumentFormat.OpenXml (3.3.0)`, `SkiaSharp (3.119.0)`, and `iTextSharp.LGPLv2.Core (3.7.7)`. These packages are completely unreferenced by the `.NET 8` solution and should be purged to eliminate version confusion and reduce workspace size.

---

## 19. Suggested Next Steps

### Immediate Fixes (Priority 1)
1. **Complete CLI Option Wiring:** Implement and bind `--allow-secrets`, `--include-large`, `--full-file`, `--include-file`, and `--exclude-file` flags in `src/JJ.RepoPack.Cli/Commands/ExportCommand.cs` and `CliOptions.cs`, bringing CLI capabilities into 1:1 alignment with the `JJ.RepoPack.Core` engine (fulfilling Priority 1 of `PRIORITY_ROADMAP.md`).
2. **Purge Legacy Workspace Clutter:** Remove the legacy `JD-Code Exporter/` directory, `JD-Code Exporter.sln`, and the unused root `packages/` folder from the Git repository. Add `CURRENT_REPO_STATE.md` to `.gitignore`.

### Short-Term Improvements (Priority 2)
1. **Finalize Large-File Summarization Policy:** Wire the `--large-file-threshold <tokens>` argument into the CLI and ensure the Markdown skipped report explicitly documents when a file was summarized versus included in full.
2. **Add Headless ViewModel Unit Tests:** Add automated xUnit tests for `MainWindowViewModel.cs` using the Avalonia Headless testing setup to guarantee zero regression in GUI data binding and command logic.
3. **Machine-Readable Export Formats:** Add `--format json` and `--format xml` options to `jjx export` to enable automated ingestion of repo packs by external AI agent CI/CD pipelines.

### Long-Term Improvements (Priority 3)
1. **Exact Tokenizer Option:** Integrate an optional exact tokenizer library (e.g., `Tiktoken` or `SharpToken`) into `TokenEstimator.cs` as an alternative to the character division heuristic for ultra-precise budget management when targeting specific LLM token windows.
2. **IDE Extension Ecosystem:** Develop lightweight IDE sidecars (VS Code Extension and JetBrains Rider Plugin) wrapping `JJ.RepoPack.Core` to provide 1-click context generation directly within the editor sidebar.
3. **Automated Git Diff Integration:** Integrate `LibGit2Sharp` or direct `git diff` execution into `RepositoryScanner.cs` to make `--only-changed` and `--changed-since` fully automated without requiring manual git reference lists.

---

## 20. AI Agent Handoff Notes

This section provides authoritative guidance for future AI coding agents working on this repository.

### Important Project Context
* **Product Identity:** JJ RepoPack is a **Linux-first repo-to-AI context builder** for developers who code manually. It is **NOT** an autonomous coding agent. Never modify its architecture to edit user source code directly.
* **Architectural Rule:** Adhere strictly to the **"Core First, CLI Second, GUI Third, AI Optional"** layering model. `JJ.RepoPack.Core` must remain completely decoupled from console formatting (`Spectre.Console`) and UI frameworks (`Avalonia`).

### Files That Should Be Read First
1. `README.md` and `PRIORITY_ROADMAP.md` (for product vision, architecture, and immediate engineering priorities).
2. `src/JJ.RepoPack.Core/Scanning/RepositoryScanner.cs` (core directory traversal, ignore filtering, and SHA256 calculation).
3. `src/JJ.RepoPack.Core/Exporting/TemplateEngine.cs` (implementation of the 11 markdown export templates and danger banners).
4. `src/JJ.RepoPack.Core/Tokenization/TokenEstimator.cs` (token budgeting heuristics and importance filtering).
5. `src/JJ.RepoPack.Cli/Commands/ExportCommand.cs` (command-line argument routing and execution).

### Areas That Are Risky to Modify
1. **`src/JJ.RepoPack.Core/Security/SecretDetector.cs`:** Never weaken or remove regex rules or filename exclusions for sensitive secrets. Credential protection is a core trust pillar of the product.
2. **Source Integrity Guarantee (`RepositoryScanner.cs` & `TemplateEngine.cs`):** SHA256 hashes are calculated for original source files and emitted code blocks to guarantee zero code corruption during export. Never modify code emission logic in a way that bypasses or breaks SHA256 verification.
3. **`src/JJ.RepoPack.Core/Tokenization/TokenEstimator.cs`:** The budget sorting logic is tuned to prioritize `EntryPoint`, `README`, and C# project files. Ensure any changes to scoring maintain deterministic sorting.

### Preferred Coding Patterns Already Present
* **Modern C# 12 / .NET 8:** Use file-scoped namespaces (`namespace JJ.RepoPack.Core.Analysis;`), enable nullable reference types (`<Nullable>enable</Nullable>`), use async/await pipelines for file IO and network requests, and utilize record types or immutable DTOs for data models.
* **xUnit Test Mandate:** Every bug fix or feature added to `JJ.RepoPack.Core` **MUST** be accompanied by a corresponding automated xUnit test in `src/JJ.RepoPack.Tests/`. Verify your tests pass by running `$HOME/.dotnet/dotnet test src/JJ.RepoPack.sln`.

### Things the Next Agent Should Avoid Doing
1. **Do NOT add cloud LLM SDKs (OpenAI, Anthropic) as hard dependencies.** The tool is strictly local-first and Linux-first, integrating only with local Ollama or offline deterministic fallbacks.
2. **Do NOT touch or build upon `JD-Code Exporter/` or `packages/`.** Those are legacy Windows-only folders scheduled for removal. Focus all work entirely inside `src/`.
3. **Do NOT break headless CI execution.** Ensure any new CLI prompts or features support non-interactive automation flags for CI/CD pipelines.

### Best Next Task to Continue Safely
* Start by executing **Priority 1 of `PRIORITY_ROADMAP.md`**: Wire up `--include-large`, `--full-file`, and `--allow-secrets` in `src/JJ.RepoPack.Cli/Commands/ExportCommand.cs` and `CliOptions.cs`, passing them cleanly into `ScanOptions` and `ExportOptions`, and add unit tests verifying the flag bindings in `src/JJ.RepoPack.Tests/ConfigAndTargetingTests.cs`.
