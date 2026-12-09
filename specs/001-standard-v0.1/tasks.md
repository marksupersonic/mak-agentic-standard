# Tasks: MAKBot Agentic Standard v0.1.0

**Spec:** [spec.md](spec.md)<br>
**Plan:** [plan.md](plan.md)<br>
**Approval:** Initial Phase 0–1 artifact creation authorized by user request on 2026-12-09.

- [x] T001 [AC-1, AC-4] Create repository guidance, constitution, agent contracts, standards, workflows and templates — verify: required-file validator.
- [x] T002 [AC-2, AC-3] Create dependency-free documentation and workflow validator — verify: `python3 scripts/validate_docs.py` passed.
- [x] T003 [AC-5] Record proposed ADRs, open risks, license and runtime-enforcement limitations — verify: manual status review in [bootstrap validation](../../docs/validation/phase-0-1-bootstrap.md).
- [x] T004 [AC-4, AC-5] Obtain human review of ADR-0001 through ADR-0005 — verify: approval evidence recorded in each ADR on 2026-12-09.
- [x] T005 [AC-5] Select distribution license — verify: MIT selected by user on 2026-12-09.
- [x] T006 [AC-5] Replace the MIT copyright-holder placeholder — verify: `LICENSE` names Mark Supersonic.
- [ ] T007 [AC-5] Prove permission enforcement with a runtime gateway/sandbox and negative tests — verify: Phase 2 execution evidence; not part of this docs-only bootstrap.

## Completion evidence

- Documentation validation: `python3 scripts/validate_docs.py` passed after license update.
- Unit/integration tests: not applicable; this phase adds no application runtime.
- Security checks: static policy review only; runtime enforcement remains blocked.
- Human review: pending for ADRs and release readiness.
