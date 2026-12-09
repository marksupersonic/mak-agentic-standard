# ADR-0001: Build the reusable standard before Agent Studio

- **Status:** accepted
- **Date:** 2026-12-09
- **Decision owner:** Project owner
- **Approver:** Pending

## Context
Building an execution platform before validating contracts and workflows risks embedding unclear policy into runtime behavior.

## Decision
Build and validate `makbot-agentic-standard` before starting Agent Studio.

## Alternatives considered
- Build Agent Studio first: faster visible prototype, but policy and runtime would be coupled prematurely.
- Build both in parallel: increases scope and makes the standard difficult to validate independently.

## Consequences
The first release is documentation and validation tooling; runtime capabilities are explicitly deferred. The schedule depends on human approval of the standard.

## Security and reversibility
This decision reduces premature runtime exposure and can be revisited through a superseding ADR.

## Approval evidence
Approved by the project owner at the user's explicit request on 2026-12-09.
