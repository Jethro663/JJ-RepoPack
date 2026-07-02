# JD-Code Exporter — Repository Context Export

> **Export Mode:** current-state  
> **Generated:** 2026-07-02 14:49:50 UTC  
> **Files Included:** 25 / 25 (0 skipped due to token budget)  
> **Estimated Tokens:** 40,362 (Budget: 128k)

---

## 1. Project Overview & Detected Stack

*No specific frameworks detected; standard source codebase.*

---

## 2. File Manifest

| File | Role | Lines | Tokens | Importance |
| --- | --- | --- | --- | --- |
| `.jjpack.json` | Unknown | 7 | 37 | 50 |
| `JD-Code Exporter/CURRENT_REPO_STATE.md` | Unknown | 618 | 9,212 | 50 |
| `JD-Code Exporter/Form1.cs` | Unknown | 1,167 | 11,902 | 50 |
| `JD-Code Exporter/JJ-REPO MIGRATION PLAN.md` | Unknown | 1,965 | 7,519 | 50 |
| `JD-Code Exporter/Program.cs` | Unknown | 23 | 136 | 50 |
| `JD-Code Exporter/Properties/AssemblyInfo.cs` | Unknown | 34 | 318 | 50 |
| `README.md` | Unknown | 73 | 618 | 50 |
| `src/JJ.RepoPack.Cli/Commands/DoctorCommand.cs` | Unknown | 69 | 614 | 50 |
| `src/JJ.RepoPack.Cli/Commands/ExportCommand.cs` | Unknown | 81 | 843 | 50 |
| `src/JJ.RepoPack.Cli/Commands/InitCommand.cs` | Unknown | 85 | 622 | 50 |
| `src/JJ.RepoPack.Cli/Commands/ScanCommand.cs` | Unknown | 109 | 1,107 | 50 |
| `src/JJ.RepoPack.Cli/Program.cs` | Unknown | 22 | 163 | 50 |
| `src/JJ.RepoPack.Core/Exporting/MarkdownExporter.cs` | Unknown | 170 | 1,483 | 50 |
| `src/JJ.RepoPack.Core/Models/ApiEndpoint.cs` | Unknown | 11 | 85 | 50 |
| `src/JJ.RepoPack.Core/Models/DetectedTechnology.cs` | Unknown | 9 | 59 | 50 |
| `src/JJ.RepoPack.Core/Models/ExportOptions.cs` | Unknown | 12 | 113 | 50 |
| `src/JJ.RepoPack.Core/Models/ProjectInfo.cs` | Unknown | 20 | 197 | 50 |
| `src/JJ.RepoPack.Core/Models/ScannedFile.cs` | Unknown | 26 | 252 | 50 |
| `src/JJ.RepoPack.Core/Models/ScanOptions.cs` | Unknown | 15 | 154 | 50 |
| `src/JJ.RepoPack.Core/Scanning/FileTypeRegistry.cs` | Unknown | 58 | 559 | 50 |
| `src/JJ.RepoPack.Core/Scanning/IgnoreMatcher.cs` | Unknown | 102 | 917 | 50 |
| `src/JJ.RepoPack.Core/Scanning/RepositoryScanner.cs` | Unknown | 167 | 1,486 | 50 |
| `src/JJ.RepoPack.Core/Security/SecretDetector.cs` | Unknown | 43 | 376 | 50 |
| `src/JJ.RepoPack.Core/Tokenization/TokenEstimator.cs` | Unknown | 68 | 532 | 50 |
| `src/JJ.RepoPack.Tests/ScannerTests.cs` | Unknown | 108 | 1,058 | 50 |

---

## 4. Source Code Contents

### `.jjpack.json`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~37

```json
{
  "defaultMode": "current-state",
  "defaultBudget": "128k",
  "includeExtensions": [],
  "excludePatterns": [],
  "excludeSensitiveFiles": true
}
```

### `JD-Code Exporter/CURRENT_REPO_STATE.md`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~9,212

```markdown
# Current Repository State

> **Generated:** 2026-07-02  
> **Audited by:** Automated deep-inspection of every file and folder in the repository

---

## 1. Executive Summary

| Attribute | Value |
| --- | --- |
| **Project Name** | JD-Code Exporter (also branded "AI Code Exporter – Enhanced Edition") |
| **Author / Company** | JakiDustin |
| **Main Purpose** | A Windows desktop tool that scans a source-code folder, analyses the files (roles, imports, symbols, API routes), and exports them into a single AI-optimised Markdown (or plain-text) document for pasting into LLM context windows. |
| **Application Type** | Windows Forms (WinForms) desktop application |
| **Tech Stack** | C# / .NET Framework 4.7.2 / Windows Forms |
| **Current Version** | 1.0.0.0 |
| **Maturity Level** | **Functional prototype / early release.** The core export workflow works end-to-end, but there are unused dependencies, dead UI controls, no tests, no CI/CD, no documentation, and several code-quality issues. |
| **Production Readiness** | Not production-ready in a professional sense. Suitable for personal/internal use. |

### What the tool does (workflow)

1. User browses to a folder containing source code.
2. User selects file-type checkboxes (`.js`, `.ts`, `.py`, `.cs`, etc.) and an export ordering mode.
3. Tool recursively collects files, excluding common noise directories (`node_modules`, `.git`, `bin`, `obj`, etc.) and generated / lock files.
4. Tool analyses every file: extracts imports, symbols (classes, functions, enums), API route definitions (Express.js and Spring Boot), assigns a role (Controller, Service, Route, Component, etc.), and detects technologies.
5. Generates a structured Markdown document with a project header, detected stack, entry points, API surface, file manifest table, and per-file sections containing metadata + raw code.
6. Warns if estimated token count exceeds 160 000.
7. Saves via a `SaveFileDialog` to `.md`, `.txt`, or any file.

---

## 2. Repository Structure

### Solution-level tree

```
JD-Code Exporter/                          ← Solution root
├── JD-Code Exporter.sln                   ← Visual Studio 2022 solution file
├── packages/                              ← NuGet packages (restored)
│   ├── BouncyCastle.Cryptography.2.6.2/
│   ├── DocumentFormat.OpenXml.3.3.0/
│   ├── DocumentFormat.OpenXml.Framework.3.3.0/
│   ├── iTextSharp.LGPLv2.Core.3.7.7/
│   ├── SkiaSharp.3.119.0/
│   ├── SkiaSharp.NativeAssets.macOS.3.119.0/
│   ├── SkiaSharp.NativeAssets.Win32.3.119.0/
│   ├── System.Buffers.4.5.1/
│   ├── System.Memory.4.5.5/
│   ├── System.Numerics.Vectors.4.5.0/
│   └── System.Runtime.CompilerServices.Unsafe.4.5.3/
├── .vs/                                   ← Visual Studio IDE state (should be gitignored)
└── JD-Code Exporter/                      ← Project folder (workspace root)
    ├── JD-Code Exporter.csproj            ← MSBuild project file
    ├── packages.config                    ← NuGet package manifest
    ├── App.config                         ← Runtime configuration
    ├── Program.cs                         ← Application entry point (22 lines)
    ├── Form1.cs                           ← Main form logic (1 167 lines — all business logic)
    ├── Form1.Designer.cs                  ← Auto-generated WinForms designer (401 lines)
    ├── Form1.resx                         ← Form resources (embedded icon, ~313 KB)
    ├── FolderBrowserEx.cs                 ← Win32 P/Invoke folder browser wrapper (49 lines)
    ├── Properties/
    │   ├── AssemblyInfo.cs                ← Assembly metadata
    │   ├── Resources.resx                 ← Project resources (empty data section)
    │   ├── Resources.Designer.cs          ← Auto-generated resource accessor
    │   ├── Settings.settings              ← User/app settings (empty)
    │   └── Settings.Designer.cs           ← Auto-generated settings accessor
    ├── Cee+.ico                           ← Application icon (~205 KB, large)
    ├── superIcon.ico                      ← Application icon (~18 KB)
    ├── favicon.ico                        ← Favicon (~15 KB)
    ├── icon.ico                           ← Small icon (~3 KB)
    ├── bin/
    │   ├── Debug/                         ← Built output + dependencies
    │   │   ├── JD-Code Exporter.exe       ← Main executable (~473 KB)
    │   │   ├── JEE.exe                    ← Mystery secondary executable (~456 KB, unexplained)
    │   │   ├── BouncyCastle.Cryptography.dll
    │   │   ├── DocumentFormat.OpenXml.dll
    │   │   ├── iTextSharp.LGPLv2.Core.dll
    │   │   ├── SkiaSharp.dll
    │   │   └── ... (System.* support DLLs, native libs)
    │   └── Release/                       ← Empty
    └── obj/Debug/                         ← Intermediate build artefacts
```

### Key observations

| Observation | Detail |
| --- | --- |
| **All business logic lives in one file** | `Form1.cs` (1 167 lines) contains *everything*: UI event handlers, file scanning, static analysis, export generation, and data models. |
| **No separation of concerns** | No services, no data-access layer, no utility classes beyond `FolderBrowserEx`. |
| **Four .ico files** | `Cee+.ico`, `superIcon.ico`, `favicon.ico`, `icon.ico` — purpose overlap is unclear. The `.csproj` declares `ApplicationIcon` twice (lines 13 and 49) pointing to *different* icons. |
| **Unexplained binary** | `bin/Debug/JEE.exe` is a .NET PE32 executable not produced by this project's build. Its origin is unknown. |
| **No `.gitignore`** | The `bin/`, `obj/`, `.vs/`, and `packages/` folders are present, suggesting they would be committed to version control. |
| **No README** | There is no README, LICENSE, CHANGELOG, or any project documentation. |

---

## 3. Technology Stack

### Confirmed in use

| Technology | Version | Purpose | Source |
| --- | --- | --- | --- |
| C# | — | Primary language | All `.cs` files |
| .NET Framework | 4.7.2 | Runtime / BCL | `App.config`, `.csproj` line 22 |
| Windows Forms (WinForms) | — | UI framework | `Form1.cs`, `Form1.Designer.cs` |
| MSBuild | ToolsVersion 15.0 | Build system | `.csproj` |
| NuGet (packages.config) | — | Package manager | `packages.config` |
| Visual Studio 2022 | 17.14 | IDE | `.sln` line 4 |
| Win32 P/Invoke (shell32.dll) | — | Native folder browser dialog | `FolderBrowserEx.cs` |
| System.Text.RegularExpressions | — | Code analysis / extraction | `Form1.cs` throughout |
| System.Threading.Tasks / Parallel | — | Async file scanning | `Form1.cs` lines 257, 347–401 |

### Referenced but **NOT used** in source code

These NuGet packages are declared in `packages.config` and referenced in the `.csproj`, but **zero** `using` statements or API calls reference them in any `.cs` file:

| Package | Version | Likely intended for | Status |
| --- | --- | --- | --- |
| **BouncyCastle.Cryptography** | 2.6.2 | Encryption / cryptographic operations | **Unused — dead dependency** |
| **DocumentFormat.OpenXml** | 3.3.0 | DOCX file generation | **Unused — likely intended for DOCX export** |
| **DocumentFormat.OpenXml.Framework** | 3.3.0 | OpenXml framework support | **Unused — dead dependency** |
| **iTextSharp.LGPLv2.Core** | 3.7.7 | PDF generation | **Unused — likely intended for PDF export** |
| **SkiaSharp** | 3.119.0 | 2D graphics / image rendering | **Unused — dead dependency** |
| **SkiaSharp.NativeAssets.macOS** | 3.119.0 | macOS native SkiaSharp libs | **Unused — dead dependency** |
| **SkiaSharp.NativeAssets.Win32** | 3.119.0 | Win32 native SkiaSharp libs | **Unused — dead dependency** |

> **Evidence:** A hidden `radioDocx` radio button exists in `Form1.Designer.cs` (line 265: `Visible = false`) with an empty event handler `radioButton1_CheckedChanged`. This strongly suggests DOCX/PDF export was planned but never implemented, leaving the library references behind.

---

## 4. Application Architecture

### Architecture style

**Monolithic single-form application.** All logic resides in `Form1.cs`.

```
┌─────────────────────────────────────────────────────┐
│                     Form1.cs                        │
│  ┌───────────────┐  ┌─────────────────────────────┐ │
│  │  UI Controls  │  │  Data Models (inner classes) │ │
│  │  & Events     │  │  - ScannedFile              │ │
│  │               │  │  - ProjectInfo              │ │
│  └───────┬───────┘  │  - ApiEndpoint              │ │
│          │          └─────────────────────────────┘ │
│          ▼                                          │
│  ┌───────────────┐                                  │
│  │ File Scanner  │ CollectCandidateFiles()           │
│  │ (recursive)   │ IsExcludedDirectory/File()        │
│  └───────┬───────┘                                  │
│          ▼                                          │
│  ┌───────────────┐                                  │
│  │ Static        │ AnalyzeFiles()                    │
│  │ Analyser      │ ExtractImports/Symbols()          │
│  │               │ ExtractApiRoutes()                │
│  │               │ DetectTechnologies()              │
│  │               │ DetermineFileRole()               │
│  └───────┬───────┘                                  │
│          ▼                                          │
│  ┌───────────────┐                                  │
│  │ Export        │ BuildExportContent()               │
│  │ Generator     │ WriteProjectHeader()              │
│  │               │ WriteFileSection()                │
│  │               │ OrderFiles() (5 modes)            │
│  └───────┬───────┘                                  │
│          ▼                                          │
│  ┌───────────────┐                                  │
│  │ File Writer   │ WriteExport() → File.WriteAllText │
│  └───────────────┘                                  │
└─────────────────────────────────────────────────────┘
```

### Data flow

1. **Input:** User selects a folder path and file-type checkboxes.
2. **Collection:** `CollectCandidateFiles` recursively enumerates files, filtering by extension and exclusion rules.
3. **Analysis:** `AnalyzeFiles` reads each file's content in parallel, extracting imports, symbols, API endpoints, and assigning a role.
4. **Aggregation:** `BuildProjectInfo` creates a `ProjectInfo` summary (technologies, entry points, API surface, directory structure).
5. **Ordering:** `OrderFiles` sorts the `ScannedFile` list based on the selected export mode.
6. **Generation:** `BuildExportContent` builds a single `StringBuilder` with the full Markdown output.
7. **Output:** `WriteExport` writes the string to disk via `File.WriteAllText`.

### Key design decisions

- All analysis is **regex-based static analysis**, not AST parsing.
- File processing uses `Parallel.ForEach` on a `ConcurrentBag<ScannedFile>`.
- Token estimation is a simple `characterCount / 4` heuristic.
- The export targets a single Markdown file — no chunked or multi-file output.

---

## 5. Main Features Implemented

| # | Feature | Description | Files | Completion | Limitations |
| --- | --- | --- | --- | --- | --- |
| 1 | **Folder selection** | Browse and select a source code root folder | `Form1.cs` lines 89–125, `FolderBrowserEx.cs` | ✅ Complete | Uses `OpenFileDialog` hack (not `FolderBrowserDialog`); `FolderBrowserEx.cs` P/Invoke wrapper exists but is **not called** anywhere |
| 2 | **File type filtering** | 10 checkbox-controlled extensions: `.java`, `.js`, `.jsx`, `.css`, `.html`, `.json`, `.ts`, `.tsx`, `.cs`, `.py` | `Form1.cs` lines 237–253 | ✅ Complete | No custom extension input; no wildcard support |
| 3 | **Directory exclusion** | Auto-excludes 17 common dirs (`node_modules`, `.git`, `bin`, etc.) + `drizzle/meta` path fragments | `Form1.cs` lines 15–44, 304–345 | ✅ Complete | User cannot add custom exclusion patterns |
| 4 | **File exclusion** | Auto-excludes lock files, `.Designer.cs`, `.generated.*`, `.min.js`, `.map` | `Form1.cs` lines 46–66, 322–345 | ✅ Complete | — |
| 5 | **Static code analysis** | Extracts imports, symbols (classes/functions/enums), API routes, technologies, file roles | `Form1.cs` lines 347–703 | ✅ Complete | Regex-only; limited to patterns for JS/TS (ES modules, CommonJS), C# (using), Express.js, and Spring Boot |
| 6 | **Technology detection** | Detects ~20 technologies (React, Next.js, Express, Spring Boot, Prisma, Redux, etc.) | `Form1.cs` lines 441–493 | ✅ Complete | Keyword-based; can produce false positives |
| 7 | **5 export ordering modes** | Smart Ordering, By Feature, By Layer, API First, Flat (Original) | `Form1.cs` lines 921–957 | ✅ Complete | No preview before export |
| 8 | **Token estimation + warning** | Estimates tokens as `chars / 4`; warns if > 160,000 | `Form1.cs` lines 187–207, 1020–1023 | ✅ Complete | Very rough heuristic; does not account for actual tokenizer |
| 9 | **Markdown export generation** | Produces a structured `.md` file with project header, manifest table, and per-file code blocks | `Form1.cs` lines 705–847 | ✅ Complete | No support for DOCX or PDF output despite UI and dependency hints |
| 10 | **Related file detection** | Links files by import paths and base-name matching | `Form1.cs` lines 880–918 | ✅ Complete | Limited to 3 related files per entry |

### Planned but **not implemented**

| Feature | Evidence | Status |
| --- | --- | --- |
| DOCX export | Hidden `radioDocx` UI control (Visible=false), `DocumentFormat.OpenXml` NuGet reference | ❌ Not implemented |
| PDF export | `iTextSharp.LGPLv2.Core` NuGet reference | ❌ Not implemented |
| Image/graphic export | `SkiaSharp` NuGet reference | ❌ Not implemented |

---

## 6. API Endpoints

**Not applicable.** This is a desktop application. It does not expose any APIs.

The application *detects* API endpoints in scanned codebases (Express.js and Spring Boot patterns), but does not itself have endpoints.

---

## 7. Database and Data Models

**No database is used.** The application is entirely stateless — it reads files from disk, processes them in memory, and writes output to a file.

### In-memory data models

All models are defined as plain classes at the bottom of `Form1.cs` (lines 1129–1165):

| Class | Purpose | Properties |
| --- | --- | --- |
| `ProjectInfo` | Aggregated metadata about the scanned project | `RootPath`, `TotalFiles`, `TotalLines`, `FilesByType`, `DetectedTechnologies`, `ApiEndpoints`, `EntryPoints`, `ProjectStructure` |
| `ScannedFile` | Metadata and content of a single analysed file | `FullPath`, `RelativePath`, `Extension`, `FileName`, `DirectoryPath`, `Content`, `LineCount`, `CharacterCount`, `Role`, `Imports`, `Symbols`, `Endpoints`, `IsEntryPoint` |
| `ApiEndpoint` | A detected API route definition | `Method`, `Path`, `File`, `Controller`, `Middleware` |

> **Issue:** These classes are defined in the `JD_Code_Exporter` namespace at the top level of `Form1.cs`, not in separate files. They have no validation, no immutability, and no documentation.

---

## 8. Environment Variables and Configuration

### App.config

```xml
<configuration>
    <startup>
        <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.7.2" />
    </startup>
