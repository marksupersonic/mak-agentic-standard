# Initial risk register

| ID | Risk | Mitigation / gate | Owner | Status |
|---|---|---|---|---|
| R-01 | Permission declarations may be mistaken for actual enforcement | State runtime boundary; require consumer-side negative authorization tests before sensitive use | Project owner | Open |
| R-02 | Pilot scope expands into Agent Studio | Keep Phase 2 spec independent; require approved scope change | Project owner | Open |
| R-03 | Tool versions and provider CLIs change | Record observed versions; verify clean setup before release | Maintainer | Open |
| R-04 | Logs or evidence disclose prompts, secrets or personal data | Minimize and sanitize artifacts; define retention before external integrations | Security approver | Open |
| R-05 | MIT copyright holder is unspecified | Replace `[Copyright holder]` with the correct legal name before release | Project owner | Closed — Mark Supersonic recorded in `LICENSE` on 2026-12-09 |
| R-06 | Proposed ADRs are mistaken for accepted policy | Keep `proposed` status until approval evidence is recorded | ADR approver | Closed — ADR-0001 through ADR-0005 accepted 2026-12-09 |

Owners are roles until named by the project owner. Do not mark a risk accepted or closed without evidence.
