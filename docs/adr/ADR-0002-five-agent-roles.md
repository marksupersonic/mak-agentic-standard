# ADR-0002: Start with five explicit agent roles

- **Status:** accepted
- **Date:** 2026-12-09
- **Decision owner:** Project owner
- **Approver:** Pending

## Context
The MVP needs clear separation of coordination, architecture, implementation, validation and review responsibilities.

## Decision
Start with Orchestrator, Architect, Developer, QA and Reviewer contracts.

## Alternatives considered
- One general-purpose agent: simpler, but concentrates permissions and removes independent review.
- Many specialist agents: more coordination and policy overhead before evidence of need.

## Consequences
Responsibilities and handoffs are explicit. Role count may change only with demonstrated need and an approved ADR.

## Security and reversibility
Separation of duties reduces self-approval risk but is not a security boundary by itself.

## Approval evidence
Approved by the project owner at the user's explicit request on 2026-12-09.