</configuration>
```

| Variable | Required? | Purpose | Default | Source |
| --- | --- | --- | --- | --- |
| (none) | — | — | — | — |

**No environment variables, user settings, or runtime configuration exists.** The application has zero configurable values beyond what is set through the UI at runtime. All defaults (excluded directories, file suffixes, technology keywords) are hard-coded as `static readonly` fields in `Form1.cs`.

### Missing

- No `.env` or `.env.example` file.
- `Properties/Settings.settings` is empty — no user-persisted settings.
- No remembering of the last-used folder, selected file types, or export mode between sessions.

---

## 9. Authentication and Authorization

**Not applicable.** This is a local desktop tool with no user accounts, no network communication, and no authentication or authorization of any kind.

---

## 10. Frontend State

### UI Layout (WinForms)

The application has a single fixed-size window (700 × 560 pixels, non-resizable).

| UI Region | Controls | Purpose |
| --- | --- | --- |
| **Top bar** | `label1` ("Source Code Folder:"), `btnBrowseFolder`, `txtFolderPath` (read-only) | Folder selection |
| **File Types group** (`groupBox1`) | 10 checkboxes: `.java`, `.js`, `.jsx`, `.css`, `.html`, `.json`, `.ts`, `.tsx`, `.cs`, `.py` | Extension filter selection |
| **Filters group** (`groupBox2`) | 1 checkbox: "Exclude node_modules folder" | Directory exclusion toggle |
| **AI Optimization group** (`groupBox3`) | `cmbExportMode` (dropdown), `lblExportModeDesc` | Export mode selection + description |
| **Export button** | `btnExport` ("🚀 EXPORT TO AI-READY FORMAT") | Triggers export |
| **Progress area** | `progressBar`, `lblStatus` | Status feedback |
| **Hidden** | `radioDocx` (Visible=false) | Dead UI element |

### UI concerns

- **Fixed size** — not responsive, no DPI scaling awareness beyond `AutoScaleMode.Font`.
- **No dark mode** — hard-coded `WhiteSmoke` background.
- No loading spinner or cancellation support — `progressBar` uses marquee style during export.
- `Application.DoEvents()` is called on line 150, which is a code smell (potential re-entrancy).
- Several event handlers are empty stubs (lines 1118–1126).

---

## 11. Backend State

**Not applicable** in the traditional sense (no server). The "backend" equivalent is the analysis and export logic in `Form1.cs`.

### Core processing modules (all in `Form1.cs`)

| Module | Methods | Lines | Notes |
| --- | --- | --- | --- |
| **File collection** | `CollectCandidateFiles`, `IsExcludedDirectory`, `IsExcludedFile` | 255–345 | Iterative directory traversal using a `Stack<string>` |
| **File analysis** | `AnalyzeFiles`, `ExtractImports`, `ExtractSymbols`, `ExtractApiRoutes`, `DetermineFileRole`, `DetectTechnologies`, `IsEntryPoint` | 347–703 | Parallel processing via `Parallel.ForEach` |
| **Export generation** | `BuildExportContent`, `WriteProjectHeader`, `WriteFileSection`, `OrderFiles`, `BuildWhyItMatters`, `FindRelatedFiles` | 705–918 | Sequential `StringBuilder` construction |
| **File ordering** | `OrderFiles`, `GetSmartPriority`, `GetRolePriority`, `GetTopLevelFolder` | 921–1000 | 5 ordering strategies |
| **Utilities** | `GetRelativePath`, `GetLines`, `JoinOrPlaceholder`, `EscapeTable`, `GetLanguageTag`, `EstimateTokens` | 1020–1070 | General helpers |

### Error handling

- Top-level `try/catch` around the entire export flow (lines 144–234) — catches `Exception` and shows a `MessageBox`.
- File enumeration failures are silently swallowed (`catch { }` at line 294).
- File read failures are silently swallowed (`catch { }` at line 393).
- No logging whatsoever — errors are only surfaced via `MessageBox`.

### Validation

- Validates folder path is non-empty and exists (line 129).
- Validates at least one extension is selected (line 137).
- No validation on output file path (relies on `SaveFileDialog`).

---

## 12. Testing State

**There are no tests of any kind.**

- No unit test project.
- No test files.
- No test framework referenced.
- No integration tests.
- No UI automation tests.

This is a significant gap. The regex-based analysis logic in particular has many edge cases that would benefit from unit testing.

---

## 13. Build, Run, and Development Workflow

### Prerequisites

- Windows OS
- Visual Studio 2022 (v17.14+) or compatible MSBuild toolchain
- .NET Framework 4.7.2 targeting pack

### Build

```bash
# Via Visual Studio
# Open JD-Code Exporter.sln → Build → Build Solution (Ctrl+Shift+B)

# Via command line (requires Visual Studio Build Tools)
msbuild "JD-Code Exporter.sln" /p:Configuration=Debug
```

### Run

```bash
# Direct execution
"JD-Code Exporter/bin/Debug/JD-Code Exporter.exe"
```

### NuGet restore

Packages are managed via `packages.config` (not `PackageReference`). NuGet restore is required if the `packages/` folder is not present:

```bash
nuget restore "JD-Code Exporter.sln"
```

### Missing commands

- No `npm`, `dotnet`, or other CLI-based build scripts.
- No `Makefile` or build script.
- No `dotnet test` — there are no tests.
- No publish/release script.

---

## 14. Deployment State

| Aspect | Status |
| --- | --- |
| **Deployment platform** | Local Windows desktop only |
| **Docker support** | ❌ None |
| **CI/CD** | ❌ None (no GitHub Actions, Azure Pipelines, etc.) |
| **Installer / setup** | ❌ None (no MSI, ClickOnce, or MSIX) |
| **Release builds** | `bin/Release/` is empty — no release build has been produced |
| **Code signing** | ❌ None |
| **Auto-update** | ❌ None |
| **Distribution** | Presumably manual copy of `bin/Debug/` contents |

---

## 15. Code Quality Review

### Strengths

| Strength | Detail |
| --- | --- |
| **Functional core feature** | The export pipeline works and produces genuinely useful AI-ready output with structured metadata. |
| **Smart file ordering** | Five distinct ordering strategies is a well-thought-out feature. |
| **Comprehensive exclusion rules** | Default exclusion of 17+ directories, lock files, generated files, and minified files shows practical experience with real codebases. |
| **Async processing** | File collection and analysis use `async/await` and `Parallel.ForEach`, avoiding UI freezes. |
| **Technology detection** | Detecting ~20 technology patterns from code content is ambitious and useful. |

### Weaknesses

| Weakness | Severity | Detail |
| --- | --- | --- |
| **God-class anti-pattern** | 🔴 High | `Form1.cs` is 1 167 lines containing *all* logic. Business logic, data models, UI code, file I/O, and static analysis are completely intermingled. |
| **No separation of concerns** | 🔴 High | Models (`ScannedFile`, `ProjectInfo`, `ApiEndpoint`) are defined inside the form's file. No service layer, no repository pattern. |
| **Silent exception swallowing** | 🟡 Medium | Bare `catch { }` blocks (lines 294, 393) hide errors entirely. Unreadable or permission-denied files are silently skipped with no feedback. |
| **No logging** | 🟡 Medium | Zero logging. Errors are only visible via `MessageBox`. No diagnostic output. |
| **Dead code** | 🟡 Medium | 8 empty event handler stubs (lines 1118–1126). Hidden `radioDocx` control. `FolderBrowserEx` class is compiled but never called. `button1_Click` (line 89) is defined but not wired to any control. |
| **`Application.DoEvents()`** | 🟡 Medium | Used on line 150. This is a known anti-pattern that can cause re-entrant event handling bugs. |
| **Hard-coded magic numbers** | 🟠 Low | Token threshold `160000` (line 187), token ratio `4` (line 1022), max import count `8` (line 656), max symbols `6` (line 683), max related files `3` (line 918). |
| **Inconsistent naming** | 🟠 Low | Mix of descriptive names (`btnBrowseFolder`) and auto-generated names (`checkBox1_CheckedChanged_4`, `textBox1_TextChanged`, `radioButton1_CheckedChanged`). |
| **Duplicate ApplicationIcon** | 🟠 Low | `.csproj` declares `<ApplicationIcon>` twice (line 13: `superIcon.ico`, line 49: `Cee+.ico`). The last one wins, but having both is confusing. |
| **Platform-specific P/Invoke** | 🟠 Low | `FolderBrowserEx.cs` uses Win32 `SHBrowseForFolder` which won't work on .NET Core/cross-platform — but since the app targets .NET Framework WinForms, this is acceptable. |

### Naming consistency

- **Namespace:** `JD_Code_Exporter` — underscores in namespace (C# convention prefers PascalCase without underscores, e.g., `JDCodeExporter`).
- **Class names:** `Form1` is the default VS-generated name, never renamed to something descriptive like `MainExportForm`.
- **Method names:** Mostly good (`CollectCandidateFiles`, `ExtractImports`), but `button1_Click` and `checkBox1_CheckedChanged_3` are auto-generated and uninformative.
- **Variable names:** Generally acceptable (`rootPath`, `exportMode`, `candidateFiles`).

---

## 16. Security Review

| Issue | Severity | Location | Detail |
| --- | --- | --- | --- |
| **No secrets exposed** | ✅ OK | — | No API keys, passwords, or tokens found anywhere in the codebase. |
| **No network activity** | ✅ OK | — | The application makes no HTTP requests, no external API calls, and has no telemetry. |
| **Unrestricted file system read** | 🟠 Low | `Form1.cs` line 361 | `File.ReadAllText(file)` is called on every matched file without size limits. A malicious or extremely large file could cause `OutOfMemoryException`. |
| **No path traversal protection** | 🟠 Low | `Form1.cs` line 1025–1036 | `GetRelativePath` uses `Uri.MakeRelativeUri` which is generally safe, but symlink traversal could potentially escape the intended root. |
| **Build output committed** | 🟡 Medium | `bin/Debug/`, `obj/Debug/` | Compiled binaries are present in the repository. The unexplained `JEE.exe` in `bin/Debug/` is particularly concerning — its origin and purpose are unknown. |
| **No `.gitignore`** | 🟡 Medium | Root | Without a `.gitignore`, sensitive IDE state (`.vs/`), binaries, and NuGet packages are likely version-controlled. |

---

## 17. Known Bugs, Gaps, and Incomplete Work

| # | Issue | Location | Severity | Explanation | Suggested Fix |
| --- | --- | --- | --- | --- | --- |
| 1 | **`FolderBrowserEx` is dead code** | `FolderBrowserEx.cs` | 🟡 Medium | The class is compiled and present but never instantiated or called from any code path. `btnBrowseFolder_Click` calls `BrowseWithFileDialog()` instead. | Either use it or delete it. |
| 2 | **`button1_Click` is dead code** | `Form1.cs` line 89 | 🟡 Medium | This method (using `FolderBrowserDialog`) is defined but not wired to any control. `btnBrowseFolder_Click` uses `BrowseWithFileDialog()` with `OpenFileDialog` instead. | Remove the dead method. |
| 3 | **8 empty event handlers** | `Form1.cs` lines 1118–1126 | 🟡 Medium | `textBox1_TextChanged`, `radioButton1_CheckedChanged`, `chkJava_CheckedChanged`, `checkBox1_CheckedChanged` (×4), `chkNodeModules_CheckedChanged` — all empty. | Remove handlers and unwire from designer. |
| 4 | **Hidden `radioDocx` control** | `Form1.Designer.cs` line 265 | 🟠 Low | A radio button for DOCX export exists but is hidden (`Visible = false`). Its event handler is empty. | Remove the control or implement DOCX export. |
| 5 | **7 unused NuGet packages** | `packages.config` | 🔴 High | BouncyCastle, DocumentFormat.OpenXml (×2), iTextSharp, SkiaSharp (×3) are referenced but never used. They bloat the output by ~37 MB of DLLs. | Remove from `packages.config` and `.csproj`. |
| 6 | **Duplicate `<ApplicationIcon>`** | `JD-Code Exporter.csproj` lines 13, 49 | 🟠 Low | Two different icons specified; last one (`Cee+.ico`) wins. | Remove the duplicate entry on line 13. |
| 7 | **`Application.DoEvents()` anti-pattern** | `Form1.cs` line 150 | 🟡 Medium | Can cause re-entrant bugs. The subsequent code already uses `async/await`. | Remove the `DoEvents()` call; the `await` on line 155 already yields to the UI thread. |
| 8 | **No export cancellation** | `Form1.cs` lines 127–235 | 🟠 Low | Once export starts, it cannot be cancelled. The button is disabled but there is no `CancellationToken`. | Add `CancellationTokenSource` and pass tokens through the async pipeline. |
| 9 | **Progress bar never shows real progress** | `Form1.cs` lines 147–148, 232 | 🟠 Low | Uses `ProgressBarStyle.Marquee` throughout. Never shows percentage completion. | Report actual progress based on file count. |
| 10 | **`JEE.exe` unexplained binary** | `bin/Debug/JEE.exe` | 🟡 Medium | A .NET PE32 executable (~456 KB) exists in the debug output with no corresponding source. Its purpose and origin are unknown. | Investigate origin; remove if unneeded; add to `.gitignore` if generated externally. |
| 11 | **No user settings persistence** | `Properties/Settings.settings` | 🟠 Low | Last folder, selected extensions, and export mode are not remembered between sessions. | Use `Properties.Settings.Default` to persist user preferences. |
| 12 | **Large `Cee+.ico` file** | `Cee+.ico` (~205 KB) | 🟠 Low | Unusually large for an icon file. May contain many high-resolution sizes. | Optimise the icon file. |

---

## 18. Dependency Review

### Core dependencies (used)

| Dependency | Version | Purpose | Status |
| --- | --- | --- | --- |
| `System` | .NET 4.7.2 BCL | Core runtime types | ✅ Current |
| `System.Windows.Forms` | .NET 4.7.2 | WinForms UI framework | ✅ Current |
| `System.Drawing` | .NET 4.7.2 | Icon/graphics support | ✅ Current |
| `System.Text.RegularExpressions` | .NET 4.7.2 | Pattern matching for code analysis | ✅ Current |
| `System.Threading.Tasks` | .NET 4.7.2 | Async/parallel file processing | ✅ Current |
| `System.IO` | .NET 4.7.2 | File system operations | ✅ Current |

### NuGet dependencies (all unused)

| Package | Version | Intended Purpose | Recommendation |
| --- | --- | --- | --- |
| `BouncyCastle.Cryptography` | 2.6.2 | Unknown — no code references it | **Remove** |
| `DocumentFormat.OpenXml` | 3.3.0 | DOCX export (never implemented) | **Remove** (or implement the feature) |
| `DocumentFormat.OpenXml.Framework` | 3.3.0 | OpenXml support lib | **Remove** |
| `iTextSharp.LGPLv2.Core` | 3.7.7 | PDF export (never implemented) | **Remove** (or implement the feature) |
| `SkiaSharp` | 3.119.0 | Graphics/rendering (never used) | **Remove** |
| `SkiaSharp.NativeAssets.macOS` | 3.119.0 | macOS native libs for SkiaSharp | **Remove** |
| `SkiaSharp.NativeAssets.Win32` | 3.119.0 | Win32 native libs for SkiaSharp | **Remove** |
| `System.Buffers` | 4.5.1 | Transitive dependency of above | **Remove** (if not needed after cleanup) |
| `System.Memory` | 4.5.5 | Transitive dependency of above | **Remove** (if not needed after cleanup) |
| `System.Numerics.Vectors` | 4.5.0 | Transitive dependency of above | **Remove** (if not needed after cleanup) |
| `System.Runtime.CompilerServices.Unsafe` | 4.5.3 | Transitive dependency of above | **Remove** (if not needed after cleanup) |

### Version concerns

- .NET Framework 4.7.2 is in **maintenance mode** — no new features, only security patches. Migration to .NET 8+ would be needed for long-term viability.
- The NuGet packages themselves are relatively current versions, but since none are actually used, this is moot.

---

## 19. Suggested Next Steps

### Immediate Fixes

1. **Remove unused NuGet packages.** Delete all 11 packages from `packages.config` and their `<Reference>` entries from `.csproj`. This eliminates ~37 MB of dead DLLs from the output directory.

2. **Add a `.gitignore`.** At minimum exclude `bin/`, `obj/`, `.vs/`, `packages/`, and `*.user`.

3. **Remove dead code.** Delete `FolderBrowserEx.cs` (or use it), `button1_Click`, the 8 empty event handlers, and the hidden `radioDocx` control.

4. **Remove `Application.DoEvents()`** on line 150 — the `async/await` pattern already handles UI responsiveness.

5. **Investigate `JEE.exe`** in `bin/Debug/`. Determine if it's needed; if not, delete it.

6. **Fix duplicate `<ApplicationIcon>`** in `.csproj` — keep only one.

### Short-Term Improvements

7. **Extract data models** into separate files (`ScannedFile.cs`, `ProjectInfo.cs`, `ApiEndpoint.cs`).

8. **Extract business logic** from `Form1.cs` into service classes:
   - `FileCollector` — file discovery and filtering
   - `CodeAnalyzer` — import/symbol/endpoint/role extraction
   - `ExportBuilder` — Markdown generation
   - `TechnologyDetector` — technology identification

9. **Add basic error logging.** Replace silent `catch { }` blocks with at least `Debug.WriteLine` or a simple log file.

10. **Add user settings persistence** — remember last folder, selected extensions, and export mode.

11. **Add a README.md** with project description, screenshots, build instructions, and usage guide.

12. **Show real progress** — replace marquee progress bar with actual file-count-based percentage.

### Long-Term Improvements

13. **Add unit tests** — especially for the regex-based analysis methods (`ExtractImports`, `ExtractSymbols`, `ExtractApiRoutes`, `DetectTechnologies`, `DetermineFileRole`). These are pure functions that are easily testable once extracted from the form.

14. **Migrate to .NET 8+ / WinForms on .NET** — .NET Framework 4.7.2 is in maintenance. Modern .NET offers better performance, cross-platform CLI support, and modern C# features.

15. **Consider MVVM or MVP pattern** — separate UI concerns from business logic to enable testing and future UI changes.

16. **Implement DOCX/PDF export** or remove the abandoned references entirely.

17. **Add export preview** — show a summary (file count, estimated tokens, detected stack) before writing to disk.

18. **Add cancellation support** — `CancellationTokenSource` throughout the async pipeline.

19. **Add custom extension input** — let users type arbitrary extensions beyond the 10 hard-coded checkboxes.

20. **Create an installer** — MSI, MSIX, or even a single-file publish for easier distribution.

---

## 20. AI Agent Handoff Notes

### Important project context

- This is a **single-solution, single-project, single-form** C# WinForms application.
- **Everything that matters is in `Form1.cs`** (1 167 lines). Start there.
- The app's purpose is to export codebases into AI-friendly Markdown. It's a *meta-tool* — it analyses code but is not itself a complex application.
- There are **no tests, no CI/CD, no documentation**, and **no database**.

### Files to read first

| Priority | File | Why |
| --- | --- | --- |
| 1 | `Form1.cs` | Contains 100% of the business logic, data models, and UI event handling |
| 2 | `Form1.Designer.cs` | Understand the UI layout and control names |
| 3 | `JD-Code Exporter.csproj` | Understand build config, references, and target framework |
| 4 | `packages.config` | Understand (unused) dependency landscape |
| 5 | `Program.cs` | Trivial entry point — confirms single-form app |

### Areas that are risky to modify

| Area | Risk | Reason |
| --- | --- | --- |
| `Form1.Designer.cs` | 🔴 High | Auto-generated by the Visual Studio Forms Designer. Manual edits will be overwritten if the form is opened in the designer. Only modify control declarations through the designer. |
| `Form1.resx` | 🔴 High | Binary resource file containing the embedded form icon. Corruption will break the build. |
| Regex patterns in `ExtractImports`, `ExtractSymbols`, `ExtractApiRoutes` | 🟡 Medium | These are tightly coupled and tested only by manual usage. Changes can break export output for all projects. |
| `IsExcludedDirectory` / `IsExcludedFile` logic | 🟡 Medium | Core filtering logic. Overly aggressive changes may exclude needed files or include unwanted ones. |

### Current architectural assumptions

- The app targets **Windows only** (.NET Framework 4.7.2 + WinForms + Win32 P/Invoke).
- All processing is **in-memory** — the entire content of every matched file is held in memory simultaneously via `ScannedFile.Content`.
- Token estimation is `chars / 4` — a gross approximation.
- File roles, technology detection, and API extraction are all **regex-based heuristics**, not parser-based.

### Preferred coding patterns already present

- `async/await` with `Task.Run` for CPU-bound work off the UI thread.
- `HashSet<string>` with `StringComparer.OrdinalIgnoreCase` for case-insensitive lookups.
- `Parallel.ForEach` with `ConcurrentBag<T>` for parallel file analysis.
- `StringBuilder` for efficient string construction.
- Standard WinForms event handler pattern (`private void controlName_Click(object sender, EventArgs e)`).

### Things the next agent should avoid doing

1. **Do not modify `Form1.Designer.cs` directly** unless you are certain the project will not be opened in the Visual Studio Forms Designer. If it will be, make UI changes through the designer or by carefully matching its code generation patterns.
2. **Do not remove the `catch { }` blocks without replacing them** with proper error handling. They exist to prevent the app from crashing on unreadable files/directories.
3. **Do not add NuGet packages via `PackageReference`** — this project uses the legacy `packages.config` format. Mixing formats will break the build.
4. **Do not assume cross-platform compatibility.** The app uses `System.Windows.Forms`, Win32 P/Invoke, and Windows-specific path separators.
5. **Do not refactor `Form1.cs` in-place without a plan.** The file is tightly coupled. Extract one concern at a time (e.g., models first, then services) to avoid introducing regressions.

### Best next tasks to continue the project safely

1. **Remove unused NuGet packages** — zero risk, immediate benefit (smaller binaries, less confusion).
2. **Extract data model classes** to their own files — low risk, improves readability.
3. **Add a `.gitignore`** — zero risk, essential for version control hygiene.
4. **Add a `README.md`** — zero risk, essential for project discoverability.
5. **Extract `CodeAnalyzer` service** — moderate risk, high value for testability.
```

