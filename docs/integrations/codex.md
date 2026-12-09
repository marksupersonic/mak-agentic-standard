# Codex integration

Codex uses the shared project instructions and skills; it does not automatically interpret MAK's YAML workflows as an execution engine.

## What Codex discovers

- Root `AGENTS.md`, plus applicable nested instruction files. Codex walks from the Git project root to the current directory and merges instruction files in order.
- Repository skills under `.agents/skills/<skill-id>/SKILL.md`; each skill has `name` and `description` frontmatter. Invoke a workflow skill explicitly with `$mak-feature`, `$mak-bugfix` or `$mak-refactor`, or let Codex select it based on its description.
- Project `.codex/config.toml` only after the user trusts the project. The checked-in defaults use `workspace-write`, `on-request` approvals, no login shell and network disabled for spawned workspace commands.
- Under Codex's documented `workspace-write` mode, `.agents/` is protected read-only; this helps protect skill definitions from routine agent edits.

## Start

1. Review `.codex/config.toml` before trusting the repository; user, system and organization policies may override or restrict it.
2. From the repository root, run `codex` and choose a model/account through the local client.
3. Confirm the project instructions are loaded; use `/skills` to inspect skills and invoke `$mak-feature` with an approved spec path.
4. Keep the workflow sequential and preserve the required human approval before integration.

Example explicit invocation:

```text
$mak-feature Implement the approved feature in specs/001-example/.
```

## Role mapping and limits

The main Codex thread acts as the Orchestrator. The role contracts in `agents/` guide bounded steps. Codex supports optional custom subagents, but this standard does not install model-specific `.codex/agents/*.toml` profiles by default. When subagents are used, they inherit the parent sandbox and approval settings; role instructions do not grant each subagent an independent security boundary. In particular, `workspace-write` is workspace-scoped, not a `Developer`-only `src/` and `tests/` allowlist. The canonical per-agent path permissions are not enforced by this Codex adapter; use separate OS/container boundaries or a future enforcement gateway when that restriction is required.

The project config is a default, not an organization policy. A trusted project config is still code/config from the repository and must be reviewed. Do not use `--yolo`, `danger-full-access` or network access to bypass gates. Test an allowed and denied operation in the actual platform before sensitive use.

## Verification

The maintainer should test with the installed Codex CLI version:

- verify `AGENTS.md` discovery from the repository root;
- verify the three workflow skills appear and load;
- confirm approvals and sandbox settings with the client's status/config output;
- demonstrate denial of an out-of-workspace write and network access when the standard profile is active;
- record exact version and evidence in `docs/tool-versions.md` and `docs/validation/`.

Codex CLI was not installed in the initial environment snapshot, so this adapter is documented and structurally checked but not yet runtime-validated.
