# Specification: MAKBot Agentic Standard v0.1.0

**ID:** 001-standard-v0.1<br>
**Status:** Approved for initial Fase 0–1 bootstrap scope<br>
**Owner:** Repository owner<br>
**Approver:** User request to start the plan, 2026-12-09

## Problem

Projects using AI agents need a reusable, provider-independent set of roles, permissions, workflows and evidence requirements before an execution platform is built.

## Goals

- Provide a documented and reusable standard for .NET-oriented software projects.
- Define five bounded agent contracts, security and quality standards, workflows and templates.
- Validate required artifacts, local Markdown links and workflow syntax with a repeatable command.
- Make approval dependencies and runtime-enforcement limitations explicit.

## Non-goals

- Build Agent Registry, Agent Studio, an agent runtime, permission gateway or operating-system sandbox.
- Claim that Markdown permissions alone enforce access control.
- Select a model provider, database or production infrastructure without owner approval.

## Scope

Create Phase 0 and Phase 1 documentation and validator artifacts under the repository structure in `PLAN.md`. ADRs begin as `proposed` and may be marked accepted only after recorded human approval. Do not start Phase 2.

## Acceptance criteria

- **AC-1:** Required repository artifacts exist at the paths in `PLAN.md`.
- **AC-2:** The documentation validator passes for required files and internal Markdown links.
- **AC-3:** Each workflow parses as JSON-compatible YAML and references defined agent roles or `human`.
- **AC-4:** Agent contracts, standards and templates state approval, security, evidence and authority limits.
- **AC-5:** Remaining approvals, the missing copyright-holder name and runtime-enforcement limitations are recorded as blockers; no phase is falsely marked complete.

## Constraints and assumptions

- The initial environment has Git, Python 3.14.7, .NET SDK 10.0.402 and 11.0.100, `uv` 0.13.13 and Spec Kit 1.4.10.dev0.
- OpenCode v2.0.28 is installed; Codex CLI is unavailable in this environment.
- Provider-specific execution remains unvalidated.
- No runtime or sandbox exists in this repository.

## Security, privacy and accessibility

- Do not include credentials or private user data in repository artifacts.
- Treat all permission declarations as policy only until enforced by an execution gateway and sandbox.
- MIT is selected, but the copyright-holder placeholder must be replaced before release.

## Risks and open questions

| Item | Impact | Owner | Resolution / due date |
|---|---|---|---|
| Independent usability review | Phase 0 gate cannot close | Repository owner | Pending |
| Validate enforcement with runtime and negative tests | Security gate cannot be claimed | Project owner | Phase 2 prerequisite |
| Codex CLI compatibility | Example not validated with Codex | Maintainer | Recheck when CLI is available |

## Approval

The request “inicia con el plan” authorized creation of the initial Phase 0–1 artifacts. The five ADRs were subsequently accepted by explicit user approval on 2026-12-09, as recorded in the ADRs and the validation report. The user selected the MIT license and provided Mark Supersonic as copyright holder on 2026-12-09.
