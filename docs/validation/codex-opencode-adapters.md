# Codex / OpenCode adapter validation

- **Date:** 2026-12-09
- **Spec:** [`specs/002-codex-opencode-integration/spec.md`](../../specs/002-codex-opencode-integration/spec.md)
- **Scope:** static adapter checks and OpenCode discovery, not model execution

## Results

| Check | Result | Evidence / limitation |
|---|---|---|
| Shared skills and required adapter files | `pass` | `python3 scripts/validate_docs.py` validates required paths, skill `name`/`description`, JSONC-compatible config, agent frontmatter, commands and Codex defaults. |
| Codex project config syntax | `pass` | Python `tomllib` parsed `.codex/config.toml`; observed `workspace-write`, `on-request`, login shell disabled and network disabled. This does not test Codex loading/trust behavior. |
| OpenCode config parsing | `pass` | `opencode debug config` showed the repository `opencode.jsonc` as a parsed project config source. |
| OpenCode role discovery | `pass` | `opencode debug agents` (v2.0.28) listed `orchestrator`, `architect`, `developer`, `qa` and `reviewer` with expected modes. |
| OpenCode command discovery | `blocked` | No live UI/session check performed; commands are statically checked and contain no shell blocks. |
| OpenCode permissions | `blocked` | Resolved rules were inspected, but no live allowed/denied operation was executed. OpenCode's shell is not an OS sandbox. |
| Codex config/discovery | `blocked` | Codex CLI is not installed. `.codex/config.toml` and shared skill files are statically checked only. |
| Codex per-agent path enforcement | `blocked` | `workspace-write` is workspace-scoped; it does not enforce the canonical Developer-only `src/` and `tests/` write list. |
| Provider/model invocation | `not run` | No model or credential was selected; no billable inference was triggered. |

## Notes

OpenCode merges project configuration with user and system configuration. The debug output therefore reflects the local user's effective configuration and must not be treated as identical to another contributor's setup. Review permissions after all layers merge.

## Follow-up

1. In a live OpenCode session, verify `/feature`, `/bugfix`, `/refactor`, default agent selection and expected approval/denial behavior.
2. Install or provide a Codex CLI environment, trust/review `.codex/config.toml`, and verify `AGENTS.md` plus `$mak-feature`, `$mak-bugfix`, `$mak-refactor` discovery.
3. Demonstrate sandbox denial of out-of-workspace writes and network operations in each supported execution environment.