### `JD-Code Exporter/Form1.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~11,902

```csharp
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JD_Code_Exporter
{
    public partial class Form1 : Form
    {
        private static readonly HashSet<string> DefaultExcludedDirectories =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".git",
                ".vs",
                ".idea",
                ".vscode",
                "node_modules",
                "packages",
                "bin",
                "obj",
                "dist",
                "build",
                ".next",
                ".nuxt",
                "coverage",
                "out",
                "target",
                "vendor",
                "__pycache__",
                ".venv",
                "venv",
                "storybook-static"
            };

        private static readonly string[] ExcludedPathFragments =
        {
            "\\drizzle\\meta\\",
            "/drizzle/meta/"
        };

        private static readonly HashSet<string> DefaultExcludedFileNames =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "package-lock.json",
                "yarn.lock",
                "pnpm-lock.yaml",
                "composer.lock",
                "poetry.lock",
                "gemfile.lock",
                ".ds_store"
            };

        private static readonly string[] GeneratedFileSuffixes =
        {
            ".designer.cs",
            ".g.cs",
            ".g.i.cs",
            ".generated.cs",
            ".generated.ts",
            ".generated.js"
        };

        public Form1()
        {
            InitializeComponent();

            chkJava.Checked = true;
            chkJs.Checked = true;
            chkJsx.Checked = true;
            chkCss.Checked = true;
            chkHtml.Checked = true;
            chkNodeModules.Checked = true;
            chkJson.Checked = true;
            chkTs.Checked = true;
            chkPython.Checked = true;

            if (cmbExportMode != null)
            {
                cmbExportMode.SelectedIndex = 0;
                UpdateExportModeDescription();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select folder containing code files";
                folderDialog.ShowNewFolderButton = false;
                folderDialog.RootFolder = Environment.SpecialFolder.Desktop;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void BrowseWithFileDialog()
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Title = "Select folder containing code files";
                fileDialog.ValidateNames = false;
                fileDialog.CheckFileExists = false;
                fileDialog.CheckPathExists = true;
                fileDialog.FileName = "Select Folder";

                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = Path.GetDirectoryName(fileDialog.FileName);
                    txtFolderPath.Text = selectedPath;
                }
            }
        }

        private void btnBrowseFolder_Click(object sender, EventArgs e)
        {
            BrowseWithFileDialog();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFolderPath.Text) || !Directory.Exists(txtFolderPath.Text))
            {
                MessageBox.Show("Please select a valid folder first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var extensions = GetSelectedExtensions();
            if (extensions.Count == 0)
            {
                MessageBox.Show("Please select at least one file type.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                btnExport.Enabled = false;
                progressBar.Style = ProgressBarStyle.Marquee;
                progressBar.Value = 0;
                lblStatus.Text = "Collecting candidate files...";
                Application.DoEvents();

                string rootPath = txtFolderPath.Text;
                string exportMode = cmbExportMode?.SelectedItem?.ToString() ?? "Smart Ordering";

                var candidateFiles = await CollectCandidateFiles(rootPath, extensions);
                if (candidateFiles.Count == 0)
                {
                    MessageBox.Show("No matching files found in the selected folder.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = "Ready - No matching files found";
                    return;
                }

                lblStatus.Text = $"Analyzing {candidateFiles.Count} files...";
                var scannedFiles = await AnalyzeFiles(candidateFiles, rootPath);
                if (scannedFiles.Count == 0)
                {
                    MessageBox.Show("No readable files were found after filtering.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = "Ready - No readable files found";
                    return;
                }

                var projectInfo = BuildProjectInfo(scannedFiles, rootPath);
                string outputPath = GetSaveFilePath();
                if (string.IsNullOrEmpty(outputPath))
                {
                    lblStatus.Text = "Export cancelled";
                    return;
                }

                lblStatus.Text = "Preparing AI-ready export...";
                var orderedFiles = OrderFiles(scannedFiles, projectInfo, exportMode);
                string exportContent = await BuildExportContent(orderedFiles, projectInfo);
                int estimatedTokens = EstimateTokens(exportContent.Length);

                if (estimatedTokens > 160000)
                {
                    var result = MessageBox.Show(
                        "TOKEN WARNING\n\n" +
                        $"Estimated tokens after filtering: ~{estimatedTokens:N0}\n" +
                        "This export is still likely to be too large for many AI context windows.\n\n" +
                        "Suggestions:\n" +
                        "• Narrow the selected file types\n" +
                        "• Export a smaller folder\n" +
                        "• Use API First or By Feature mode\n\n" +
                        "Continue anyway?",
                        "Token Budget Warning",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        lblStatus.Text = "Export cancelled";
                        return;
                    }
                }

                lblStatus.Text = $"Writing export for {orderedFiles.Count} files...";
                await WriteExport(outputPath, exportContent);

                MessageBox.Show(
                    $"Successfully exported {orderedFiles.Count} files.\n\n" +
                    $"Location: {outputPath}\n" +
                    $"Estimated tokens: ~{estimatedTokens:N0}\n" +
                    $"Export mode: {exportMode}",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblStatus.Text = "Ready - Export Complete!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during export: {ex.Message}\n\n{ex.StackTrace}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error occurred";
            }
            finally
            {
                btnExport.Enabled = true;
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Value = 0;
            }
        }

        private List<string> GetSelectedExtensions()
        {
            var extensions = new List<string>();

            if (chkJava.Checked) extensions.Add(".java");
            if (chkJs.Checked) extensions.Add(".js");
            if (chkJsx.Checked) extensions.Add(".jsx");
            if (chkCss.Checked) extensions.Add(".css");
            if (chkHtml.Checked) extensions.Add(".html");
            if (chkJson.Checked) extensions.Add(".json");
            if (chkTs.Checked) extensions.Add(".ts");
            if (chkTsx.Checked) extensions.Add(".tsx");
            if (chkCsharp.Checked) extensions.Add(".cs");
            if (chkPython.Checked) extensions.Add(".py");

            return extensions;
        }

        private async Task<List<string>> CollectCandidateFiles(string rootPath, List<string> extensions)
        {
            return await Task.Run(() =>
            {
                var allowedExtensions = new HashSet<string>(extensions, StringComparer.OrdinalIgnoreCase);
                var collected = new List<string>();
                var pendingDirectories = new Stack<string>();
                pendingDirectories.Push(rootPath);

                while (pendingDirectories.Count > 0)
                {
                    string currentDirectory = pendingDirectories.Pop();

                    try
                    {
                        foreach (var directory in Directory.EnumerateDirectories(currentDirectory))
                        {
                            if (!IsExcludedDirectory(directory))
                            {
                                pendingDirectories.Push(directory);
                            }
                        }

                        foreach (var file in Directory.EnumerateFiles(currentDirectory))
                        {
                            string extension = Path.GetExtension(file);
                            if (!allowedExtensions.Contains(extension))
                            {
                                continue;
                            }

                            if (IsExcludedFile(file))
                            {
                                continue;
                            }

                            collected.Add(file);
                        }
                    }
                    catch
                    {
                        // Skip directories that cannot be enumerated.
                    }
                }

                return collected;
            });
        }

        private bool IsExcludedDirectory(string directoryPath)
        {
            string directoryName = Path.GetFileName(directoryPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            if (chkNodeModules.Checked && string.Equals(directoryName, "node_modules", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (DefaultExcludedDirectories.Contains(directoryName))
            {
                return true;
            }

            string normalizedPath = directoryPath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
            return ExcludedPathFragments.Any(fragment =>
                normalizedPath.IndexOf(fragment.Replace('/', Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private bool IsExcludedFile(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            string lowerFileName = fileName.ToLowerInvariant();

            if (DefaultExcludedFileNames.Contains(fileName))
            {
                return true;
            }

            if (GeneratedFileSuffixes.Any(suffix => lowerFileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (lowerFileName.EndsWith(".min.js", StringComparison.OrdinalIgnoreCase) ||
                lowerFileName.EndsWith(".map", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return ExcludedPathFragments.Any(fragment =>
                filePath.IndexOf(fragment, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private async Task<List<ScannedFile>> AnalyzeFiles(List<string> files, string rootPath)
        {
            return await Task.Run(() =>
            {
                var scannedFiles = new ConcurrentBag<ScannedFile>();
                var options = new ParallelOptions
                {
                    MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount)
                };

                Parallel.ForEach(files, options, file =>
                {
                    try
                    {
                        string content = File.ReadAllText(file);
                        if (string.IsNullOrWhiteSpace(content))
                        {
                            return;
                        }

                        string relativePath = GetRelativePath(rootPath, file);
                        var lines = GetLines(content);
                        var imports = ExtractImports(content);
                        var symbols = ExtractSymbols(content, Path.GetExtension(file));
                        var role = DetermineFileRole(relativePath, Path.GetFileName(file), content);
                        var endpoints = ExtractApiRoutes(content, relativePath, Path.GetFileNameWithoutExtension(file));

                        scannedFiles.Add(new ScannedFile
                        {
                            FullPath = file,
                            RelativePath = relativePath,
                            Extension = Path.GetExtension(file).ToLowerInvariant(),
                            FileName = Path.GetFileName(file),
                            DirectoryPath = Path.GetDirectoryName(relativePath) ?? string.Empty,
                            Content = content,
                            LineCount = lines.Length,
                            CharacterCount = content.Length,
                            Role = role,
                            Imports = imports,
                            Symbols = symbols,
                            Endpoints = endpoints,
                            IsEntryPoint = IsEntryPoint(relativePath, Path.GetFileName(file), content)
                        });
                    }
                    catch
                    {
                        // Skip unreadable files.
                    }
                });

                return scannedFiles
                    .OrderBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            });
        }

        private ProjectInfo BuildProjectInfo(List<ScannedFile> files, string rootPath)
        {
            var info = new ProjectInfo
            {
                RootPath = rootPath,
                TotalFiles = files.Count,
                TotalLines = files.Sum(f => f.LineCount),
                FilesByType = files
                    .GroupBy(f => f.Extension)
                    .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase),
                DetectedTechnologies = files
                    .SelectMany(f => DetectTechnologies(f.Content, f.FileName))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(t => t)
                    .ToList(),
                ApiEndpoints = files
                    .SelectMany(f => f.Endpoints)
                    .OrderBy(e => e.Path)
                    .ThenBy(e => e.Method)
                    .ToList(),
                EntryPoints = files
                    .Where(f => f.IsEntryPoint)
                    .Select(f => f.RelativePath)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(p => p)
                    .ToList(),
                ProjectStructure = files
                    .GroupBy(f =>
                    {
                        var parts = f.RelativePath.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
                        return parts.Length > 1 ? parts[0] : "Root";
                    }, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase)
            };

            return info;
        }

        private IEnumerable<string> DetectTechnologies(string content, string fileName)
        {
            var detected = new List<string>();
            string lowerFileName = fileName.ToLowerInvariant();

            if (content.Contains("express()") || content.Contains("require('express')") || content.Contains("from 'express'"))
                detected.Add("Express.js");
            if (content.Contains("fastify()") || content.Contains("require('fastify')"))
                detected.Add("Fastify");
            if (content.Contains("@nestjs/") || content.Contains("@Module("))
                detected.Add("NestJS");
            if (content.Contains("org.springframework") || content.Contains("@SpringBootApplication"))
                detected.Add("Spring Boot");

            if (content.Contains("from 'react'") || content.Contains("import React"))
                detected.Add("React");
            if (content.Contains("from 'vue'") || content.Contains("new Vue("))
                detected.Add("Vue.js");
            if (content.Contains("from 'next") || lowerFileName == "next.config.js")
                detected.Add("Next.js");
            if (content.Contains("@angular/"))
                detected.Add("Angular");

            if (content.Contains("prisma") || lowerFileName.Contains("prisma"))
                detected.Add("Prisma ORM");
            if (content.Contains("sequelize"))
                detected.Add("Sequelize");
            if (content.Contains("typeorm") || content.Contains("@Entity("))
                detected.Add("TypeORM");
            if (content.Contains("mongoose") || content.Contains("Schema("))
                detected.Add("Mongoose (MongoDB)");
            if (content.Contains("pg") || content.Contains("postgres"))
                detected.Add("PostgreSQL");

            if (content.Contains("jsonwebtoken") || content.Contains("jwt.sign"))
                detected.Add("JWT Authentication");
            if (content.Contains("passport"))
                detected.Add("Passport.js");
            if (content.Contains("bcrypt"))
                detected.Add("bcrypt");

            if (content.Contains("redux") || content.Contains("createStore"))
                detected.Add("Redux");
            if (content.Contains("zustand"))
                detected.Add("Zustand");
            if (content.Contains("@tanstack/react-query"))
                detected.Add("React Query");

            if (content.Contains("describe(") || lowerFileName.Contains(".test.") || lowerFileName.Contains(".spec."))
                detected.Add("Unit Testing");

            return detected;
        }

        private List<ApiEndpoint> ExtractApiRoutes(string content, string relativePath, string fallbackController)
        {
            var endpoints = new List<ApiEndpoint>();

            var expressPatterns = new[]
            {
                @"router\.(get|post|put|patch|delete|all)\s*\(\s*['""]([^'""]+)['""]",
                @"app\.(get|post|put|patch|delete|all)\s*\(\s*['""]([^'""]+)['""]"
            };

            foreach (var pattern in expressPatterns)
            {
                foreach (Match match in Regex.Matches(content, pattern, RegexOptions.IgnoreCase))
                {
                    string method = match.Groups[1].Value.ToUpperInvariant();
                    string path = match.Groups[2].Value;
                    string line = GetContainingLine(content, match.Index);
                    string controller = ExtractControllerName(line, fallbackController);
                    string middleware = ExtractMiddlewareName(line);

                    endpoints.Add(new ApiEndpoint
                    {
                        Method = method,
                        Path = path,
                        File = relativePath,
                        Controller = controller,
                        Middleware = middleware
                    });
                }
            }

            foreach (Match match in Regex.Matches(content, @"@(GetMapping|PostMapping|PutMapping|DeleteMapping|PatchMapping|RequestMapping)\s*\(\s*['""]([^'""]+)['""]"))
            {
                string annotation = match.Groups[1].Value;
                string method = annotation.Replace("Mapping", string.Empty).ToUpperInvariant();
                if (method == "REQUEST")
                {
                    method = "ALL";
                }

                endpoints.Add(new ApiEndpoint
                {
                    Method = method,
                    Path = match.Groups[2].Value,
                    File = relativePath,
                    Controller = fallbackController
                });
            }

            return endpoints;
        }

        private string ExtractControllerName(string line, string fallbackController)
        {
            var controllerMatch = Regex.Match(line, @"([\w\.]+)\s*\)");
            return controllerMatch.Success ? controllerMatch.Groups[1].Value : fallbackController;
        }

        private string ExtractMiddlewareName(string line)
        {
            var middlewareMatch = Regex.Match(line, @"\(\s*['""][^'""]+['""],\s*([^,\)]+),");
            return middlewareMatch.Success ? middlewareMatch.Groups[1].Value.Trim() : string.Empty;
        }

        private string GetContainingLine(string content, int index)
        {
            int start = content.LastIndexOf('\n', Math.Max(0, index - 1));
            int end = content.IndexOf('\n', index);
            start = start < 0 ? 0 : start + 1;
            end = end < 0 ? content.Length : end;
            return content.Substring(start, end - start).Trim();
        }

        private bool IsEntryPoint(string relativePath, string fileName, string content)
        {
            string lowerFileName = fileName.ToLowerInvariant();

            if (lowerFileName == "server.js" || lowerFileName == "index.js" || lowerFileName == "app.js" ||
                lowerFileName == "main.ts" || lowerFileName == "main.js" ||
                lowerFileName == "app.tsx" || lowerFileName == "app.jsx" ||
                lowerFileName == "index.tsx" || lowerFileName == "index.jsx" ||
                lowerFileName == "program.cs" || lowerFileName == "startup.cs")
            {
                return true;
            }

            if (lowerFileName == "package.json")
            {
                return Regex.IsMatch(content, @"""main""\s*:\s*""([^""]+)""");
            }

            return relativePath.IndexOf("main.", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private string DetermineFileRole(string relativePath, string fileName, string content)
        {
            string lowerPath = relativePath.Replace('\\', '/').ToLowerInvariant();
            string lowerFile = fileName.ToLowerInvariant();

            if (lowerFile.EndsWith(".test.js") || lowerFile.EndsWith(".spec.js") ||
                lowerFile.EndsWith(".test.ts") || lowerFile.EndsWith(".spec.ts") ||
                lowerFile.EndsWith(".test.tsx") || lowerFile.EndsWith(".spec.tsx"))
                return "Test";

            if (GeneratedFileSuffixes.Any(suffix => lowerFile.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)))
                return "Generated";

            if (lowerFile == "package.json" || lowerFile.EndsWith(".config.js") || lowerFile.EndsWith(".config.ts") ||
                lowerFile == "tsconfig.json" || lowerFile == "app.config" || lowerFile == "web.config")
                return "Config";

            if (IsEntryPoint(relativePath, fileName, content))
                return "Entry Point";

            if (lowerPath.Contains("/routes/") || Regex.IsMatch(content, @"\b(router|app)\.(get|post|put|patch|delete|all)\b"))
                return "Route";

            if (lowerPath.Contains("/controllers/") || lowerFile.Contains("controller"))
                return "Controller";

            if (lowerPath.Contains("/services/") || lowerFile.Contains("service"))
                return "Service";

            if (lowerPath.Contains("/models/") || lowerPath.Contains("/schemas/") || lowerPath.Contains("/entities/") ||
                lowerFile.Contains("model") || lowerFile.Contains("schema") || lowerFile.Contains("entity"))
                return "Model/Schema";

            if (lowerPath.Contains("/components/"))
                return "Component";

            if (lowerPath.Contains("/pages/") || lowerPath.Contains("/views/"))
                return "Page/View";

            if (lowerFile.EndsWith(".css") || lowerFile.EndsWith(".scss") || lowerFile.EndsWith(".sass"))
                return "Style";

            if (lowerFile.EndsWith(".json"))
                return "Data/Config";

            return "Source";
        }

        private List<string> ExtractImports(string content)
        {
            var imports = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Match match in Regex.Matches(content, @"^\s*import\s+.*?from\s+['""]([^'""]+)['""]", RegexOptions.Multiline))
            {
                imports.Add(match.Groups[1].Value);
            }

            foreach (Match match in Regex.Matches(content, @"require\s*\(\s*['""]([^'""]+)['""]\s*\)"))
            {
                imports.Add(match.Groups[1].Value);
            }

            foreach (Match match in Regex.Matches(content, @"^\s*using\s+([A-Za-z0-9_\.]+)\s*;", RegexOptions.Multiline))
            {
                imports.Add(match.Groups[1].Value);
            }

            return imports.Take(8).ToList();
        }

        private List<string> ExtractSymbols(string content, string extension)
        {
            var symbols = new List<string>();
            var patterns = new[]
            {
                @"\bclass\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\binterface\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\benum\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\bfunction\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\b(?:public|private|protected|internal|static|async|\s)+\s*(?:sealed\s+|partial\s+)?(?:class|interface|enum)\s+([A-Za-z_][A-Za-z0-9_]*)",
                @"\bconst\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*\(",
                @"\bexport\s+default\s+function\s+([A-Za-z_][A-Za-z0-9_]*)"
            };

            foreach (var pattern in patterns)
            {
                foreach (Match match in Regex.Matches(content, pattern))
                {
                    string symbol = match.Groups[1].Value;
                    if (!string.IsNullOrWhiteSpace(symbol) && !symbols.Contains(symbol))
                    {
                        symbols.Add(symbol);
                    }

                    if (symbols.Count >= 6)
                    {
                        return symbols;
                    }
                }
            }

            if ((extension == ".tsx" || extension == ".jsx") && symbols.Count == 0)
            {
                foreach (Match match in Regex.Matches(content, @"\b([A-Z][A-Za-z0-9_]*)\s*=\s*\("))
                {
                    string symbol = match.Groups[1].Value;
                    if (!symbols.Contains(symbol))
                    {
                        symbols.Add(symbol);
                    }
                }
            }

            return symbols.Take(6).ToList();
        }

        private async Task<string> BuildExportContent(List<ScannedFile> orderedFiles, ProjectInfo info)
        {
            return await Task.Run(() =>
            {
                var builder = new StringBuilder(capacity: Math.Max(4096, orderedFiles.Sum(f => f.CharacterCount) + 16384));

                WriteProjectHeader(builder, info, orderedFiles);

                foreach (var file in orderedFiles)
                {
                    WriteFileSection(builder, file, orderedFiles);
                }

                builder.AppendLine();
                builder.AppendLine("<!-- END OF EXPORT -->");
                return builder.ToString();
            });
        }

        private async Task WriteExport(string outputPath, string exportContent)
        {
            await Task.Run(() =>
            {
                File.WriteAllText(outputPath, exportContent, Encoding.UTF8);
            });
        }

        private void WriteProjectHeader(StringBuilder builder, ProjectInfo info, List<ScannedFile> orderedFiles)
        {
            builder.AppendLine("# Project Overview");
            builder.AppendLine();
            builder.AppendLine($"- Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"- Source: `{info.RootPath}`");
            builder.AppendLine($"- Files exported: {info.TotalFiles}");
            builder.AppendLine($"- Total lines: {info.TotalLines:N0}");
            builder.AppendLine();

            builder.AppendLine("## How To Read This Export");
            builder.AppendLine();
            builder.AppendLine("- Start with the entry points, API surface, and file manifest.");
            builder.AppendLine("- Each file section includes role, major symbols, dependencies, and related files before raw code.");
            builder.AppendLine("- Files are ordered using the selected export mode to give an AI useful reading order.");
            builder.AppendLine();

            if (info.DetectedTechnologies.Any())
            {
                builder.AppendLine("## Detected Stack");
                builder.AppendLine();
                foreach (var tech in info.DetectedTechnologies)
                {
                    builder.AppendLine($"- {tech}");
                }
                builder.AppendLine();
            }

            if (info.EntryPoints.Any())
            {
                builder.AppendLine("## Entry Points");
                builder.AppendLine();
                foreach (var entry in info.EntryPoints)
                {
                    builder.AppendLine($"- `{entry}`");
                }
                builder.AppendLine();
            }

            if (info.ApiEndpoints.Any())
            {
                builder.AppendLine("## API Surface");
                builder.AppendLine();
                foreach (var group in info.ApiEndpoints
                    .GroupBy(e => e.Path.Split('/').ElementAtOrDefault(1) ?? "Other")
                    .OrderBy(g => g.Key))
                {
                    builder.AppendLine($"### {group.Key}");
                    foreach (var endpoint in group.OrderBy(e => e.Path).ThenBy(e => e.Method))
                    {
                        builder.Append($"- `{endpoint.Method}` `{endpoint.Path}`");
                        if (!string.IsNullOrWhiteSpace(endpoint.Controller))
                        {
                            builder.Append($" -> `{endpoint.Controller}`");
                        }

                        if (!string.IsNullOrWhiteSpace(endpoint.Middleware))
                        {
                            builder.Append($" | middleware: `{endpoint.Middleware}`");
                        }

                        builder.AppendLine($" | file: `{endpoint.File}`");
                    }
                    builder.AppendLine();
                }
            }

            if (info.ProjectStructure.Any())
            {
                builder.AppendLine("## Directory Summary");
                builder.AppendLine();
                foreach (var entry in info.ProjectStructure.OrderByDescending(kvp => kvp.Value))
                {
                    builder.AppendLine($"- `{entry.Key}/` : {entry.Value} files");
                }
                builder.AppendLine();
            }

            builder.AppendLine("## File Manifest");
            builder.AppendLine();
            builder.AppendLine("| File | Role | Lines | Symbols | Imports |");
            builder.AppendLine("| --- | --- | ---: | --- | --- |");
            foreach (var file in orderedFiles)
            {
                builder.AppendLine(
                    $"| `{file.RelativePath}` | {file.Role} | {file.LineCount} | {EscapeTable(JoinOrPlaceholder(file.Symbols, ", "))} | {EscapeTable(JoinOrPlaceholder(file.Imports, ", "))} |");
            }
            builder.AppendLine();
            builder.AppendLine("# Code");
            builder.AppendLine();
        }

        private void WriteFileSection(StringBuilder builder, ScannedFile file, List<ScannedFile> allFiles)
        {
            builder.AppendLine($"## {file.RelativePath}");
            builder.AppendLine();
            builder.AppendLine($"- Role: {file.Role}");
            builder.AppendLine($"- Lines: {file.LineCount}");
            builder.AppendLine($"- Why included: {BuildWhyItMatters(file)}");
            builder.AppendLine($"- Key symbols: {JoinOrPlaceholder(file.Symbols, ", ")}");
            builder.AppendLine($"- Top imports: {JoinOrPlaceholder(file.Imports, ", ")}");

            var relatedFiles = FindRelatedFiles(file, allFiles);
            builder.AppendLine($"- Related files: {JoinOrPlaceholder(relatedFiles, ", ")}");

            if (file.Endpoints.Any())
            {
                builder.AppendLine($"- Endpoints: {string.Join(", ", file.Endpoints.Select(e => $"{e.Method} {e.Path}"))}");
            }

            builder.AppendLine();
            builder.AppendLine("```" + GetLanguageTag(file.Extension));
            builder.AppendLine(file.Content.TrimEnd());
            builder.AppendLine("```");
            builder.AppendLine();
        }

        private string BuildWhyItMatters(ScannedFile file)
        {
            switch (file.Role)
            {
                case "Entry Point":
                    return "Likely starting point or application bootstrap.";
                case "Config":
                    return "Defines runtime, build, or dependency configuration.";
                case "Route":
                    return "Defines request routing or endpoint registration.";
                case "Controller":
                    return "Coordinates request handling and feature orchestration.";
                case "Service":
                    return "Holds reusable business logic or integration logic.";
                case "Model/Schema":
                    return "Defines persistent data shape or validation contracts.";
                case "Component":
                    return "Represents reusable UI behavior.";
                case "Page/View":
                    return "Represents a top-level screen or rendered page.";
                case "Style":
                    return "Defines presentation and styling behavior.";
                case "Data/Config":
                    return "Provides structured configuration or static data used by code.";
                case "Test":
                    return "Describes expected behavior or regression coverage.";
                default:
                    return "Relevant source code selected by the exporter.";
            }
        }

        private List<string> FindRelatedFiles(ScannedFile file, List<ScannedFile> allFiles)
        {
            var related = new List<string>();
            var comparison = StringComparison.OrdinalIgnoreCase;
            string baseName = Path.GetFileNameWithoutExtension(file.FileName);

            foreach (var import in file.Imports)
            {
                string normalizedImport = import.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                var match = allFiles.FirstOrDefault(candidate =>
                    candidate.RelativePath.EndsWith(normalizedImport, comparison) ||
                    candidate.RelativePath.EndsWith(normalizedImport + candidate.Extension, comparison) ||
                    Path.GetFileNameWithoutExtension(candidate.FileName).Equals(Path.GetFileNameWithoutExtension(normalizedImport), comparison));

                if (match != null && !related.Contains(match.RelativePath))
                {
                    related.Add(match.RelativePath);
                }
            }

            if (related.Count < 3)
            {
                foreach (var candidate in allFiles.Where(candidate =>
                    !candidate.RelativePath.Equals(file.RelativePath, comparison) &&
                    Path.GetFileNameWithoutExtension(candidate.FileName).IndexOf(baseName, comparison) >= 0))
                {
                    if (!related.Contains(candidate.RelativePath))
                    {
                        related.Add(candidate.RelativePath);
                    }

                    if (related.Count >= 3)
                    {
                        break;
                    }
                }
            }

            return related.Take(3).ToList();
        }

        private List<ScannedFile> OrderFiles(List<ScannedFile> files, ProjectInfo info, string exportMode)
        {
            switch (exportMode)
            {
                case "By Feature":
                    return files
                        .OrderBy(f => GetTopLevelFolder(f.RelativePath), StringComparer.OrdinalIgnoreCase)
                        .ThenBy(f => GetRolePriority(f.Role))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "By Layer":
                    return files
                        .OrderBy(f => GetRolePriority(f.Role))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "API First":
                    return files
                        .OrderBy(f => f.Endpoints.Any() ? 0 : 1)
                        .ThenBy(f => f.Role == "Controller" ? 0 : 1)
                        .ThenBy(f => GetRolePriority(f.Role))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "Flat (Original)":
                    return files
                        .OrderBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                case "Smart Ordering":
                default:
                    return files
                        .OrderBy(f => GetSmartPriority(f))
                        .ThenBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                        .ToList();
            }
        }

        private int GetSmartPriority(ScannedFile file)
        {
            if (file.Role == "Config") return 0;
            if (file.Role == "Entry Point") return 1;
            if (file.Role == "Model/Schema") return 2;
            if (file.Role == "Route") return 3;
            if (file.Role == "Controller") return 4;
            if (file.Role == "Service") return 5;
            if (file.Role == "Component" || file.Role == "Page/View") return 6;
            if (file.Role == "Source") return 7;
            if (file.Role == "Data/Config") return 8;
            if (file.Role == "Style") return 9;
            if (file.Role == "Test") return 10;
            return 11;
        }

        private int GetRolePriority(string role)
        {
            switch (role)
            {
                case "Route": return 0;
                case "Controller": return 1;
                case "Service": return 2;
                case "Model/Schema": return 3;
                case "Component": return 4;
                case "Page/View": return 5;
                case "Config": return 6;
                case "Entry Point": return 7;
                case "Source": return 8;
                case "Data/Config": return 9;
                case "Style": return 10;
                case "Test": return 11;
                default: return 12;
            }
        }

        private string GetTopLevelFolder(string relativePath)
        {
            var parts = relativePath.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 1 ? parts[0] : "Root";
        }

        private string GetSaveFilePath()
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Markdown Files|*.md|Text Files|*.txt|All Files|*.*";
                saveDialog.DefaultExt = "md";
                saveDialog.Title = "Save exported code files";
                saveDialog.OverwritePrompt = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    return saveDialog.FileName;
                }
            }

            return null;
        }

        private int EstimateTokens(int characterCount)
        {
            return Math.Max(1, characterCount / 4);
        }

        private string GetRelativePath(string rootPath, string fullPath)
        {
            if (!rootPath.EndsWith(Path.DirectorySeparatorChar.ToString()) &&
                !rootPath.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
            {
                rootPath += Path.DirectorySeparatorChar;
            }

            Uri rootUri = new Uri(rootPath);
            Uri fileUri = new Uri(fullPath);
            return Uri.UnescapeDataString(rootUri.MakeRelativeUri(fileUri).ToString()).Replace('/', Path.DirectorySeparatorChar);
        }

        private string[] GetLines(string content)
        {
            return content.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        }

        private string JoinOrPlaceholder(IEnumerable<string> values, string separator)
        {
            var materialized = values.Where(v => !string.IsNullOrWhiteSpace(v)).Take(6).ToList();
            return materialized.Count == 0 ? "(none)" : string.Join(separator, materialized);
        }

        private string EscapeTable(string value)
        {
            return value.Replace("|", "\\|");
        }

        private string GetLanguageTag(string extension)
        {
            switch (extension)
            {
                case ".js": return "javascript";
                case ".jsx": return "jsx";
                case ".ts": return "typescript";
                case ".tsx": return "tsx";
                case ".cs": return "csharp";
                case ".java": return "java";
                case ".py": return "python";
                case ".css": return "css";
                case ".html": return "html";
                case ".json": return "json";
                default: return string.Empty;
            }
        }

        private void cmbExportMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateExportModeDescription();
        }

        private void UpdateExportModeDescription()
        {
            if (lblExportModeDesc == null || cmbExportMode == null)
            {
                return;
            }

            switch (cmbExportMode.SelectedItem?.ToString())
            {
                case "Smart Ordering":
                    lblExportModeDesc.Text =
                        "Builds an AI-friendly reading order with config, entry points, architecture files, and implementation grouped first.\n" +
                        "Best for: Whole-project AI analysis with richer context and less noise.";
                    break;

                case "By Feature":
                    lblExportModeDesc.Text =
                        "Groups files by top-level feature folders while still adding manifest and per-file context.\n" +
                        "Best for: Feature-specific AI debugging and focused review.";
                    break;

                case "By Layer":
                    lblExportModeDesc.Text =
                        "Groups files by architecture layer such as routes, controllers, services, and models.\n" +
                        "Best for: Understanding data flow and backend structure.";
                    break;

                case "API First":
                    lblExportModeDesc.Text =
                        "Prioritizes files that define endpoints, then moves into controllers and related logic.\n" +
                        "Best for: API review, docs, and backend handoff to AI tools.";
                    break;

                case "Flat (Original)":
                    lblExportModeDesc.Text =
                        "Exports files alphabetically with the new manifest and context sections but without smart reordering.\n" +
                        "Best for: Minimal ordering assumptions.";
                    break;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
        private void chkJava_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_2(object sender, EventArgs e) { }
        private void chkNodeModules_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_3(object sender, EventArgs e) { }
        private void checkBox1_CheckedChanged_4(object sender, EventArgs e) { }
    }

    public class ProjectInfo
    {
        public string RootPath { get; set; }
        public int TotalFiles { get; set; }
        public int TotalLines { get; set; }
        public Dictionary<string, int> FilesByType { get; set; }
        public List<string> DetectedTechnologies { get; set; }
        public List<ApiEndpoint> ApiEndpoints { get; set; }
        public List<string> EntryPoints { get; set; }
        public Dictionary<string, int> ProjectStructure { get; set; }
    }

    public class ApiEndpoint
    {
        public string Method { get; set; }
        public string Path { get; set; }
        public string File { get; set; }
        public string Controller { get; set; }
        public string Middleware { get; set; }
    }

    public class ScannedFile
    {
        public string FullPath { get; set; }
        public string RelativePath { get; set; }
        public string Extension { get; set; }
        public string FileName { get; set; }
        public string DirectoryPath { get; set; }
        public string Content { get; set; }
        public int LineCount { get; set; }
        public int CharacterCount { get; set; }
        public string Role { get; set; }
        public List<string> Imports { get; set; }
        public List<string> Symbols { get; set; }
        public List<ApiEndpoint> Endpoints { get; set; }
        public bool IsEntryPoint { get; set; }
    }
}
```

### `JD-Code Exporter/JJ-REPO MIGRATION PLAN.md`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~7,519

```markdown
# JJ RepoPack — Linux Migration and Ultimate Feature Plan

