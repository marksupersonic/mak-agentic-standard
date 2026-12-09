# ADR-0003: Use Git and Markdown as the source of truth

- **Status:** accepted
- **Date:** 2026-12-09
- **Decision owner:** Project owner
- **Approver:** Pending

## Context
Specs, decisions, workflows and evidence need reviewable history and portability across providers.

## Decision
Use Git-tracked Markdown and declarative text artifacts as the source of truth for the standard and consumer project specifications.

## Alternatives considered
- Database-first management: enables dynamic querying but introduces runtime and migration requirements.
- Provider-specific project management: may improve native UX but reduces portability.

## Consequences
Changes are diffable and reviewable; structured artifacts require validation and careful secret hygiene.

## Security and reversibility
Git history can retain accidentally committed secrets; secret scanning and incident response remain necessary.

## Approval evidence
Approved by the project owner at the user's explicit request on 2026-12-09.
