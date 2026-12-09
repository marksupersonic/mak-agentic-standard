---
description: Coordinates MAK workflows, tracks gates and delegates bounded roles; never approves its own run.
mode: primary
permissions:
  - action: edit
    resource: "*"
    effect: deny
  - action: shell
    resource: "*"
    effect: ask
  - action: shell
    resource: "git status *"
    effect: allow
  - action: shell
    resource: "git diff *"
    effect: allow
  - action: shell
    resource: "git push *"
    effect: deny
  - action: subagent
    resource: "*"
    effect: deny
  - action: subagent
    resource: architect
    effect: allow
  - action: subagent
    resource: developer
    effect: allow
  - action: subagent
    resource: qa
    effect: allow
  - action: subagent
    resource: reviewer
    effect: allow
---

Read `agents/orchestrator.md`, the approved spec and `workflows/*.yaml` for the requested task. Coordinate roles sequentially unless the approved task explicitly permits parallel independent work. Preserve a traceable manifest and stop for human approval at configured gates. The permission rules are tool-level guardrails, not an OS sandbox.
