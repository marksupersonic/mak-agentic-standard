# Implementation plan: MAKBot Agentic Standard v0.1.0

**Spec:** [spec.md](spec.md)<br>
**Status:** Approved for initial documentation bootstrap; release gates remain open.

## Technical approach

Use version-controlled Markdown for policy and templates. Represent workflow files as JSON documents, which are valid YAML 1.2, so the repository can validate their syntax with Python's standard library and no package installation.

## Contracts and artifacts

- Five role contracts under `agents/`.
- Architecture, coding, database, security and testing standards under `standards/`.
- Feature, bugfix and refactoring workflows under `workflows/`.
- Spec, plan, tasks, ADR and validation-report templates.
- Five proposed ADRs; all remain unaccepted until human review.

## Security and privacy

The repository describes permission policy but does not enforce it. Runtime/sandbox enforcement, protected-file denial tests and external-tool threat modeling are explicit later prerequisites. No secrets or private data are needed.

## Risks and alternatives

| Risk / option | Impact | Mitigation / reason |
|---|---|---|
| Markdown may be mistaken for runtime enforcement | Unauthorized access if consumers assume declarations are controls | Explicit warnings; require gateway/sandbox tests in consuming runtime |
| Add a YAML dependency for validation | Supply-chain and setup overhead | Use JSON-compatible YAML subset for initial workflows |

## Validation strategy

| Criterion / risk | Validation | Evidence |
|---|---|---|
| AC-1 | Validator required-file list plus manual structure check | `python3 scripts/validate_docs.py` |
| AC-2 | Resolve local Markdown links and reject paths outside repository | Validator output |
| AC-3 | Parse workflows and verify role references | Validator output |
| AC-4 | Review contracts, standards and templates against spec | Review checklist in validation report |
| AC-5 | Inspect ADR states, risk register, copyright-holder placeholder and PLAN status | Files and validation report |

## Rollback

Restore the verified archive created before this phase from `../backups/makbot-agentic-standard-20261209-before-phase-0-1.tar.gz`; retain the external backup unchanged.

## Approvals

The initial documentation scope is authorized by the user request to start the plan. ADR-0001 through ADR-0005 and the MIT license choice are approved; the copyright notice names Mark Supersonic. Final release authorization remains pending.
