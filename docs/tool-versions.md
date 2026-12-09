# Tool versions and environment observations

Observed during initial preparation on 2026-12-09; this is an environment snapshot, not a pin or guarantee for future users.

| Tool | Observed version / status | Required for |
|---|---|---|
| Git | 2.33.0 | Repository and traceability |
| .NET SDK | 10.0.402 and 11.0.100 installed; no `global.json` | .NET consumer projects; no runtime in this standard |
| `uv` | 0.13.13 | Spec Kit setup if needed |
| Spec Kit | 1.4.10.dev0; `specify check` succeeds | Optional specification workflow |
| OpenCode | v2.0.28 | Native agent/config/command adapter; runtime validation pending |
| Codex CLI | Not found by `specify check` | Optional; integration not yet validated |
| Python | 3.14.7; validator requires 3.9+ | Documentation validation |

Before a release, record exact outputs for `git --version`, `python3 --version`, `dotnet --version`, `uv --version` and `specify --version` (if supported). Never copy machine-specific paths or secrets into this file.
