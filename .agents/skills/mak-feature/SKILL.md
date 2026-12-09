---
name: mak-feature
description: Run the MAK specification-first feature workflow from an approved spec through implementation, QA and human review.
---

# MAK feature workflow

1. Read `AGENTS.md`, `.specify/memory/constitution.md`, `workflows/feature.yaml` and the referenced approved spec/plan/tasks.
2. Stop if approval, scope or acceptance criteria are missing. Do not turn a draft into approval.
3. Execute the defined stages sequentially: Architect, Developer, QA, Reviewer, then human integration approval.
4. Use the relevant role contract in `agents/`; for a client without native subagents, perform one role at a time and keep role outputs separate.
5. Record each acceptance criterion and gate as `pass`, `fail` or `blocked`, with command and evidence.
6. Stop after three correction iterations or on a security concern; escalate to a person.

The skill describes a workflow; it does not itself enforce permissions or run an autonomous multi-agent pipeline.
