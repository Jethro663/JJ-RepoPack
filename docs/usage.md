# JJ RepoPack — Usage Guide

JJ RepoPack (`jjx`) is a Linux-first AI-context builder designed for developer manual coding workflows. It inspects repositories, filters out build artifacts and secrets, and exports token-optimized Markdown context packs for LLMs.

## Philosophy
**"Code manually. Export intelligently. Ask AI clearly. Stay in control."**
JJ RepoPack does NOT write code or modify your repository autonomously. It generates clean, optimized context so you can copy/paste or attach accurate snapshots to external AI chats (ChatGPT, Claude, Gemini, local Ollama).

---

## 1. CLI Usage (`jjx`)

### Initialize Repository
Run `init` in any project root to create default `.jjignore` and `.jjpack.json` config files:
```bash
jjx init .
```

### Scan Repository
Scan a directory to view statistics, file counts, token estimates, and detected technologies:
```bash
jjx scan /path/to/repo
```

### Export Context Pack
Export your repository into an AI-ready markdown file:
```bash
jjx export . --mode ai-context --budget 128k --output CONTEXT_PACK.md
```

#### Available CLI Options:
- `--mode <mode>`: Export template (`current_repo_state`, `ai_context`, `bug_report`, `architecture_review`, `api_documentation`, etc.)
- `--budget <budget>`: Token limit (`8k`, `32k`, `128k`, `300k`, `unlimited`)
- `--output <path>`: Output markdown file path
- `--no-jjignore`: Ignore custom `.jjignore` rules
- `--no-gitignore`: Ignore standard `.gitignore` rules

### Diagnostics
Check system health, .NET runtime, and Git configuration:
```bash
jjx doctor
```

---

## 2. Desktop GUI Usage (`JJ.RepoPack.Gui`)

The Avalonia UI application provides a visual interface for inspecting and exporting context packs on Linux desktops:

1. **Launch GUI**:
   ```bash
   dotnet run --project src/JJ.RepoPack.Gui/JJ.RepoPack.Gui.csproj
   ```
2. **Select Repository**: Click **Browse...** or paste a repository directory path, then click **🔍 Scan Repo**.
3. **Inspect Codebase**:
   - **Left Panel**: View detected frameworks (e.g., ASP.NET Core, React, FastAPI), total token count, and excluded secret files.
   - **File Manifest**: Explore individual file roles (`Entry Point`, `Controller/Handler`, `Model/Schema`), importance scores, and estimated tokens.
4. **Generate Context Pack**:
   - Choose an **Export Mode** and **Token Budget** from the bottom toolbar.
   - Preview the generated markdown in real-time under the **👁 AI Context Preview** tab.
   - Click **📋 Copy Preview** to copy straight to your clipboard, or **💾 Export Context Pack** to save to disk.
