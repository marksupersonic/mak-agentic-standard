---
name: testing
description: Use to select or review risk-based tests for an approved software change.
---

# Skill: risk-based testing

Use when selecting or reviewing tests for a scoped change.

## Procedure
1. Map each acceptance criterion and important risk to an observable assertion.
2. Cover success, boundary and relevant failure behavior without duplicating implementation details.
3. Keep tests deterministic and isolate external state where practical.
4. Run the narrowest useful test set, then required broader gates.
5. Record exact results; distinguish `fail` from `blocked` and never mask either.

Do not equate test count or code coverage with behavioral confidence.
