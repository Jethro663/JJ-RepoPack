# JJ RepoPack — Specialized AI Export Modes

JJ RepoPack includes 11 specialized AI export templates in `TemplateEngine.cs`. When generating a context pack, files are filtered by token budget and formatted to emphasize relevant architectural layers.

| Export Mode | Focus Area | Best For |
| --- | --- | --- |
| `current_repo_state` | Complete codebase overview, manifest, API table, and source files. | General snapshots & backups. |
| `ai_context` | Prioritizes high-importance files (READMEs, entry points, core logic). | Day-to-day coding assistant chats. |
| `bug_report` | Focuses on entry points, controllers, services, and test specs. | Debugging errors & stack traces. |
| `architecture_review` | High-level system tree, data models, schemas, and API endpoints. | System design & code reviews. |
| `api_documentation` | HTTP routes, request/response models, and controllers. | Generating Swagger/OpenAPI or docs. |
| `onboarding_guide` | Explains project stack, directory tree, entry points, and readmes. | Onboarding new team members or AI. |
| `security_audit` | Authentication, routing, secrets excluded, and configuration files. | Security & vulnerability audits. |
| `refactor_planning` | Focuses on interface definitions, dependencies, and complex logic. | Planning large architectural refactors. |
| `test_generation` | Emphasizes services, controllers, and existing unit test patterns. | Prompting AI to write unit tests. |
| `migration_plan` | Highlights legacy dependencies, platform references, and target paths. | Upgrading legacy libraries or frameworks. |
| `performance_optimization`| Focuses on heavy loops, data structures, algorithms, and core logic. | Bottleneck analysis & profiling. |

---

## Token Budget Filtering
When an export mode is selected along with a budget (e.g. `128k`), JJ RepoPack orders all scanned files by their **Importance Score**:
1. `100`: `README.md` and primary documentation
2. `95`: Entry points (`Program.cs`, `main.py`, `index.ts`) and `ARCHITECTURE.md`
3. `90`: Build configuration (`package.json`, `.csproj`, `Cargo.toml`)
4. `85`: Controllers & API Handlers
5. `80`: Services & Core Logic
6. `75`: Data Models & Schemas
7. `70`: UI Components & Views
8. `40-60`: Tests and supporting code

Files are included sequentially until the token budget limit is reached. Any excluded files are listed in the summary so the AI knows they exist without wasting token capacity.
