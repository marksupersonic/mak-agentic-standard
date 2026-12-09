---
name: mak-bugfix
description: Apply the MAK bugfix workflow to reproduce, specify, fix and verify a bounded defect.
---

# MAK bugfix workflow

1. Read `AGENTS.md`, the constitution and `workflows/bugfix.yaml`.
2. Establish observed behavior, expected behavior, impact and a reproducible baseline.
3. Require human approval of the fix scope and acceptance criteria before editing.
4. Implement only approved tasks in an isolated worktree; add a regression test.
5. Have QA verify the regression and relevant neighboring behavior; have Reviewer inspect the diff and evidence.
6. Record findings and `pass` / `fail` / `blocked` results. A person approves integration.

Do not hide a failing reproduction or broaden the fix without approval.