> **Project origin:** JD-Code Exporter / AI Code Exporter Enhanced Edition  
> **Target evolution:** Linux-first AI-context builder for manual coding workflows  
> **Primary goal:** Help the developer export clean, structured, AI-ready repository context without relying on coding agents to directly edit the codebase.

---

## 1. Vision

JJ RepoPack is a Linux-first developer tool that scans a codebase, understands its structure, filters noise, tags important files, estimates AI context size, and exports clean Markdown packs for AI chat workflows.

It is **not** a coding agent.

It is a **repo-to-AI context builder** for developers who want to keep coding manually while still using AI effectively.

### Core philosophy

```txt
Code manually.
Export intelligently.
Ask AI clearly.
Stay in control.
```

The tool should support a workflow like this:

1. Developer writes code normally.
2. Developer runs JJ RepoPack on the project folder.
3. Tool scans, filters, tags, and organizes the repo.
4. Tool generates a clean Markdown context file.
5. Developer sends the Markdown file to an AI chat.
6. AI gives advice, debugging help, architecture review, or refactor plans.
7. Developer applies changes manually.

---

## 2. Why Migrate

The current project is useful but still a Windows-only prototype.

Current limitations:

- Built with **C# / .NET Framework 4.7.2 / WinForms**.
- Windows-only UI and runtime.
- All major business logic is inside one large `Form1.cs` file.
- No clean separation between UI, scanning, analysis, and export generation.
- No tests.
- No CI/CD.
- No README or proper documentation.
- Unused dependencies exist for DOCX, PDF, crypto, and graphics.
- Several dead UI controls and empty event handlers exist.
- No Linux packaging or cross-platform support.

