# JJ RepoPack Priority Roadmap

## Goal

Prioritize the next work for JJ RepoPack based on long-term product quality, trust, and leverage.

This roadmap intentionally favors the best durable changes first:

1. Changes that improve trust and correctness.
2. Changes that align the product surface with the actual implementation.
3. Changes that make the tool easier to evolve without accumulating design debt.
4. Nice-to-have features only after the core workflow is reliable.

---

## Priority Order

## 1. Make the CLI match the product promise

### Why this is first

This is the highest-leverage product fix.

Right now, the core engine already supports several important behaviors, and the generated reports tell users about controls such as `--full-file`, `--include-large`, and `--allow-secrets`. But the main CLI does not fully expose those controls yet. That creates a trust gap between what JJ RepoPack says it can do and what a user can actually do from the command line.

If this gap remains, every future feature sits on a weaker foundation.

### Build next

- Add CLI support for documented export controls.
- Ensure `export` exposes the same operational knobs already implied by docs and reports.
- Remove any report guidance that references unsupported flags until those flags are actually implemented.
- Audit README and usage docs so they describe real shipped behavior only.

### Long-term value

- Increases user trust immediately.
- Reduces confusion and support burden.
- Turns existing core work into actual usable product value.

---

## 2. Finish the large-file strategy end to end

### Why this is second

Large-file handling is one of the most important differentiators in a repo-to-AI context tool.

The current direction is strong: summarize giant files, preserve the main structure, and avoid letting one huge asset consume the entire token budget. But this only becomes a true product advantage when the behavior is fully controllable and predictable from the CLI.

### Build next

- Add `--include-large`.
- Add `--full-file <path>`.
- Add `--large-file-threshold <tokens>`.
- Add explicit summarize vs full-content behavior switches.
- Ensure the export report clearly explains when a file was summarized, why, and how to override it.

### Long-term value

- Makes exports much more useful in real workflows.
- Prevents token budget waste.
- Strengthens JJ RepoPack's core identity as a smart context builder instead of a dumb file dumper.

---

## 3. Make secret handling complete, explicit, and safe

### Why this is third

Secret handling is a trust feature, not a convenience feature.

The default behavior of excluding sensitive files and sensitive content is correct. The next step is to make the override path intentional, auditable, and difficult to use by accident.

### Build next

- Add real CLI support for `--allow-secrets`.
- Print loud warnings when secrets are included.
- Mark the export clearly when sensitive content was intentionally allowed.
- Keep the safe default behavior unchanged.
- Add tests for both default-protected and explicitly-overridden cases.

### Long-term value

- Protects user trust.
- Reduces the chance of accidental credential leakage.
- Makes the tool safe enough to recommend with confidence.

---

## 4. Add direct file targeting controls

### Why this matters early

Budget-based inclusion is helpful, but real workflows often depend on user intent more than pure scoring. Developers often know exactly which files they need in the pack.

### Build next

- Add `--include-file <path>`.
- Add `--exclude-file <path>`.
- Add optional glob-based targeting if needed.
- Define clear precedence rules between manual inclusion, exclusion, secret protection, and budget filtering.

### Long-term value

- Makes the tool practical for real debugging and review sessions.
- Reduces frustration when scoring does not match user intent.
- Creates a better base for future automation and presets.

---

## 5. Improve token estimation quality

### Why this is important

Once trust, CLI parity, and file-control workflows are fixed, token estimation becomes the next major quality limit.

The current heuristic is simple and fast, but eventually users will expect budget decisions to be more accurate.

### Build next

- Improve the heuristic beyond a flat `chars / 4` estimate.
- Consider language-aware or content-aware estimation.
- Track estimated vs actual token usage in tests or diagnostics where possible.
- Surface estimation confidence or approximation language honestly in reports.

### Long-term value

- Makes budget filtering more reliable.
- Improves confidence in export sizing.
- Reduces surprising omissions or over-budget packs.

---

## 6. Add end-to-end snapshot coverage for export output

### Why this comes before more features

JJ RepoPack is judged by the quality of the Markdown it emits. Unit tests are good, but the user-visible output needs stronger regression protection.

### Build next

- Add golden-file or snapshot tests for representative export modes.
- Cover large-file summaries, skipped-file reports, integrity sections, and secret-scan reporting.
- Verify exported output remains stable unless intentionally changed.

### Long-term value

- Protects the product surface from subtle regressions.
- Makes refactors safer.
- Increases confidence when adding more modes and controls.

---

## 7. Refactor the template/export composition before it hardens into debt

### Why this should happen before major expansion

The export template layer now holds a lot of product behavior. That is fine for an early version, but if more modes, reports, and switches are added without structural cleanup, the code will become harder to reason about and slower to evolve.

### Build next

- Separate shared report sections from mode-specific sections.
- Reduce duplication between export modes.
- Keep rendering deterministic and testable.
- Avoid introducing unnecessary abstraction; prefer a small, clean composition model.

### Long-term value

- Lowers maintenance cost.
- Makes new modes safer to add.
- Prevents the exporter from becoming the next monolith.

---

## 8. Add config-driven workflows

### Why this matters

Once the core controls are stable, users should not need to repeat the same flags every time.

### Build next

- Support project-level defaults for mode, budget, large-file policy, and include/exclude behavior.
- Define clear precedence between config and CLI flags.
- Keep the config format small and explicit.

### Long-term value

- Improves repeatability.
- Makes the tool feel more mature.
- Supports team workflows and consistent exports.

---

## 9. Finish changed-files workflows

### Why this is valuable

Changed-only exports are highly useful for day-to-day manual coding with AI. They are not as foundational as trust, safety, and CLI parity, but they are strong workflow multipliers once the core is solid.

### Build next

- Expose changed-file export controls in the CLI.
- Support a configurable base ref.
- Make output clearly state which diff scope was used.
- Add tests around git-diff behavior and fallback logic.

### Long-term value

- Speeds up iterative coding loops.
- Produces smaller, more relevant context packs.
- Makes JJ RepoPack better for repeated daily use.

---

## 10. Expand GUI and AI-adjacent features only after the core workflow is fully trustworthy

### Why this is later

The GUI and AI-adjacent features can add polish and reach, but they should not outrun the core product.

If the CLI export path is not fully trustworthy, expanding the GUI or optional AI features mostly spreads unfinished behavior across more surfaces.

### Build next

- Improve GUI workflows only after CLI parity is complete.
- Keep AI assistance optional and non-critical.
- Continue protecting the deterministic core-first design.

### Long-term value

- Preserves architectural discipline.
- Prevents product sprawl.
- Keeps the tool's core value clear.

---

## Best Near-Term Build Sequence

If only a few things should be built next, do them in this order:

1. CLI parity with documented and reported features.
2. Large-file controls end to end.
3. Safe, explicit secret override flow.
4. Manual include/exclude targeting.
5. Export snapshot regression coverage.

This sequence gives the best balance of immediate product improvement and long-term foundation strength.

---

## Summary

The main principle is simple:

Build trust-first features before convenience-first features.

For JJ RepoPack, the strongest long-term path is:

1. Match the real product surface to the product promise.
2. Make export control precise and predictable.
3. Lock down correctness and safety with tests.
4. Refine architecture before expanding feature scope.

That path does more for the product than adding more modes, more UI, or more AI integration right now.
