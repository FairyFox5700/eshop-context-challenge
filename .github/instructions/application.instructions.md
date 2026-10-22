---
applyTo: "src/Eshop.Application/**/*.cs"
---

# Application-layer guidance

- Application handlers orchestrate use cases.
- Keep persistence and user-interface concerns outside the application layer.
- Preserve public handler method signatures unless the task authorizes a breaking change.
- Run the relevant tests after changing a handler.

> Workshop note: these starting instructions are intentionally generic. Participants make them specific during Round 2.
