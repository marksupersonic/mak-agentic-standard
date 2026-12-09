# Matriz de cumplimiento — Fases 0–3

**Fecha:** 2026-12-08  
**Leyenda:** `PASS` = evidencia suficiente; `PARTIAL` = parte cumplida o evidencia contradictoria; `FAIL` = requisito verificablemente incumplido; `BLOCKED` = no se puede declarar validado.

## Fase 0 — Preparación y decisiones

| Entregable/criterio | Evidencia | Estado | Hallazgo |
|---|---|---:|---|
| Repositorio base, README y AGENTS | `README.md`, `AGENTS.md` | PARTIAL | `AGENTS.md:27` está obsoleto frente al estado de `PLAN.md`. |
| Constitución con principios y reglas | `.specify/memory/constitution.md:1-30` | PASS | Contenido presente; versión sigue `0.1.0-draft`. |
| ADR iniciales | `docs/adr/ADR-0001..0006.md` | PASS | ADR-0006 documenta SQLite. |
| Prerrequisitos documentados | `docs/tool-versions.md`, `specify check`, `codex --version` | PARTIAL | El registro dice Codex no instalado, pero el entorno actual sí tiene Codex CLI; el registro no está actualizado. |
| Revisión humana / main protegida | Referencias a PR en documentos | BLOCKED | El checkout local no aporta evidencia verificable de branch protection ni de los PR remotos; no se declara validado sólo por texto. |
| Quality gate de fase | `docs/approvals/phase-0-approval.md` | PARTIAL | Existe aprobación documental, pero hay contradicciones de estado en AGENTS/README/PLAN. |

## Fase 1 — Standard v0.1.0

| Entregable/criterio | Evidencia | Estado | Hallazgo |
|---|---|---:|---|
| Cinco agentes | `agents/orchestrator.md`, `architect.md`, `developer.md`, `qa.md`, `reviewer.md` | PASS | Objetivo, contexto, permisos, gates y outputs presentes. |
| Permisos verificables | Bloques `agent.permissions` en `agents/*.md` | FAIL | No hay allowlist de herramientas, gateway, sandbox ejecutable ni pruebas allow/deny. H-001. |
| Estándares de arquitectura, código, seguridad, BD y pruebas | `standards/*.md` | PASS | Cinco documentos presentes y enlazables. |
| Workflows feature/bugfix/refactoring | `workflows/*.yaml` | PASS | Los tres parsean correctamente y declaran revisión humana. |
| Plantillas Spec Kit | `templates/*.md`, `.specify/memory/constitution.md` | PARTIAL | Faltan `.specify/templates/` y una carga/validación explícita del layout. M-002. |
| Skills reutilizables | `skills/*/README.md` | PARTIAL | Son guías documentales; no se demuestra descubrimiento/ejecución por Codex. |
| Ejemplo y validación documental | `examples/minimal-feature`, `scripts/validate-docs.py` | PASS | El script comprueba 23 archivos y enlaces requeridos. |
| Release y versionado | `VERSION`, `CHANGELOG.md` | PARTIAL | El release existe, pero constitución/agentes conservan otra semántica de versión. |
| Compatibilidad Spec Kit/Codex | `docs/getting-started.md`, `PLAN.md:234-253`, `specify check` | PARTIAL | Herramientas disponibles, pero no se prueba creación/validación en checkout limpio ni carga de plantillas. |

## Fase 2 — Agent Registry

| Entregable/criterio | Evidencia | Estado | Hallazgo |
|---|---|---:|---|
| Spec aprobada y criterios cerrados | `specs/001-agent-registry/spec.md:36-49` | PARTIAL | La spec dice aprobada, pero todos los criterios siguen `[ ]`. M-003. |
| Domain/Application/Infrastructure/API/Web | `src/Mak.AgentRegistry.*`, `Mak.AgentRegistry.slnx` | PASS | Proyectos y referencias presentes. |
| SQLite y migración | `src/Mak.AgentRegistry.Infrastructure/Migrations/*InitialCreate*` | PASS | Persistencia y migración presentes; auditoría NuGet sin vulnerabilidades. |
| CRUD y transiciones API | `AgentsController.cs`, `AgentService.cs`, tests | PASS | Cubierto por 19 tests ejecutados; no valida UI completa ni autorización. |
| UI de crear/consultar/actualizar/activar/desactivar | `Agents.razor:7-47` | FAIL | Sólo lista agentes; H-003. |
| Pruebas | `tests/Mak.AgentRegistry.Tests` | PASS | 19/19 pasan. |
| Arquitectura automatizada | Ausencia de test de grafo/NetArchTest | PARTIAL | Se infiere por referencias y build; no hay gate ante dependencia ilegal. |
| Seguridad y permisos | `Program.cs`, controllers | FAIL | No hay autenticación/autorización ni enforcement. H-001. |

## Fase 3 — Agent Studio mínimo

| Entregable/criterio | Evidencia | Estado | Hallazgo |
|---|---|---:|---|
| Spec aprobada y criterios cerrados | `specs/002-agent-studio/spec.md:39-50` | PARTIAL | Todos los criterios siguen `[ ]`; reporte declara 36 tests frente a 28 observados. M-003. |
| Máquina de estados | `AgentStudioExecution.cs`, `ExecutionStatus.cs`, tests | PARTIAL | Transiciones de dominio existen; fallos de gate/retry no son alcanzables desde API. |
| Persistencia y migración | `StudioDbContext.cs`, `Migrations/*InitialCreate*`, tests | PASS | SQLite y rehidratación presentes. |
| Aprobación humana verificable | `StudioController.cs:9,30-37`, `StudioService.cs:24-29` | FAIL | Actor es texto del cliente; H-001. |
| Agente/workflow aprobado | `StudioController.cs:8,22-28`, `StudioService.cs:15-21` | FAIL | Sólo se verifica proyecto; H-002. |
| Quality gate y reintentos | `AgentStudioExecution.cs`, API | PARTIAL | Métodos de dominio existen, pero faltan caso de uso/API/evidencia end-to-end. H-004. |
| Orquestador | `IWorkflowExecutor.cs:10-20` | PARTIAL | Completa etapas; no supervisa permisos ni gates reales. |
| API completa | `StudioController.cs` | PARTIAL | Hay create/approve/get/run; no listados, gestión de evidencias ni UI funcional. |
| UI de proyectos y ejecuciones | `Studio.razor:1-13` | FAIL | Página estática informativa; H-003. |
| Tests | `tests/Mak.AgentStudio.Tests` | PASS | 9/9 pasan, pero no cubren denegación, aprobación verificable ni flujos de gate. |

## Resultado global

| Área | Resultado |
|---|---:|
| Build/tests/documentación local | PASS |
| Cumplimiento funcional de Fases 2–3 | PARTIAL |
| Seguridad, permisos y aprobación | FAIL |
| Trazabilidad y cierre de aceptación | FAIL |
| Reutilización como estándar documental | CONDITIONAL |
| Inicio de Fase 4 | NO GO |

## Seguimiento de remediación Agent Studio

La remediación posterior añade API key, política `HumanApprover`, objetivos aprobados, listados y UI funcional, además de endpoints/tests de quality gates. Esta matriz debe volver a ejecutarse sobre la PR de remediación; el control cruzado del `agentId` contra Agent Registry y la autenticación del Registry API siguen pendientes.
