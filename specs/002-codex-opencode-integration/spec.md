# Specification: Codex and OpenCode integration adapters

**ID:** 002-codex-opencode-integration<br>
**Status:** Approved for documentation/configuration changes<br>
**Owner:** Repository owner<br>
**Approver:** User request to adapt integration, 2026-12-09

## Problem

The standard has portable agent contracts and workflows, but neither Codex nor OpenCode automatically interprets the normative `agents/` contracts or YAML workflows as native executable definitions. Client-specific files are needed without forking policy or overstating security.

## Goals

- Share repository instructions and skills across Codex and OpenCode where their native discovery supports it.
- Add minimal native adapters for Codex and OpenCode without selecting models or credentials.
- Map client roles and workflow invocations to the canonical contracts and portable workflow files.
- Document discovery, setup, permission semantics, trust requirements and limitations with links to current official docs.
- Structurally validate checked-in adapters; state explicitly which runtime checks remain unverified.

## Non-goals

- Install Codex/OpenCode, configure user accounts, authenticate providers or select models.
- Build an autonomous workflow runtime or claim that prompt/config permissions replace OS sandboxing.
- Enable network access, auto-merge, `danger-full-access`, `--yolo` or automatic execution of workflow YAML.
- Guarantee identical agent behavior between the two clients.

## Scope

- Keep `AGENTS.md` as shared instructions and use `.agents/skills/<id>/SKILL.md` for skills discoverable by both clients.
- Add a trusted-project Codex config example and workflow skills.
- Add OpenCode project config, role adapters and slash-command prompts.
- Add client-specific documentation and structural validation.
- Move the current repository skills to `.agents/skills/` and preserve their content with required metadata.

## Acceptance criteria

- **AC-1:** Codex and OpenCode share `AGENTS.md` and skills with valid `name`/`description` metadata.
- **AC-2:** Codex adapter documents project trust, sandbox and approval defaults; does not define model credentials.
- **AC-3:** OpenCode adapter uses V2 `opencode.jsonc`, native agent/command paths, and no implicit shell execution in commands.
- **AC-4:** Each adapter maps back to canonical role contracts and explicitly states that client rules/prompts are not an OS sandbox.
- **AC-5:** Workflows remain portable declarations and require human approval; neither adapter claims automatic safe orchestration.
- **AC-6:** Static validation checks config JSON, role/command files and shared skill metadata; runtime validation gaps are recorded accurately.

## Constraints and assumptions

- OpenCode v2.0.28 is installed; Codex CLI is not installed in the current environment.
- OpenCode project permissions and Codex sandbox/approval settings have different semantics and must not be represented as equivalent.
- Model/provider identity and credentials remain user-local and outside version control.

## Security and privacy

- Keep Codex network access disabled in the checked-in workspace-write default and require on-request approvals.
- In OpenCode, ask for shell/external-directory access by default, deny `git push`, and deny reads of `.env` files except `.env.example`.
- A project config can itself be untrusted; Codex loads it only after trust is granted. Review before trusting.
- Codex `workspace-write` does not enforce the canonical per-agent `src/`/`tests/` path contract; subagents inherit the parent's sandbox.
- OpenCode's shell tool runs with host user authority; use an independent OS/container sandbox for untrusted tasks.

## Risks and open questions

| Item | Impact | Owner | Resolution |
|---|---|---|---|
| Codex CLI unavailable | Cannot test instruction/skill/config discovery | Maintainer | Runtime validation when CLI is installed |
| OpenCode runtime not invoked in validation | Cannot claim agent/command discovery or permission enforcement | Maintainer | TUI/CLI validation with version recorded |
| Client configs evolve | Adapter syntax may drift | Maintainer | Recheck official docs and schema before release |

## Approval

The user request “adapta a la integracion con codex y con opencode” authorizes creation of these documentation and project adapter files. It does not authorize installation, authentication, model selection or weakening platform security.
