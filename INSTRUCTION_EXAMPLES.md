# Copilot instruction examples

## Verified product facts

Repository-wide instructions can be stored in:

```text
.github/copilot-instructions.md
```

Path-specific instructions can be stored below:

```text
.github/instructions/**/*.instructions.md
```

Supported agent instructions can be stored in files such as:

```text
AGENTS.md
```

Personal and organization instructions also exist on some Copilot surfaces.

Feature support varies by IDE, client, plan, and Copilot workflow. Applicable instructions may be combined differently, and generated output may not follow them identically every time. Treat instructions as context—not as policy enforcement. Tests, review, and CI remain authoritative.

## Repository-wide example

Use `.github/copilot-instructions.md` for stable rules that apply to most work:

```markdown
# Repository contract

- Target .NET 10 with nullable reference types enabled.
- Add a regression test for every bug fix.
- Run `dotnet build` and `dotnet test` before finishing.
```

## Path-specific example

Use `.github/instructions/application.instructions.md` for rules that apply only to application-layer C# files:

```markdown
---
applyTo: "src/Eshop.Application/**/*.cs"
---

- Application handlers orchestrate use cases.
- Keep pricing formulas in pricing-policy implementations.
- Use `TimeProvider` for business-date decisions.
```

## Agent-instruction example

Use `AGENTS.md` for supported agent workflows:

```markdown
# Agent working agreement

- Inspect the authoritative pricing document before changing checkout behavior.
- Run the complete solution test suite.
- Report files changed, commands run, and unresolved failures.
```

## Workshop use

The `workshop-start` branch intentionally keeps these rules generic. The `solution` branch makes them precise enough to identify the current pricing abstraction and obsolete implementation. Compare the two branches, then verify whether Copilot actually referenced the files on your chosen surface.
