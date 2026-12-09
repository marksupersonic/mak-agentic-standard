# ADR-0004: Keep core contracts provider-independent

- **Status:** accepted
- **Date:** 2026-12-09
- **Decision owner:** Project owner
- **Approver:** Pending

## Context
The standard should be usable with Codex, GitHub Copilot and other compatible providers without tying policy to one vendor.

## Decision
Keep core roles, permissions, workflow semantics and evidence contracts provider-neutral; document provider adapters separately.

## Alternatives considered
- Bind the core to one provider: simpler initially, but creates lock-in.
- Avoid provider-specific examples entirely: maximally neutral, but harder to adopt.

## Consequences
Examples may be provider-specific, but must be labelled as adapters and must not redefine core policy.

## Security and reversibility
Each adapter needs separate permission and data-flow review before enabling tools.

## Approval evidence
Approved by the project owner at the user's explicit request on 2026-12-09.
