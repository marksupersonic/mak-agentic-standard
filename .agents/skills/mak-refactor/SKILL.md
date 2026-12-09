---
name: mak-refactor
description: Apply the MAK refactoring workflow while preserving approved observable behavior.
---

# MAK refactoring workflow

1. Read `AGENTS.md`, the constitution and `workflows/refactoring.yaml`.
2. Capture the existing behavior and baseline tests before changing structure.
3. Get approval for scope, non-goals, behavior invariants and validation plan.
4. Implement small tasks in an isolated worktree; do not mix unrelated behavior changes.
5. Run baseline and new tests, review architecture impact, and report all deviations.
6. Stop on a changed observable behavior unless that behavior change is separately specified and approved.

The workflow is a portable prompt contract, not an executable orchestration engine.