The migration should not simply “port the UI.”

The migration should rebuild the project as a clean Linux-first tool with a reusable core engine.

---

## 3. Target Product Identity

Recommended name:

```txt
JJ RepoPack
```

Alternative names:

```txt
JJ CodePack
JJ Context Builder
JJ RepoState
JJ Exporter
JAKI Repo Lens
Repo-to-AI
```

Recommended command name:

```bash
jjx
```

Example usage:

```bash
jjx scan .
jjx export .
jjx export . --mode current-state
jjx export . --mode bug-report
jjx export . --budget 128k
jjx export . --changed
```

---

## 4. Recommended Linux Tech Stack

### Recommended stack

```txt
Language: C#
Runtime: .NET 8 or .NET 9
CLI: System.CommandLine or Spectre.Console
GUI: Avalonia UI
Packaging: AppImage, Flatpak, and .deb
Config format: TOML / JSON / YAML
Output formats: Markdown, TXT, JSON
```

### Why this stack

C# is the best migration path because the existing app is already written in C#.

Avalonia is recommended for the Linux GUI because it supports Linux, Windows, and macOS while keeping a desktop-app development model.

The CLI must come first. The GUI should be a wrapper over the same core engine.

### Possible alternatives

#### Rust + Tauri

Pros:

- Fast.
- Small binaries.
- Strong CLI ecosystem.
- Good for Linux-native tooling.

Cons:

- More rewrite effort.
- Existing C# logic cannot be reused directly.

#### Python + Qt

Pros:

- Fastest to prototype.
- Easy filesystem and text processing.

Cons:

- Packaging can be annoying.
- Less ideal for polished desktop distribution.

### Final recommendation

Use:

```txt
.NET 8/9 + Avalonia + CLI-first architecture
```

---

## 5. Target Architecture

The Linux version should be built around a clean core engine.

```txt
jj-repopack/
├── src/
│   ├── JJ.RepoPack.Core/
│   │   ├── Scanning/
│   │   ├── Filtering/
│   │   ├── Analysis/
│   │   ├── Tagging/
│   │   ├── Exporting/
│   │   ├── Tokenization/
│   │   ├── Templates/
│   │   ├── Security/
│   │   └── Models/
│   │
│   ├── JJ.RepoPack.Cli/
│   │   └── jjx command-line app
│   │
│   ├── JJ.RepoPack.Gui/
│   │   └── Avalonia Linux desktop app
│   │
│   └── JJ.RepoPack.Tests/
│       └── Unit and integration tests
│
├── templates/
│   ├── current_repo_state.md
│   ├── ai_context.md
│   ├── bug_report.md
│   ├── architecture_review.md
│   ├── refactor_plan.md
│   ├── security_audit.md
│   └── readme_generation.md
│
├── config/
│   ├── default_extensions.json
│   ├── default_excludes.json
│   └── framework_rules.json
│
├── docs/
│   ├── usage.md
│   ├── linux-install.md
│   ├── export-modes.md
│   └── architecture.md
│
├── packaging/
│   ├── appimage/
│   ├── flatpak/
│   └── deb/
│
├── .github/workflows/
│   └── ci.yml
│
├── README.md
├── LICENSE
├── CHANGELOG.md
└── .gitignore
```

---

## 6. Core Modules

### 6.1 Scanner

Responsible for recursively scanning the selected project folder.

Responsibilities:

- Walk the project directory safely.
- Detect files.
- Detect file extensions.
- Detect extension groups.
- Avoid excluded directories.
- Avoid binary files.
- Avoid files that are too large.
- Respect `.jjignore`.
- Respect `.gitignore` optionally.
- Detect symlinks and avoid unsafe traversal.

Suggested class names:

```txt
RepositoryScanner
ScanOptions
ScanResult
FileDiscoveryResult
TextFileDetector
```

---

### 6.2 File Type Registry

Instead of starting with hard-coded checkboxes, the tool should first scan the folder and detect readable file groups.

The source code should contain a default array or registry of coding-related file types.

Example groups:

```txt
Source code:
.c, .h, .cpp, .hpp, .cc, .cxx
.cs
.java
.kt, .kts
.go
.rs
.py
.rb
.php
.swift
scala

Web frontend:
.js, .jsx
.ts, .tsx
.html
.css
.scss, .sass
.vue
.svelte
astro

Backend/API:
.controller.ts
.service.ts
.module.ts
.route.ts
.middleware.ts
.schema.ts
.resolver.ts

Config:
.json
.yaml, .yml
.toml
.ini
.editorconfig
.env.example

Docs:
.md
.txt
.rst
.adoc

Build and package:
Dockerfile
docker-compose.yml
Makefile
CMakeLists.txt
package.json
tsconfig.json
vite.config.*
next.config.*
tailwind.config.*
requirements.txt
pyproject.toml
Cargo.toml
go.mod
go.sum
pom.xml
build.gradle
settings.gradle
```

The GUI should display detected groups after scanning:

```txt
Detected file groups:
[✓] TypeScript       42 files
[✓] JavaScript       18 files
[✓] Markdown          9 files
[✓] JSON             14 files
[✓] CSS               6 files
[ ] Lock files        3 files
[ ] Generated files   8 files
```

The user can then check or uncheck file groups before export.

---

### 6.3 Exclusion Engine

Default excluded directories:

```txt
.git/
.svn/
.hg/
node_modules/
vendor/
dist/
build/
out/
target/
bin/
obj/
coverage/
.next/
.nuxt/
.cache/
.parcel-cache/
.vite/
.idea/
.vscode/
.vs/
__pycache__/
.pytest_cache/
.mypy_cache/
.gradle/
.mvn/
```

Default excluded files:

```txt
*.lock
*.min.js
*.min.css
*.map
*.generated.*
*.designer.cs
*.g.cs
*.g.i.cs
*.dll
*.exe
*.so
*.dylib
*.zip
*.tar
*.gz
*.png
*.jpg
*.jpeg
*.gif
*.webp
*.ico
*.pdf
*.docx
*.sqlite
*.db
```

The user should be able to override this using `.jjignore`.

---

### 6.4 `.jjignore`

Add a project-local ignore file similar to `.gitignore`.

Example:

```txt
# JJ RepoPack ignore file
node_modules/
dist/
build/
coverage/
.env
.env.*
*.lock
*.min.js
*.map
secrets/
private/
*.sqlite
*.db
```

Rules:

- `.jjignore` is used only for AI export.
- It should not replace `.gitignore`.
- The tool may optionally read `.gitignore` too.
- `.jjignore` should always take priority.

CLI:

```bash
jjx init
```

This creates:

```txt
.jjignore
.jjpack.json
```

---

## 7. Analyzer System

### 7.1 Deterministic analyzer first

The first version should not depend on an embedded AI model.

Use deterministic analysis based on:

- File path.
- File name.
- Extension.
- Imports.
- Exported symbols.
- Framework patterns.
- Function/class names.
- Config files.
- Folder names.

This makes the tool:

- Fast.
- Offline.
- Predictable.
- Testable.
- Reliable on weak machines.

---

### 7.2 File role tagging

Each file should receive role metadata.

Example roles:

```txt
EntryPoint
Controller
Route
Service
Repository
Model
Schema
DTO
Middleware
Component
Page
Layout
Hook
Utility
Config
Test
Script
Documentation
Stylesheet
BuildConfig
DatabaseMigration
Unknown
```

Example output:

```md
## src/users/users.controller.ts

Role: Controller  
Layer: API  
Purpose: Handles user-related HTTP requests.  
Importance: High  
Related files:
- src/users/users.service.ts
- src/users/dto/create-user.dto.ts
- src/users/entities/user.entity.ts
```

---

### 7.3 Framework detection

The tool should detect major frameworks and project types.

Supported detection targets:

```txt
Node.js
React
Next.js
Vue
Nuxt
Svelte
Angular
Express
NestJS
Django
Flask
FastAPI
Spring Boot
ASP.NET
Laravel
Ruby on Rails
Go modules
Rust Cargo
CMake C/C++
Dockerized project
PostgreSQL usage
Prisma usage
Drizzle usage
TypeORM usage
Tailwind CSS usage
```

Detection sources:

- `package.json`
- `requirements.txt`
- `pyproject.toml`
- `pom.xml`
- `build.gradle`
- `Cargo.toml`
- `go.mod`
- imports
- folder structure
- file names
- config files

---

### 7.4 API surface detection

Detect routes and endpoints from common frameworks.

Initial support:

```txt
Express.js
NestJS
FastAPI
Flask
Spring Boot
ASP.NET controllers
Laravel routes
```

Output example:

```md
# API Surface

| Method | Path | File | Handler |
| --- | --- | --- | --- |
| GET | /users | src/users/users.controller.ts | findAll |
| POST | /users | src/users/users.controller.ts | create |
```

---

### 7.5 Symbol extraction

Extract:

```txt
classes
functions
interfaces
types
enums
components
hooks
services
controllers
exports
```

This should initially use regex heuristics but be designed so AST parsers can be added later.

Possible future AST support:

```txt
Tree-sitter
Roslyn for C#
TypeScript compiler API
Python ast module equivalent through external analyzer
```

---

## 8. Optional Local Model System

### 8.1 Do not require a model

The app must work without any local model.

AI-assisted organization should be optional.

### 8.2 Why not embed the model inside source code

A small LLM should not literally live inside the source code.

Reasons:

- Even small models can be hundreds of MB to several GB.
- It bloats the repository.
- It complicates licensing.
- It makes installation heavy.
- It makes the tool slower and less reliable.

Better approach:

```txt
Core app = small and reliable
Local model = optional plugin/provider
```

---

