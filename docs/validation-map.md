# Validation map

| Requirement / principle | Validation evidence | Current status |
|---|---|---|
| Specification First | Spec template includes scope, non-goals, acceptance criteria and approval record | Artifact created; human review pending |
| Agent roles and bounded permissions | Five agent contracts include mission, limits and outputs | Artifact created; runtime enforcement out of scope |
| Provider Independence | Architecture says provider adapters are replaceable; no provider SDK dependency in artifacts | Document review pending |
| Traceability | Task and validation templates record IDs, commits and evidence | Artifact created |
| Workflow consistency | JSON-compatible YAML references role IDs and explicit gates | Automated validator |
| Internal documentation links | Dependency-free link checker | Automated validator |
| Human Governance | ADR status and approval fields; no auto-merge in workflows | Human sign-off pending |
| Security by Design | Security standard and negative-test requirements | Policy specified; execution enforcement not implemented |
| Licensing | MIT license text and copyright notice naming Mark Supersonic | Pass; final release review remains pending |
| Codex integration | Root `AGENTS.md`, `.agents/skills/`, trusted `.codex/config.toml` and adapter guide | Static artifacts created; Codex CLI unavailable for runtime check |
| OpenCode integration | `opencode.jsonc`, `.opencode/agents/`, `.opencode/commands/`, shared skills | Config parsed and five role agents discovered with v2.0.28; live command and permission behavior still needs validation |
