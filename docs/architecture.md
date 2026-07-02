# JJ RepoPack — System Architecture & Technical Design

JJ RepoPack (`jjx`) is engineered with a **"Core First, CLI Second, GUI Third, AI Optional"** architectural layering. This ensures maximum testability, cross-platform Linux compatibility, and zero code duplication between interfaces.

```mermaid
graph TD
    subgraph Interfaces ["Interface Layer"]
        CLI["JJ.RepoPack.Cli (jjx)
        Spectre.Console & System.CommandLine"]
        GUI["JJ.RepoPack.Gui
        Avalonia .NET 8 MVVM & CommunityToolkit"]
    end

    subgraph Core ["JJ.RepoPack.Core (Engine Library)"]
        Scanner["Scanning Engine
        RepositoryScanner & FileTypeRegistry"]
        Analysis["Smart Analysis
        FrameworkDetector, RoleClassifier & RouteExtractor"]
        Security["Security & Tokenization
        SecretDetector & TokenEstimator"]
        Export["Exporting Engine
        TemplateEngine & MarkdownExporter"]
        AI["Local AI Provider Layer
        ILocalModelProvider & OllamaProvider"]
    end

    CLI --> Core
    GUI --> Core
    Scanner --> Analysis
    Scanner --> Security
    Analysis --> Export
    Security --> Export
```

---

## 1. Core Engine (`JJ.RepoPack.Core`)
The core library contains all domain models and processing pipelines:
- **`RepositoryScanner`**: Parallel asynchronous filesystem scanner using `Task.WhenAll`. Respects `.jjignore` and `.gitignore` patterns while calculating character counts and token heuristics.
- **`SecretDetector`**: Scans file contents against known regex signatures (AWS keys, GitHub tokens, private SSH keys, JWT tokens) and automatically excludes sensitive files from context exports.
- **`FrameworkDetector`**: Analyzes file manifests (`package.json`, `.csproj`, `Cargo.toml`, `pyproject.toml`) and imports to classify web frameworks, UI libraries, and platforms.
- **`FileRoleClassifier` & `ImportanceScorer`**: Categorizes files into functional roles (`Entry Point`, `Controller/Handler`, `Model/Schema`, `Service/Logic`, `Test/Spec`) and assigns numerical priority scores (0–100) for budget filtering.
- **`TemplateEngine` & `MarkdownExporter`**: Renders 11 specialized markdown templates tailored for specific AI prompting scenarios.
- **`ILocalModelProvider`**: Optional local AI integration layer supporting offline Ollama instances with deterministic heuristic fallback.

## 2. Console Interface (`JJ.RepoPack.Cli`)
Built with `System.CommandLine` and `Spectre.Console`:
- Implements `jjx scan`, `jjx export`, `jjx init`, and `jjx doctor` commands.
- Renders vibrant terminal tables, status spinners, and diagnostic progress boxes.

## 3. Desktop GUI (`JJ.RepoPack.Gui`)
Built with Avalonia UI targeting .NET 8 on Linux desktop:
- Implements clean MVVM data binding via `CommunityToolkit.Mvvm`.
- Provides asynchronous folder selection, stack visualization badges, interactive tabbed previews, and 1-click clipboard export.