### 8.3 Supported local model providers

Potential integrations:

```txt
Ollama
llama.cpp
LM Studio local server
Custom OpenAI-compatible local endpoint
```

Suggested small models:

```txt
qwen2.5-coder:1.5b
qwen2.5-coder:3b
llama3.2:1b
smollm2
phi-mini-style models
```

Use cases:

- Summarize file purpose.
- Generate folder-level summaries.
- Improve role tagging.
- Generate architecture explanation.
- Clean up final Markdown sections.

Never use the local model for:

- File deletion.
- Automatic code modification.
- Secret handling.
- Security-critical decisions.

---

### 8.4 Model fallback behavior

If the local model fails:

- Export should still complete.
- Tool should fall back to deterministic summaries.
- User should see a warning, not a crash.

Example:

```txt
Local model unavailable. Continuing with rule-based analysis.
```

---

## 9. Export Modes

The tool should support multiple export modes.

### 9.1 Current Repo State

Best for:

```txt
Understand this entire project.
```

Includes:

- Project summary.
- Stack detection.
- Architecture summary.
- File manifest.
- Entry points.
- API surface.
- Important configs.
- Per-file metadata.
- Selected source code.

Output:

```txt
CURRENT_REPO_STATE.md
```

---

### 9.2 AI Chat Context Export

Best for:

```txt
Give this to ChatGPT/Claude/Gemini for general help.
```

Includes:

- Short repo overview.
- Suggested AI prompt.
- Relevant file map.
- Important source files.
- Token-optimized structure.

Output:

```txt
AI_CONTEXT_EXPORT.md
```

---

### 9.3 Bug Report Context

Best for:

```txt
Help me debug this issue.
```

User can provide:

- Error message.
- Related folders.
- Related files.
- Runtime command.
- Recent changes.

Includes:

- Error block.
- Likely related files.
- Config files.
- Logs if selected.
- Dependency files.

Output:

```txt
BUG_REPORT_CONTEXT.md
```

---

### 9.4 Architecture Review

Best for:

```txt
Review my project structure and architecture.
```

Includes:

- Folder tree.
- Layer map.
- Dependency map.
- File roles.
- Entry points.
- Service/controller/model layout.
- Project health notes.

Output:

```txt
ARCHITECTURE_REVIEW_PACK.md
```

---

### 9.5 Refactor Planning Pack

Best for:

```txt
Help me refactor safely without directly editing files.
```

Includes:

- Current structure.
- Large files.
- Duplicated patterns.
- God classes/files.
- Risky areas.
- Suggested refactor targets.

Output:

```txt
REFACTOR_PLANNING_PACK.md
```

---

### 9.6 README Generator Pack

Best for:

```txt
Generate or improve project documentation.
```

Includes:

- Project purpose.
- Stack.
- Installation clues.
- Run commands.
- Config files.
- Folder structure.
- Main features.

Output:

```txt
README_GENERATION_PACK.md
```

---

### 9.7 API Surface Export

Best for:

```txt
Document backend endpoints.
```

Includes:

- Detected endpoints.
- Controllers/routes.
- DTOs/schemas.
- Middleware.
- Auth-related files.
- API config.

Output:

```txt
API_SURFACE_EXPORT.md
```

---

### 9.8 Frontend Component Map

Best for:

```txt
Understand a frontend app.
```

Includes:

- Pages.
- Components.
- Layouts.
- Hooks.
- Stores.
- Styles.
- Routes.
- API clients.

Output:

```txt
FRONTEND_COMPONENT_MAP.md
```

---

### 9.9 Test Gap Report

Best for:

```txt
Find what needs tests.
```

Includes:

- Source files.
- Existing test files.
- Untested important files.
- Suggested test targets.
- Critical flows.

Output:

```txt
TEST_GAP_REPORT.md
```

---

### 9.10 Minimal Context Pack

Best for:

```txt
Fit into smaller AI context windows.
```

Includes:

- Repo summary.
- File tree.
- Most important files only.
- No low-priority files.
- No generated files.

Output:

```txt
MINIMAL_CONTEXT_PACK.md
```

---

## 10. Token Budget System

Add token budget modes.

```txt
Tiny:       8k tokens
Small:     32k tokens
Medium:    128k tokens
Large:     300k tokens
Unlimited: no cap
```

When the repo exceeds the budget, the tool should prioritize files based on importance.

Priority order:

```txt
1. README and docs
2. Build/package/config files
3. Entry points
4. Routes/controllers
5. Services/business logic
6. Models/schemas/database files
7. Frontend pages/layouts
8. Components/hooks
9. Tests
10. Utilities
11. Low-priority styles/assets
```

The exporter should show:

```txt
Estimated tokens: 142,000
Selected budget: 128,000
Included files: 84
Skipped files: 17
Reason: token budget exceeded
```

---

## 11. File Importance Scoring

Each file should receive an importance score.

Suggested scoring:

```txt
100 - main entry point
95  - package/build config
90  - controller/router/API handler
85  - service/business logic
80  - model/schema/database entity
75  - auth/security middleware
70  - framework config
65  - frontend page/layout
60  - reusable component
55  - hook/store/state manager
50  - important utility
40  - test file
30  - documentation
20  - generated/minified/low-priority file
0   - excluded file
```

Example:

```md
| File | Role | Importance | Reason |
| --- | --- | --- | --- |
| src/main.ts | EntryPoint | 100 | Application bootstrap file |
| src/users/users.controller.ts | Controller | 90 | Defines user API routes |
| src/users/users.service.ts | Service | 85 | Contains user business logic |
```

---

## 12. Repo Map Output

Generate a machine-readable repo map.

Output file:

```txt
repo-map.json
```

Example:

```json
{
  "projectName": "example-project",
  "detectedStack": ["NestJS", "PostgreSQL", "Prisma"],
  "entryPoints": ["src/main.ts"],
  "fileCount": 128,
  "layers": {
    "controllers": [],
    "services": [],
    "models": [],
    "config": [],
    "tests": []
  },
  "exports": {
    "lastMode": "current-state",
    "estimatedTokens": 128000
  }
}
```

Benefits:

- Faster future exports.
- Easier GUI previews.
- Easier debugging.
- Can be used by other tools later.

---

## 13. Suggested AI Prompt Section

Every Markdown export should include a ready-made AI prompt.

Example:

```md
# Suggested AI Prompt

You are reviewing this repository using the exported context below.

First, understand the project structure, detected stack, entry points, file manifest, and included source files.

Do not assume missing files exist.
If something is unclear, say what additional file or detail is needed.
Do not directly rewrite the whole project unless asked.
Focus on giving practical guidance that the developer can apply manually.
```

Different export modes should generate different prompts.

Example for bug report:

```md
# Suggested AI Prompt

You are helping debug this project.
Use the error message, relevant files, dependency files, and detected architecture below.
Identify the most likely cause, explain why, and give a safe manual fix plan.
```

---

## 14. Export Templates

Add template-based exports instead of hard-coded Markdown generation.

Template examples:

```txt
current_repo_state.template.md
ai_context.template.md
bug_report.template.md
architecture_review.template.md
refactor_plan.template.md
security_audit.template.md
readme_generation.template.md
api_surface.template.md
frontend_component_map.template.md
test_gap_report.template.md
minimal_context.template.md
```

Benefits:

- Cleaner code.
- Easier to improve output formatting.
- Easier to add new export modes.
- Users can eventually customize templates.

---

## 15. Diff and Changed Files Mode

Add export mode for changed files.

CLI examples:

```bash
jjx export . --changed
jjx export . --changed-since HEAD~1
jjx export . --changed-since main
```

Use cases:

- Ask AI to review recent changes.
- Generate pull request context.
- Debug newly introduced issues.
- Avoid exporting the entire repo.

Output should include:

- Changed file list.
- Git diff summary.
- Full contents of changed files.
- Related important files.
- Suggested review prompt.

Output:

```txt
CHANGED_FILES_CONTEXT.md
```

---

## 16. Security and Secret Detection

Before export, detect potentially sensitive files and values.

Sensitive files:

```txt
.env
.env.*
*.pem
*.key
*.p12
*.pfx
firebase-admin.json
service-account.json
credentials.json
secrets.json
*.sqlite
*.db
```

Sensitive patterns:

```txt
API_KEY
SECRET
TOKEN
PASSWORD
PRIVATE_KEY
DATABASE_URL
JWT_SECRET
AWS_ACCESS_KEY_ID
AWS_SECRET_ACCESS_KEY
SUPABASE_SERVICE_ROLE_KEY
FIREBASE_PRIVATE_KEY
```

Default behavior:

- Exclude sensitive files.
- Warn the user.
- Allow manual override only with confirmation.

Example warning:

```txt
Potential secrets detected:
- .env
- config/firebase-admin.json
- DATABASE_URL in docker-compose.yml

These files were excluded from export.
```

---

## 17. Repo Health Report

Add optional repo health analysis.

Checks:

```txt
Missing README
Missing LICENSE
Missing .gitignore
Missing tests
Missing CI/CD
Build output committed
Large god files
Unused dependencies
Suspicious binaries
Too many generated files
No clear entry point
No package/build config found
```

Output example:

```md
# Repo Health Report

## Findings

| Severity | Finding | Recommendation |
| --- | --- | --- |
| High | No tests detected | Add unit tests for analyzer and export logic |
| Medium | Build output committed | Add bin/ and obj/ to .gitignore |
| Medium | Large god file detected | Split Form1.cs into services |
```

Output:

```txt
REPO_HEALTH_REPORT.md
```

---

## 18. Linux GUI Requirements

The GUI should be simple and practical.

### Main flow

```txt
1. Select project folder
2. Scan folder
3. Show detected file groups
4. Let user check/uncheck groups
5. Choose export mode
6. Choose token budget
7. Show preview summary
8. Export Markdown
```

### Main UI sections

```txt
Project Folder
Detected Stack
Detected File Groups
Exclusion Rules
Export Mode
Token Budget
Preview Summary
Export Button
Progress + Logs
```

### Preview summary

Before export, show:

```txt
Project: capstone-nest-backend
Detected stack: NestJS, TypeScript, PostgreSQL, Prisma
Files detected: 184
Files selected: 92
Estimated tokens: 126,000
Sensitive files excluded: 2
Output mode: Current Repo State
```

### GUI must support

- Dark mode.
- Resizable window.
- Search/filter file list.
- Check/uncheck file groups.
- Export location picker.
- Progress indicator.
- Cancel button.
- Logs panel.

---

## 19. CLI Requirements

The CLI should be powerful enough to use without the GUI.

### Commands

```bash
jjx scan <path>
jjx export <path>
jx init <path>
jjx config
jjx doctor
jjx templates list
jjx templates edit
```

Correct command should be:

```bash
jjx init <path>
```

### Export examples

```bash
jjx export .
jjx export . --mode current-state
jjx export . --mode bug-report
jjx export . --mode architecture-review
jjx export . --mode refactor-plan
jjx export . --budget 128k
jjx export . --include .ts,.tsx,.md
jjx export . --exclude tests,dist,node_modules
jjx export . --changed
jjx export . --output CURRENT_REPO_STATE.md
```

### CLI output example

```txt
JJ RepoPack
Scanning: /home/jethro/projects/app

Detected stack: NestJS, TypeScript, PostgreSQL, Prisma
Files found: 184
Files selected: 92
Estimated tokens: 126,000
Sensitive files excluded: 2

Export written to: CURRENT_REPO_STATE.md
Repo map written to: repo-map.json
```

---

## 20. Configuration

Project config file:

```txt
.jjpack.json
```

Example:

```json
{
  "defaultMode": "current-state",
  "defaultBudget": "128k",
  "respectGitignore": true,
  "includeExtensions": [".ts", ".tsx", ".js", ".json", ".md"],
  "excludePatterns": ["node_modules/", "dist/", "*.lock"],
  "sensitiveFileExclusion": true,
  "localModel": {
    "enabled": false,
    "provider": "ollama",
    "model": "qwen2.5-coder:1.5b"
  }
}
```

Global config file:

```txt
~/.config/jj-repopack/config.json
```

---

## 21. Testing Plan

Add tests from the start.

### Unit tests

Test these modules:

```txt
TextFileDetector
RepositoryScanner
IgnoreMatcher
FileTypeRegistry
TechnologyDetector
FileRoleClassifier
ApiRouteExtractor
SymbolExtractor
TokenEstimator
MarkdownExporter
SecretDetector
```

### Integration tests

Create sample repos:

```txt
test-repos/
├── nextjs-app/
├── nestjs-api/
├── flask-api/
├── spring-boot-api/
├── c-project/
├── rust-project/
└── mixed-monorepo/
```

Test:

- Correct files are included.
- Junk files are excluded.
- Stack detection works.
- Export output is stable.
- Token budgets are respected.
- Secrets are excluded.

---

## 22. CI/CD Plan

Use GitHub Actions.

Checks:

```txt
Build core
Build CLI
Run tests
Run formatter
Run lint/static analysis
Package Linux build
Upload artifact
```

Basic workflow:

```yaml
name: CI

on:
  push:
  pull_request:

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'
      - run: dotnet restore
      - run: dotnet build --configuration Release --no-restore
      - run: dotnet test --configuration Release --no-build
```

---

## 23. Packaging Plan

Linux packaging targets:

```txt
AppImage
Flatpak
.deb package
portable tar.gz
```

Initial priority:

```txt
1. Portable CLI binary
2. AppImage GUI
3. .deb package
4. Flatpak
```

Install examples:

```bash
chmod +x jjx
sudo mv jjx /usr/local/bin/jjx
```

For GUI:

```bash
chmod +x JJ-RepoPack.AppImage
./JJ-RepoPack.AppImage
```

---

## 24. Migration Strategy From Current App

Do not migrate by copying the WinForms app directly.

Migrate in layers.

### Step 1: Create new solution

```bash
dotnet new sln -n JJ.RepoPack
```

Projects:

```bash
dotnet new classlib -n JJ.RepoPack.Core
dotnet new console -n JJ.RepoPack.Cli
dotnet new xunit -n JJ.RepoPack.Tests
```

Add GUI later:

```bash
dotnet new avalonia.app -n JJ.RepoPack.Gui
```

---

### Step 2: Extract models

Create:

```txt
ScannedFile.cs
ProjectInfo.cs
ApiEndpoint.cs
DetectedTechnology.cs
ExportOptions.cs
ScanOptions.cs
```

---

### Step 3: Extract scanner

Move old recursive file collection into:

```txt
RepositoryScanner
FileFilter
IgnoreMatcher
TextFileDetector
```

---

### Step 4: Extract analyzer

Move old regex logic into:

```txt
ImportExtractor
SymbolExtractor
ApiRouteExtractor
TechnologyDetector
FileRoleClassifier
```

---

### Step 5: Extract exporter

Move Markdown generation into:

```txt
MarkdownExportBuilder
TemplateRenderer
ExportManifestBuilder
```

---

### Step 6: Build CLI

Build CLI around the core engine before building GUI.

---

### Step 7: Build GUI

Avalonia GUI calls the same core services as the CLI.

---

### Step 8: Add optional model integration

Only after deterministic mode is stable.

---

## 25. What to Avoid

Avoid these mistakes:

```txt
Do not make it a coding agent.
Do not let it automatically edit source files.
Do not make local AI required.
Do not bury logic inside the GUI.
Do not blindly export every file.
Do not include secrets by default.
Do not ignore token budget issues.
Do not skip tests.
Do not keep unused dependencies.
Do not ship only a GUI without a CLI.
```

The key design rule:

```txt
Core first. CLI second. GUI third. AI optional.
```

---

## 26. Development Roadmap

### Phase 0 — Cleanup current repo

Goal: make the existing project safe and understandable before migration.

Tasks:

- Add `.gitignore`.
- Remove `bin/`, `obj/`, `.vs/`, and committed packages if they are in git.
- Remove unused NuGet packages.
- Remove dead event handlers.
- Remove or investigate mystery binaries.
- Add README.
- Save current repo state as migration reference.

---

### Phase 1 — Core engine MVP

Goal: build the reusable Linux-compatible engine.

Tasks:

- Create new .NET solution.
- Add Core project.
- Add models.
- Add scanner.
- Add default file type registry.
- Add exclusion engine.
- Add `.jjignore` support.
- Add text/binary detection.
- Add basic Markdown export.
- Add token estimation.
- Add tests.

Deliverable:

```txt
JJ.RepoPack.Core working with tests
```

---

### Phase 2 — CLI MVP

Goal: make the tool usable from terminal.

Tasks:

- Add `jjx scan`.
- Add `jjx export`.
- Add `jjx init`.
- Add export mode selection.
- Add token budget selection.
- Add output path option.
- Add terminal progress.
- Add warnings for secrets.

Deliverable:

```txt
jjx command works on Linux
```

---

### Phase 3 — Smart analysis

Goal: improve repo understanding.

Tasks:

- Add framework detection.
- Add file role tagging.
- Add importance scoring.
- Add API surface extraction.
- Add symbol extraction.
- Add related file detection.
- Add repo-map JSON output.

Deliverable:

```txt
Current Repo State export becomes highly useful
```

---

### Phase 4 — Export templates

Goal: support multiple AI use cases.

Tasks:

- Add template renderer.
- Add Current Repo State mode.
- Add AI Chat Context mode.
- Add Bug Report mode.
- Add Architecture Review mode.
- Add Refactor Planning mode.
- Add README Generator mode.
- Add API Surface mode.
- Add Frontend Component Map mode.
- Add Test Gap Report mode.
- Add Minimal Context mode.

