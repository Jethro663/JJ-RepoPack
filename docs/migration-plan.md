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
