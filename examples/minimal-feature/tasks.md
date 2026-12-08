# Tasks: document validation

| ID | Task | Owner | Dependency | Verification | Status |
|---|---|---|---|---|---|
| T001 | Crear validador documental | Developer | — | `python3 scripts/validate-docs.py` | done |
| T002 | Añadir documentación y ejemplo | Developer | T001 | enlaces locales válidos | done |
| T003 | Revisar y aprobar artefactos | Reviewer | T001, T002 | PR #5 aprobada | done |