Deliverable:

```txt
Multi-purpose AI context pack generator
```

---

### Phase 5 — Linux GUI

Goal: make the app easy to use visually.

Tasks:

- Create Avalonia GUI project.
- Add folder picker.
- Add scan button.
- Add detected file group panel.
- Add export mode selector.
- Add token budget selector.
- Add preview summary.
- Add export button.
- Add logs panel.
- Add cancel support.
- Add dark mode.

Deliverable:

```txt
Linux desktop app usable by non-terminal users
```

---

### Phase 6 — Optional local model

Goal: improve summaries without becoming dependent on AI.

Tasks:

- Add local model provider interface.
- Add Ollama provider.
- Add llama.cpp provider later.
- Add file summary generation.
- Add folder summary generation.
- Add architecture summary enhancement.
- Add model fallback behavior.

Deliverable:

```txt
Optional local AI-assisted organization
```

---

### Phase 7 — Packaging and release

Goal: distribute the Linux app properly.

Tasks:

- Produce portable CLI binary.
- Produce AppImage.
- Produce `.deb` package.
- Add release workflow.
- Add installation docs.
- Add screenshots.
- Add demo GIF/video.

Deliverable:

```txt
Installable Linux release
```

---

## 27. MVP Scope

The first usable version should include only the most important features.

### MVP must have

```txt
Linux-compatible core engine
CLI export command
Recursive scanner
Detected file type groups
Default coding file extension registry
Default excludes
.jjignore support
Markdown export
Current Repo State mode
AI Chat Context mode
Token estimate
Secret detection warnings
Basic framework detection
File role tagging
Repo map JSON
```

### MVP should not include yet

```txt
GUI
Local model
DOCX export
PDF export
AST parsing
Cloud sync
Automatic code editing
```

This keeps the project realistic and shippable.

---

## 28. Final Product Definition

JJ RepoPack should become:

```txt
A Linux-first repo context exporter that helps developers use AI chat effectively without surrendering control to coding agents.
```

Its strongest features should be:

```txt
Smart scanning
Readable file detection
File type selection
Noise exclusion
Secret protection
Project stack detection
File role tagging
Importance scoring
Token budgeting
Multiple AI export modes
Clean Markdown output
CLI-first workflow
Optional Linux GUI
Optional local model summaries
```

The tool wins if it makes this workflow easy:

```txt
jjx export . --mode current-state
```

Then the developer gets a clean Markdown file that can be sent to any AI chat.

---

## 29. One-Sentence Pitch

JJ RepoPack is a Linux-first tool that turns messy codebases into clean, structured, AI-ready Markdown context so developers can get high-quality AI help while still coding manually.
```

### `JD-Code Exporter/Program.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~136

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JD_Code_Exporter
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
```

### `JD-Code Exporter/Properties/AssemblyInfo.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~318

```csharp
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("JD-Code Exporter")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("JD-Code Exporter")]
[assembly: AssemblyCopyright("Copyright ©  2025")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("43f2f9d3-d241-46f1-adca-0e1a71c4a997")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version
//      Build Number
//      Revision
//
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
```

### `README.md`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~618

```markdown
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
```

### `src/JJ.RepoPack.Cli/Commands/DoctorCommand.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~614

```csharp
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
```

### `src/JJ.RepoPack.Cli/Commands/ExportCommand.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~843

```csharp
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
```

### `src/JJ.RepoPack.Cli/Commands/InitCommand.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~622

```csharp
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
```

### `src/JJ.RepoPack.Cli/Commands/ScanCommand.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~1,107

```csharp
using System;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using Spectre.Console;

namespace JJ.RepoPack.Cli.Commands;

public static class ScanCommand
{
    public static Command GetCommand()
    {
        var dirArg = new Argument<string>("directory", () => ".", "Target directory to scan");
        var noJjignoreOpt = new Option<bool>("--no-jjignore", "Ignore .jjignore file rules");
        var noGitignoreOpt = new Option<bool>("--no-gitignore", "Ignore .gitignore file rules");
        var includeOpt = new Option<string[]>("--include", "File extensions to include (e.g. .cs .ts)");

        var cmd = new Command("scan", "Scan a repository and display structure, stack, and token statistics");
        cmd.AddArgument(dirArg);
        cmd.AddOption(noJjignoreOpt);
        cmd.AddOption(noGitignoreOpt);
        cmd.AddOption(includeOpt);

        cmd.SetHandler(async (string dir, bool noJjignore, bool noGitignore, string[] include) =>
        {
            var targetDir = Path.GetFullPath(dir);
            if (!Directory.Exists(targetDir))
            {
                AnsiConsole.MarkupLine($"[red]Error:[/] Directory not found: {targetDir}");
                return;
            }

            var options = new ScanOptions
            {
                RootPath = targetDir,
                RespectJjignore = !noJjignore,
                RespectGitignore = !noGitignore
            };

            if (include != null && include.Length > 0)
            {
                foreach (var inc in include) options.IncludeExtensions.Add(inc);
            }

            var scanner = new RepositoryScanner(options);
            ProjectInfo info = null!;

            await AnsiConsole.Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync("[yellow]Scanning repository codebase...[/]", async ctx =>
                {
                    info = await scanner.ScanAsync();
                });

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[bold cyan]Project Scan Results:[/] {info.ProjectName}");
            AnsiConsole.MarkupLine($"[grey]Path:[/] {info.RootPath}");
            AnsiConsole.WriteLine();

            // Stats Table
            var statsTable = new Table().Border(TableBorder.Rounded);
            statsTable.AddColumn("Metric");
            statsTable.AddColumn("Value");
            statsTable.AddRow("Total Files Included", $"[bold green]{info.TotalFiles:N0}[/]");
            statsTable.AddRow("Total Lines of Code", $"[bold green]{info.TotalLines:N0}[/]");
            statsTable.AddRow("Total Characters", $"{info.TotalCharacters:N0}");
            statsTable.AddRow("Estimated AI Tokens", $"[bold yellow]~{info.EstimatedTokens:N0}[/]");
            statsTable.AddRow("Excluded Secret Files", $"[bold red]{info.ExcludedSensitiveFiles.Count}[/]");
            AnsiConsole.Write(statsTable);
            AnsiConsole.WriteLine();

            // Types Table
            if (info.FilesByType.Count > 0)
            {
                var typeTable = new Table().Border(TableBorder.Simple);
                typeTable.AddColumn("File Category");
                typeTable.AddColumn("Count");
                foreach (var kvp in info.FilesByType.OrderByDescending(k => k.Value))
                {
                    typeTable.AddRow($"[cyan]{kvp.Key}[/]", $"{kvp.Value:N0}");
                }
                AnsiConsole.Write(typeTable);
                AnsiConsole.WriteLine();
            }

            if (info.ExcludedSensitiveFiles.Count > 0)
            {
                AnsiConsole.MarkupLine("[bold red]🔒 Excluded Sensitive Files (Secrets Detected):[/]");
                foreach (var sec in info.ExcludedSensitiveFiles.Take(5))
                {
                    AnsiConsole.MarkupLine($"  - [grey]{sec}[/]");
                }
                if (info.ExcludedSensitiveFiles.Count > 5)
                {
                    AnsiConsole.MarkupLine($"  - [grey]...and {info.ExcludedSensitiveFiles.Count - 5} more.[/]");
                }
                AnsiConsole.WriteLine();
            }

            AnsiConsole.MarkupLine($"[grey]Tip: Use [/][bold cyan]jjx export . --budget 128k[/][grey] to generate a context pack.[/]");
        }, dirArg, noJjignoreOpt, noGitignoreOpt, includeOpt);

        return cmd;
    }
}
```

### `src/JJ.RepoPack.Cli/Program.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~163

```csharp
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
        rootCommand.AddCommand(DoctorCommand.GetCommand());

        return await rootCommand.InvokeAsync(args);
    }
}
```

### `src/JJ.RepoPack.Core/Exporting/MarkdownExporter.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~1,483

```csharp
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Tokenization;

namespace JJ.RepoPack.Core.Exporting;

public class MarkdownExporter
{
    private readonly ExportOptions _options;

    public MarkdownExporter(ExportOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public Task<string> GenerateExportAsync(ProjectInfo info)
    {
        var (included, skipped, totalTokens) = TokenEstimator.FilterByBudget(info.Files, _options.TokenBudget);

        var sb = new StringBuilder();
        sb.AppendLine($"# {info.ProjectName} — Repository Context Export");
        sb.AppendLine();
        sb.AppendLine($"> **Export Mode:** {_options.ExportMode}  ");
        sb.AppendLine($"> **Generated:** {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC  ");
        sb.AppendLine($"> **Files Included:** {included.Count} / {info.TotalFiles} ({skipped.Count} skipped due to token budget)  ");
        sb.AppendLine($"> **Estimated Tokens:** {totalTokens:N0} (Budget: {_options.TokenBudget})");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        // 1. Executive Summary & Stack
        sb.AppendLine("## 1. Project Overview & Detected Stack");
        sb.AppendLine();
        if (info.DetectedTechnologies.Count > 0)
        {
            sb.AppendLine("| Technology | Category | Evidence |");
            sb.AppendLine("| --- | --- | --- |");
            foreach (var tech in info.DetectedTechnologies)
            {
                sb.AppendLine($"| **{tech.Name}** | {tech.Category} | `{tech.Evidence}` |");
            }
        }
        else
        {
            sb.AppendLine("*No specific frameworks detected; standard source codebase.*");
        }
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        // 2. File Manifest
        sb.AppendLine("## 2. File Manifest");
        sb.AppendLine();
        sb.AppendLine("| File | Role | Lines | Tokens | Importance |");
        sb.AppendLine("| --- | --- | --- | --- | --- |");
        foreach (var file in included)
        {
            sb.AppendLine($"| `{file.RelativePath}` | {file.Role} | {file.LineCount:N0} | {file.EstimatedTokens:N0} | {file.ImportanceScore} |");
        }
        sb.AppendLine();
        if (skipped.Count > 0)
        {
            sb.AppendLine("### Skipped Files (Token Budget Exceeded)");
            foreach (var s in skipped)
            {
                sb.AppendLine($"- `{s.RelativePath}` ({s.Role}, {s.EstimatedTokens:N0} tokens)");
            }
            sb.AppendLine();
        }
        if (info.ExcludedSensitiveFiles.Count > 0)
        {
            sb.AppendLine("### Excluded Sensitive Files / Secrets");
            foreach (var s in info.ExcludedSensitiveFiles)
            {
                sb.AppendLine($"- 🔒 `{s}` (Excluded by SecretDetector)");
            }
            sb.AppendLine();
        }
        sb.AppendLine("---");
        sb.AppendLine();

        // 3. API Surface (if any)
        if (info.ApiEndpoints.Count > 0)
        {
            sb.AppendLine("## 3. Detected API Endpoints");
            sb.AppendLine();
            sb.AppendLine("| Method | Path | Handler | File |");
            sb.AppendLine("| --- | --- | --- | --- |");
            foreach (var ep in info.ApiEndpoints)
            {
                sb.AppendLine($"| **{ep.Method}** | `{ep.Path}` | `{ep.Handler}` | `{ep.File}` |");
            }
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
        }

        // 4. Source Files
        sb.AppendLine("## 4. Source Code Contents");
        sb.AppendLine();
        foreach (var file in included)
        {
            sb.AppendLine($"### `{file.RelativePath}`");
            sb.AppendLine();
            sb.AppendLine($"* **Role:** {file.Role} | **Importance:** {file.ImportanceScore} | **Tokens:** ~{file.EstimatedTokens:N0}");
            if (file.Symbols.Count > 0)
            {
                sb.AppendLine($"* **Symbols:** {string.Join(", ", file.Symbols.Take(10))}");
            }
            if (file.Imports.Count > 0)
            {
                sb.AppendLine($"* **Imports:** {string.Join(", ", file.Imports.Take(6))}");
            }
            sb.AppendLine();
            var lang = GetLanguageTag(file.Extension);
            sb.AppendLine($"```{lang}");
            sb.AppendLine(file.Content.TrimEnd());
            sb.AppendLine("```");
            sb.AppendLine();
        }

        return Task.FromResult(sb.ToString());
    }

    public async Task ExportToFileAsync(ProjectInfo info)
    {
        var markdown = await GenerateExportAsync(info);
        var outPath = Path.GetFullPath(_options.OutputPath);
        var dir = Path.GetDirectoryName(outPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        await File.WriteAllTextAsync(outPath, markdown, Encoding.UTF8);
    }

    private static string GetLanguageTag(string ext)
    {
        return ext.ToLowerInvariant() switch
        {
            ".cs" => "csharp",
            ".js" => "javascript",
            ".jsx" => "jsx",
            ".ts" => "typescript",
            ".tsx" => "tsx",
            ".py" => "python",
            ".java" => "java",
            ".go" => "go",
            ".rs" => "rust",
            ".rb" => "ruby",
            ".php" => "php",
            ".html" => "html",
            ".css" => "css",
            ".scss" => "scss",
            ".json" => "json",
            ".yaml" or ".yml" => "yaml",
            ".xml" => "xml",
            ".md" => "markdown",
            ".sh" => "bash",
            ".c" or ".h" => "c",
            ".cpp" or ".hpp" or ".cc" => "cpp",
            _ => "txt"
        };
    }
}
```

### `src/JJ.RepoPack.Core/Models/ApiEndpoint.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~85

```csharp
namespace JJ.RepoPack.Core.Models;

public class ApiEndpoint
{
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string File { get; set; } = string.Empty;
    public string Handler { get; set; } = string.Empty;
    public string Controller { get; set; } = string.Empty;
}
```

### `src/JJ.RepoPack.Core/Models/DetectedTechnology.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~59

```csharp
namespace JJ.RepoPack.Core.Models;

public class DetectedTechnology
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Evidence { get; set; } = string.Empty;
}
```

### `src/JJ.RepoPack.Core/Models/ExportOptions.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~113

```csharp
namespace JJ.RepoPack.Core.Models;

public class ExportOptions
{
    public string ExportMode { get; set; } = "current-state";
    public string TokenBudget { get; set; } = "unlimited"; // e.g. 8k, 32k, 128k, 300k, unlimited
    public string OutputPath { get; set; } = "CURRENT_REPO_STATE.md";
    public bool OnlyChangedFiles { get; set; }
    public string ChangedSinceRef { get; set; } = "HEAD~1";
    public bool IncludeLineNumbers { get; set; }
}
```

### `src/JJ.RepoPack.Core/Models/ProjectInfo.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~197

```csharp
using System.Collections.Generic;

namespace JJ.RepoPack.Core.Models;

public class ProjectInfo
{
    public string RootPath { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public int TotalFiles { get; set; }
    public int TotalLines { get; set; }
    public int TotalCharacters { get; set; }
    public int EstimatedTokens { get; set; }
    public Dictionary<string, int> FilesByType { get; set; } = new();
    public List<DetectedTechnology> DetectedTechnologies { get; set; } = new();
    public List<ApiEndpoint> ApiEndpoints { get; set; } = new();
    public List<string> EntryPoints { get; set; } = new();
    public List<ScannedFile> Files { get; set; } = new();
    public List<string> ExcludedSensitiveFiles { get; set; } = new();
}
```

### `src/JJ.RepoPack.Core/Models/ScannedFile.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~252

```csharp
using System;
using System.Collections.Generic;

namespace JJ.RepoPack.Core.Models;

public class ScannedFile
{
    public string FullPath { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string DirectoryPath { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int LineCount { get; set; }
    public int CharacterCount { get; set; }
    public int EstimatedTokens { get; set; }
    public string Role { get; set; } = "Unknown";
    public int ImportanceScore { get; set; } = 50;
    public bool IsEntryPoint { get; set; }
    public bool IsSensitive { get; set; }
    public List<string> Imports { get; set; } = new();
    public List<string> Symbols { get; set; } = new();
    public List<ApiEndpoint> Endpoints { get; set; } = new();
    public List<string> RelatedFiles { get; set; } = new();
}
```

### `src/JJ.RepoPack.Core/Models/ScanOptions.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~154

```csharp
using System.Collections.Generic;

namespace JJ.RepoPack.Core.Models;

public class ScanOptions
{
    public string RootPath { get; set; } = string.Empty;
    public bool RespectGitignore { get; set; } = true;
    public bool RespectJjignore { get; set; } = true;
    public HashSet<string> IncludeExtensions { get; set; } = new(System.StringComparer.OrdinalIgnoreCase);
    public HashSet<string> ExcludePatterns { get; set; } = new(System.StringComparer.OrdinalIgnoreCase);
    public bool ExcludeSensitiveFiles { get; set; } = true;
    public long MaxFileSize { get; set; } = 1024 * 1024; // 1 MB default limit
}
```

### `src/JJ.RepoPack.Core/Scanning/FileTypeRegistry.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~559

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

namespace JJ.RepoPack.Core.Scanning;

