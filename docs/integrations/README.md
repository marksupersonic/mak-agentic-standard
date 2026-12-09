# Codex and OpenCode integrations

This repository keeps the core policy provider-neutral and adds thin client adapters.

## Shared layer

- `AGENTS.md` is the common repository instruction file read by Codex and OpenCode.
- `.agents/skills/<id>/SKILL.md` is the shared skills location: Codex scans it, and OpenCode discovers it as a compatibility source. Skills include the required `name` and `description` metadata.
- `agents/*.md` remain the normative role contracts; provider-specific agent files reference them instead of redefining policy.
- `workflows/*.yaml` are portable workflow specifications. They are not executable orchestration by themselves.

## Client adapters

- [Codex](codex.md): project `.codex/config.toml` defaults plus shared `AGENTS.md` and skills. The main Codex agent coordinates; task skills carry the workflow. Native subagents are optional and inherit the parent's security configuration.
- [OpenCode](opencode.md): project `opencode.jsonc`, `.opencode/agents/`, and `.opencode/commands/`, using the shared contracts and skills.

## Security boundary

Instruction files, skills and role prompts are not permission enforcement. Codex OS sandbox/approval settings and OpenCode tool permissions are client-specific controls; validate each client and the actual execution environment independently. OpenCode's shell tool runs with the host user's authority. Neither adapter alone proves a secure sandbox.

## Model/provider setup

The repository intentionally does not select a model, provider, API key or account. Configure provider credentials using the client's supported local authentication flow. Never commit credentials or machine-specific auth configuration.

## Official documentation

Checked on 2026-12-09; recheck these pages before changing adapter syntax:

- Codex: [AGENTS.md](https://developers.openai.com/codex/agent-configuration/agents-md), [skills](https://developers.openai.com/codex/build-skills), [configuration](https://developers.openai.com/codex/config-file/config-basic), [approvals and security](https://developers.openai.com/codex/agent-approvals-security), [subagents](https://developers.openai.com/codex/agent-configuration/subagents).
- OpenCode V2: [config](https://opencode.ai/v2/docs/config), [instructions](https://opencode.ai/v2/docs/instructions), [agents](https://opencode.ai/v2/docs/agents), [skills](https://opencode.ai/v2/docs/skills), [permissions](https://opencode.ai/v2/docs/permissions), [commands](https://opencode.ai/v2/docs/commands).
