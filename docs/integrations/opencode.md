# OpenCode integration

OpenCode uses `AGENTS.md` for persistent project instructions, `opencode.jsonc` for project configuration, `.opencode/agents/` for native role profiles, `.opencode/commands/` for slash commands and `.agents/skills/` for shared skills.

## Start

1. Review `opencode.jsonc` and the agent permission frontmatter.
2. Configure a provider/account locally; this repository intentionally has no model or API key setting.
3. From the repository root, run `opencode`.
4. Use `/feature`, `/bugfix` or `/refactor` with the approved spec/task path.

The config sets `orchestrator` as the default agent, asks for external-directory and shell access, denies reads of `.env` files, and denies `git push`. Agent-specific rules further restrict editing. OpenCode rules are ordered and the last matching rule wins, so review rule order carefully.

## Role mapping

`orchestrator` is a primary agent; Architect, Developer, QA and Reviewer are subagents. The files in `.opencode/agents/` refer back to the normative contracts in `agents/`. The slash commands contain prompt templates only; they do not execute shell blocks or run a workflow autonomously.

## Security limitations

OpenCode permissions control tool actions, but the shell tool runs with the host user's filesystem, process and network authority. Permission matching and shell scanning are not equivalent to an OS sandbox; path inference is best-effort. Keep shell at `ask` unless a specific safe command is needed, retain the `git push` deny, and use an independently configured OS/container boundary for untrusted code. `AGENTS.md` and agent prompts are instructions, not enforcement.

Agent-specific permissions are not a substitute for review: subagents have their own configured rules and do not automatically become a strictly reduced subset of the parent's authority. Validate actual allow/deny behavior with the installed OpenCode version before sensitive use.

## Verification

- Run `opencode debug config` from the repository to inspect loaded configuration sources and parsed project settings.
- Run `opencode debug agents` to confirm the five project role agents load with the expected modes and permission rules.
- Start an OpenCode session in the repository and confirm `orchestrator` is the selected default agent and the four role subagents are available.
- Confirm `/feature`, `/bugfix` and `/refactor` appear in command discovery.
- Check `opencode.jsonc` against the published V2 schema.
- Demonstrate that `.env` reads, out-of-workspace access and `git push` are denied or require the expected approval.
- Record exact version and evidence in `docs/tool-versions.md` and `docs/validation/`.
