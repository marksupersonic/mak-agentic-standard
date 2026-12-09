# Tasks: Codex and OpenCode adapters

**Spec:** [spec.md](spec.md)<br>
**Plan:** [plan.md](plan.md)<br>
**Approval:** User request on 2026-12-09.

- [x] T001 [AC-1] Move shared skills to `.agents/skills/` and add discovery metadata.
- [x] T002 [AC-2] Add conservative Codex project config and usage guide.
- [x] T003 [AC-3] Add OpenCode V2 config, role agents and slash commands.
- [x] T004 [AC-4, AC-5] Document role mapping, workflow limits and security boundaries.
- [x] T005 [AC-6] Extend the validator to check required adapters, skill metadata, OpenCode JSON config/agent/command metadata and Codex safe defaults; verify OpenCode config and agent discovery.
- [ ] T006 [AC-6] Validate Codex discovery with an installed CLI; unavailable in current environment.
- [ ] T007 [AC-6] Validate OpenCode agent, command and permission behavior in a live session.

## Evidence

- Static validation: `python3 scripts/validate_docs.py` passes; OpenCode config parsed by `opencode debug config`.
- OpenCode agent discovery: `opencode debug agents` lists all five project role agents; slash commands still require a live-session check.
- Codex runtime: blocked; CLI not installed.
- OpenCode runtime: version v2.0.28 is installed; configuration discovery and permission behavior not yet exercised.
