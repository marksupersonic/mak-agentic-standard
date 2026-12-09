# Plan: Codex and OpenCode adapters

**Spec:** [spec.md](spec.md)<br>
**Status:** Approved for repository-local adapter artifacts.

## Design

- Shared policy: root `AGENTS.md`, canonical role contracts in `agents/`, shared skills in `.agents/skills/`.
- Codex: `.codex/config.toml` for trusted-project defaults; workflow-specific shared skills; main session coordinates, native subagents are optional.
- OpenCode: `opencode.jsonc`, `.opencode/agents/*.md` and `.opencode/commands/*.md`; no provider or model is selected.
- Portable YAML workflows remain the source of state semantics; client commands/skills are prompts that reference them.

## Validation

| Criterion | Check | Evidence |
|---|---|---|
| AC-1 | Validate shared skill metadata and required paths | `python3 scripts/validate_docs.py` |
| AC-2 | Parse Codex TOML, review defaults and trust/security notes | Python `tomllib` pass and doc review; CLI absent |
| AC-3 | Parse `opencode.jsonc`, inspect agents/commands and reject shell blocks | Static validator; runtime check pending |
| AC-4 | Review adapter and permission limitation statements | Integration guide review |
| AC-5 | Ensure each workflow skill/command states approval gates | Static file checks and doc review |
| AC-6 | Run validator and record tool versions | Validator output and integration report |

## Security notes

OpenCode's ordered tool rules are not a sandbox. Codex project settings require explicit project trust and remain subject to higher-priority policies. Do not persist auth, model settings or user paths in this repository.

## Rollback

Restore the verified pre-integration archive at `../backups/makbot-agentic-standard-20261209-before-codex-opencode-integration.tar.gz`.
