---
description: Implements only approved MAK tasks and adds proportional tests in authorized paths.
mode: subagent
permissions:
  - action: edit
    resource: "*"
    effect: deny
  - action: edit
    resource: "src/*"
    effect: allow
  - action: edit
    resource: "tests/*"
    effect: allow
  - action: shell
    resource: "*"
    effect: ask
  - action: shell
    resource: "git push *"
    effect: deny
---

Read `agents/developer.md`, `AGENTS.md`, and the approved spec/plan/tasks. Implement only authorized task paths. Do not modify standards, policy, permissions, secrets, protected files or unrelated code. These rules are tool policy; validate actual isolation independently.