public static class FileTypeRegistry
{
    private static readonly Dictionary<string, string[]> Groups = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Source Code", new[] { ".c", ".h", ".cpp", ".hpp", ".cc", ".cxx", ".cs", ".java", ".kt", ".kts", ".go", ".rs", ".py", ".rb", ".php", ".swift", ".scala" } },
        { "Web Frontend", new[] { ".js", ".jsx", ".ts", ".tsx", ".html", ".css", ".scss", ".sass", ".vue", ".svelte", ".astro" } },
        { "Config", new[] { ".json", ".yaml", ".yml", ".toml", ".ini", ".editorconfig", ".env.example", ".xml" } },
        { "Docs", new[] { ".md", ".txt", ".rst", ".adoc" } },
        { "Build & Package", new[] { "Dockerfile", "docker-compose.yml", "Makefile", "CMakeLists.txt", "package.json", "tsconfig.json", "requirements.txt", "pyproject.toml", "Cargo.toml", "go.mod", "go.sum", "pom.xml", "build.gradle", "settings.gradle" } }
    };

    public static Dictionary<string, string[]> GetDefaultGroups() => Groups;

    public static HashSet<string> GetAllSupportedExtensions()
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var exts in Groups.Values)
        {
            foreach (var ext in exts)
            {
                if (ext.StartsWith("."))
                    set.Add(ext);
                else
                    set.Add("." + ext.Split('.').Last());
            }
        }
        return set;
    }

    public static string GetGroupForExtension(string ext)
    {
        if (!ext.StartsWith(".")) ext = "." + ext;
        foreach (var kvp in Groups)
        {
            if (kvp.Value.Contains(ext, StringComparer.OrdinalIgnoreCase))
                return kvp.Key;
        }
        return "Other";
    }

    public static bool IsKnownTextFile(string fileName)
    {
        var ext = System.IO.Path.GetExtension(fileName);
        if (string.IsNullOrEmpty(ext))
        {
            var name = System.IO.Path.GetFileName(fileName);
            return Groups["Build & Package"].Contains(name, StringComparer.OrdinalIgnoreCase);
        }
        return GetAllSupportedExtensions().Contains(ext);
    }
}
```

### `src/JJ.RepoPack.Core/Scanning/IgnoreMatcher.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~917

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JJ.RepoPack.Core.Scanning;

public class IgnoreMatcher
{
    private readonly HashSet<string> _ignorePatterns = new(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> DefaultExcludedDirs = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".svn", ".hg", "node_modules", "vendor", "dist", "build", "out", "target",
        "bin", "obj", "coverage", ".next", ".nuxt", ".cache", ".parcel-cache", ".vite",
        ".idea", ".vscode", ".vs", "__pycache__", ".pytest_cache", ".mypy_cache", ".gradle", ".mvn"
    };

    private static readonly string[] DefaultExcludedSuffixes = new[]
    {
        ".lock", ".min.js", ".min.css", ".map", ".designer.cs", ".g.cs", ".g.i.cs",
        ".dll", ".exe", ".so", ".dylib", ".zip", ".tar", ".gz", ".png", ".jpg", ".jpeg",
        ".gif", ".webp", ".ico", ".pdf", ".docx", ".sqlite", ".db", ".suo", ".user"
    };

    public IgnoreMatcher(string rootPath, bool respectJjignore = true, bool respectGitignore = true)
    {
        if (respectJjignore)
        {
            LoadIgnoreFile(Path.Combine(rootPath, ".jjignore"));
        }
        if (respectGitignore)
        {
            LoadIgnoreFile(Path.Combine(rootPath, ".gitignore"));
        }
    }

    private void LoadIgnoreFile(string filePath)
    {
        if (!File.Exists(filePath)) return;
        try
        {
            foreach (var line in File.ReadAllLines(filePath))
            {
                var trimmed = line.Trim();
                if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("#"))
                {
                    _ignorePatterns.Add(trimmed.Replace('\\', '/').TrimEnd('/'));
                }
            }
        }
        catch { /* ignore unreadable ignore files */ }
    }

    public void AddPattern(string pattern)
    {
        if (!string.IsNullOrWhiteSpace(pattern))
            _ignorePatterns.Add(pattern.Trim().Replace('\\', '/').TrimEnd('/'));
    }

    public bool IsExcludedDirectory(string dirName, string relativePath)
    {
        if (DefaultExcludedDirs.Contains(dirName)) return true;
        var normalizedRel = relativePath.Replace('\\', '/').Trim('/');
        foreach (var pat in _ignorePatterns)
        {
            if (pat.Equals(dirName, StringComparison.OrdinalIgnoreCase) ||
                normalizedRel.Equals(pat, StringComparison.OrdinalIgnoreCase) ||
                normalizedRel.StartsWith(pat + "/", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsExcludedFile(string fileName, string relativePath)
    {
        if (fileName.Contains(".generated.", StringComparison.OrdinalIgnoreCase)) return true;
        foreach (var suffix in DefaultExcludedSuffixes)
        {
            if (fileName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) return true;
        }

        var normalizedRel = relativePath.Replace('\\', '/').Trim('/');
        foreach (var pat in _ignorePatterns)
        {
            if (pat.StartsWith("*."))
            {
                var ext = pat.Substring(1);
                if (fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) return true;
            }
            else if (pat.Equals(fileName, StringComparison.OrdinalIgnoreCase) ||
                     normalizedRel.Equals(pat, StringComparison.OrdinalIgnoreCase) ||
                     normalizedRel.EndsWith("/" + pat, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}
```

### `src/JJ.RepoPack.Core/Scanning/RepositoryScanner.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~1,486

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Security;
using JJ.RepoPack.Core.Tokenization;

namespace JJ.RepoPack.Core.Scanning;

public class RepositoryScanner
{
    private readonly ScanOptions _options;

    public RepositoryScanner(ScanOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task<ProjectInfo> ScanAsync()
    {
        var root = Path.GetFullPath(_options.RootPath);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException($"Directory not found: {root}");

        var info = new ProjectInfo
        {
            RootPath = root,
            ProjectName = new DirectoryInfo(root).Name
        };

        var ignoreMatcher = new IgnoreMatcher(root, _options.RespectJjignore, _options.RespectGitignore);
        foreach (var pat in _options.ExcludePatterns)
        {
            ignoreMatcher.AddPattern(pat);
        }

        var candidateFiles = new List<string>();
        var sensitiveExcluded = new List<string>();

        void WalkDirectory(string currentDir)
        {
            try
            {
                var dirInfo = new DirectoryInfo(currentDir);
                if ((dirInfo.Attributes & FileAttributes.ReparsePoint) != 0) return; // ignore symlink loops

                foreach (var file in dirInfo.GetFiles())
                {
                    if ((file.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    if (file.Length > _options.MaxFileSize) continue;

                    var relPath = Path.GetRelativePath(root, file.FullName).Replace('\\', '/');
                    if (ignoreMatcher.IsExcludedFile(file.Name, relPath)) continue;

                    if (_options.ExcludeSensitiveFiles && SecretDetector.IsSensitiveFile(file.Name))
                    {
                        sensitiveExcluded.Add(relPath);
                        continue;
                    }

                    if (!FileTypeRegistry.IsKnownTextFile(file.Name)) continue;

                    if (_options.IncludeExtensions.Count > 0)
                    {
                        var ext = file.Extension;
                        if (!string.IsNullOrEmpty(ext) && !_options.IncludeExtensions.Contains(ext) &&
                            !_options.IncludeExtensions.Contains("." + ext.TrimStart('.')))
                        {
                            continue;
                        }
                    }

                    candidateFiles.Add(file.FullName);
                }

                foreach (var sub in dirInfo.GetDirectories())
                {
                    if ((sub.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    var relDir = Path.GetRelativePath(root, sub.FullName).Replace('\\', '/');
                    if (ignoreMatcher.IsExcludedDirectory(sub.Name, relDir)) continue;

                    WalkDirectory(sub.FullName);
                }
            }
            catch { /* ignore unreadable directories */ }
        }

        WalkDirectory(root);

        var scannedFiles = new List<ScannedFile>();
        var filesByType = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        var tasks = candidateFiles.Select(async fullPath =>
        {
            try
            {
                var content = await File.ReadAllTextAsync(fullPath);
                if (_options.ExcludeSensitiveFiles && SecretDetector.ContainsSensitiveContent(content))
                {
                    lock (sensitiveExcluded)
                    {
                        sensitiveExcluded.Add(Path.GetRelativePath(root, fullPath).Replace('\\', '/'));
                    }
                    return null;
                }

                var relPath = Path.GetRelativePath(root, fullPath).Replace('\\', '/');
                var fileName = Path.GetFileName(fullPath);
                var ext = Path.GetExtension(fullPath);
                var group = FileTypeRegistry.GetGroupForExtension(ext);

                var fileObj = new ScannedFile
                {
                    FullPath = fullPath,
                    RelativePath = relPath,
                    Extension = ext,
                    FileName = fileName,
                    DirectoryPath = Path.GetDirectoryName(relPath)?.Replace('\\', '/') ?? "",
                    Content = content,
                    LineCount = GetLineCount(content),
                    CharacterCount = content.Length,
                    EstimatedTokens = TokenEstimator.EstimateTokens(content)
                };

                return fileObj;
            }
            catch
            {
                return null;
            }
        });

        var results = await Task.WhenAll(tasks);
        foreach (var res in results)
        {
            if (res == null) continue;
            scannedFiles.Add(res);
            var group = FileTypeRegistry.GetGroupForExtension(res.Extension);
            if (!filesByType.ContainsKey(group)) filesByType[group] = 0;
            filesByType[group]++;
        }

        info.Files = scannedFiles.OrderBy(f => f.RelativePath).ToList();
        info.TotalFiles = info.Files.Count;
        info.TotalLines = info.Files.Sum(f => f.LineCount);
        info.TotalCharacters = info.Files.Sum(f => f.CharacterCount);
        info.EstimatedTokens = info.Files.Sum(f => f.EstimatedTokens);
        info.FilesByType = filesByType;
        info.ExcludedSensitiveFiles = sensitiveExcluded.OrderBy(p => p).ToList();

        return info;
    }

    private static int GetLineCount(string content)
    {
        if (string.IsNullOrEmpty(content)) return 0;
        int count = 1;
        foreach (char c in content)
        {
            if (c == '\n') count++;
        }
        return count;
    }
}
```

### `src/JJ.RepoPack.Core/Security/SecretDetector.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~376

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace JJ.RepoPack.Core.Security;

public static class SecretDetector
{
    private static readonly HashSet<string> SensitiveFileNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ".env", ".env.local", ".env.production", ".env.development",
        "firebase-admin.json", "service-account.json", "credentials.json", "secrets.json"
    };

    private static readonly string[] SensitiveExtensions = new[]
    {
        ".pem", ".key", ".p12", ".pfx", ".sqlite", ".db"
    };

    private static readonly Regex SensitivePatterns = new(
        @"(?:API_KEY|SECRET_KEY|PRIVATE_KEY|DATABASE_URL|JWT_SECRET|AWS_ACCESS_KEY_ID|AWS_SECRET_ACCESS_KEY|SUPABASE_SERVICE_ROLE_KEY|FIREBASE_PRIVATE_KEY)\s*[:=]\s*[""'][A-Za-z0-9_\-\+\/]{12,}[""']",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool IsSensitiveFile(string fileName)
    {
        if (SensitiveFileNames.Contains(fileName) || fileName.StartsWith(".env.", StringComparison.OrdinalIgnoreCase))
            return true;
        foreach (var ext in SensitiveExtensions)
        {
            if (fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public static bool ContainsSensitiveContent(string content)
    {
        if (string.IsNullOrEmpty(content)) return false;
        return SensitivePatterns.IsMatch(content);
    }
}
```

### `src/JJ.RepoPack.Core/Tokenization/TokenEstimator.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~532

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using JJ.RepoPack.Core.Models;

namespace JJ.RepoPack.Core.Tokenization;

public static class TokenEstimator
{
    public static int EstimateTokens(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        // Standard code estimation: ~4 chars per token
        return text.Length / 4;
    }

    public static int GetBudgetLimit(string budgetStr)
    {
        if (string.IsNullOrWhiteSpace(budgetStr) || budgetStr.Equals("unlimited", StringComparison.OrdinalIgnoreCase))
            return int.MaxValue;

        var clean = budgetStr.Trim().ToLowerInvariant();
        if (clean.EndsWith("k"))
        {
            if (int.TryParse(clean.Substring(0, clean.Length - 1), out int k))
                return k * 1000;
        }
        if (int.TryParse(clean, out int val))
            return val;

        return int.MaxValue;
    }

    public static (List<ScannedFile> Included, List<ScannedFile> Skipped, int TotalTokens) FilterByBudget(
        IEnumerable<ScannedFile> files, string budgetStr)
    {
        int limit = GetBudgetLimit(budgetStr);
        if (limit == int.MaxValue)
        {
            var list = files.ToList();
            int total = list.Sum(f => f.EstimatedTokens);
            return (list, new List<ScannedFile>(), total);
        }

        // Sort by ImportanceScore descending, then by path
        var sorted = files.OrderByDescending(f => f.ImportanceScore).ThenBy(f => f.RelativePath).ToList();
        var included = new List<ScannedFile>();
        var skipped = new List<ScannedFile>();
        int currentTokens = 0;

        foreach (var file in sorted)
        {
            if (currentTokens + file.EstimatedTokens <= limit)
            {
                included.Add(file);
                currentTokens += file.EstimatedTokens;
            }
            else
            {
                skipped.Add(file);
            }
        }

        // Re-sort included by path for clean export reading order
        return (included.OrderBy(f => f.RelativePath).ToList(), skipped, currentTokens);
    }
}
```

### `src/JJ.RepoPack.Tests/ScannerTests.cs`

* **Role:** Unknown | **Importance:** 50 | **Tokens:** ~1,058

```csharp
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JJ.RepoPack.Core.Models;
using JJ.RepoPack.Core.Scanning;
using JJ.RepoPack.Core.Security;
using JJ.RepoPack.Core.Tokenization;
using Xunit;

namespace JJ.RepoPack.Tests;

public class ScannerTests : IDisposable
{
    private readonly string _testDir;

    public ScannerTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "JJ_RepoPack_Test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_testDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDir))
        {
            try { Directory.Delete(_testDir, true); } catch { }
        }
    }

    [Fact]
    public void FileTypeRegistry_DetectsKnownFiles()
    {
        Assert.True(FileTypeRegistry.IsKnownTextFile("main.cs"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("app.ts"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("Dockerfile"));
        Assert.True(FileTypeRegistry.IsKnownTextFile("package.json"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("image.png"));
        Assert.False(FileTypeRegistry.IsKnownTextFile("app.exe"));
    }

    [Fact]
    public void SecretDetector_DetectsSensitiveFilesAndContent()
    {
        Assert.True(SecretDetector.IsSensitiveFile(".env"));
        Assert.True(SecretDetector.IsSensitiveFile(".env.local"));
        Assert.True(SecretDetector.IsSensitiveFile("id_rsa.pem"));
        Assert.True(SecretDetector.IsSensitiveFile("credentials.json"));
        Assert.False(SecretDetector.IsSensitiveFile("index.ts"));

        var safeContent = "const x = 42;";
        var secretContent = "const API_KEY = \"mock_sk_1234567890abcdef1234567890abcdef\";";

        Assert.False(SecretDetector.ContainsSensitiveContent(safeContent));
        Assert.True(SecretDetector.ContainsSensitiveContent(secretContent));
    }

    [Fact]
    public void TokenEstimator_FiltersByBudget()
    {
        var files = new[]
        {
            new ScannedFile { RelativePath = "a.cs", CharacterCount = 400, EstimatedTokens = 100, ImportanceScore = 100 },
            new ScannedFile { RelativePath = "b.cs", CharacterCount = 400, EstimatedTokens = 100, ImportanceScore = 50 },
            new ScannedFile { RelativePath = "c.cs", CharacterCount = 400, EstimatedTokens = 100, ImportanceScore = 10 }
        };

        var (included, skipped, totalTokens) = TokenEstimator.FilterByBudget(files, "250"); // 250 tokens budget
        Assert.Equal(2, included.Count);
        Assert.Single(skipped);
        Assert.Contains(included, f => f.RelativePath == "a.cs");
        Assert.Contains(included, f => f.RelativePath == "b.cs");
        Assert.Equal("c.cs", skipped.First().RelativePath);
    }

    [Fact]
    public async Task RepositoryScanner_ScansAndFiltersNoise()
    {
        // Setup test workspace
        var srcDir = Path.Combine(_testDir, "src");
        var nodeModules = Path.Combine(_testDir, "node_modules");
        Directory.CreateDirectory(srcDir);
        Directory.CreateDirectory(nodeModules);

        await File.WriteAllTextAsync(Path.Combine(srcDir, "main.cs"), "using System;\nclass Program { static void Main() {} }");
        await File.WriteAllTextAsync(Path.Combine(_testDir, "README.md"), "# Test Project");
        await File.WriteAllTextAsync(Path.Combine(_testDir, ".env"), "API_KEY=secret_123456789");
        await File.WriteAllTextAsync(Path.Combine(nodeModules, "index.js"), "console.log('noise');");

        var options = new ScanOptions
        {
            RootPath = _testDir,
            ExcludeSensitiveFiles = true
        };

        var scanner = new RepositoryScanner(options);
        var info = await scanner.ScanAsync();

        Assert.Equal(_testDir, info.RootPath);
        Assert.Equal(2, info.TotalFiles); // main.cs and README.md
        Assert.Contains(info.Files, f => f.FileName == "main.cs");
        Assert.Contains(info.Files, f => f.FileName == "README.md");
        Assert.DoesNotContain(info.Files, f => f.FileName == "index.js"); // node_modules excluded
        Assert.DoesNotContain(info.Files, f => f.FileName == ".env"); // secret excluded
        Assert.Single(info.ExcludedSensitiveFiles);
    }
}
```

