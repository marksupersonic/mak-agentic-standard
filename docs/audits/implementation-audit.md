# Auditoría técnica integral — MAK Agentic Standard

**Fecha:** 2026-12-08  
**Repositorio:** `mak-agentic-standard`  
**Alcance:** Fases 0, 1, 2 y 3; documentación, contratos, workflows, código, pruebas, Spec Kit/Codex y reutilización.  
**Modo:** auditoría sin modificación de implementación. Sólo se generaron los tres informes de `docs/audits/` solicitados.

## Dictamen ejecutivo

# NO GO

El repositorio es reutilizable como base documental y prototipo local, pero no satisface aún los controles necesarios para iniciar la siguiente fase de escalamiento. El build, las 28 pruebas disponibles, el validador documental, el parseo YAML, los enlaces internos y la auditoría NuGet pasan. Sin embargo, hay cuatro bloqueos High: permisos y aprobación no son enforcement real, las ejecuciones no validan agentes/workflows aprobados, Agent Studio no implementa la UI declarada y quality gates/reintentos no son alcanzables end-to-end. Además, la trazabilidad de aceptación y el estado operativo del repositorio son contradictorios.

## Evidencia ejecutada

| Validación | Resultado | Evidencia reproducible |
|---|---|---|
| Validador documental | PASS | `python3 scripts/validate-docs.py` — 23 archivos requeridos |
| Build | PASS | `dotnet build Mak.AgentRegistry.slnx --no-restore -m:1 -p:UseSharedCompilation=false` — 0 warnings, 0 errores |
| Tests Registry | PASS | `dotnet test tests/Mak.AgentRegistry.Tests/Mak.AgentRegistry.Tests.csproj --no-build --no-restore` — 19/19 |
| Tests Studio | PASS | `dotnet test tests/Mak.AgentStudio.Tests/Mak.AgentStudio.Tests.csproj --no-build --no-restore` — 9/9 |
| Vulnerabilidades NuGet | PASS | `dotnet list Mak.AgentRegistry.slnx package --vulnerable --include-transitive` — ningún paquete vulnerable en los 12 proyectos |
| Workflows/contratos YAML | PASS | Parseo de los tres `workflows/*.yaml` y revisión de bloques YAML de `agents/*.md` |
| Enlaces Markdown locales | PASS | comprobación de targets relativos — 0 rotos |
| Higiene del diff | PASS | `git diff --check` |
| Spec Kit | PASS, alcance limitado | `specify --version` = `1.4.10.dev0`; `specify check` informa CLI listo |
| Codex CLI | PASS en entorno actual | `codex --version` = `0.171.0-alpha.13.2`; contradice el registro histórico de `docs/tool-versions.md` |

El sandbox inicialmente impidió sockets locales del runner .NET; las suites se repitieron secuencialmente con el SDK fijado en `global.json` (`10.0.402`) fuera del sandbox y terminaron correctamente. No se usa esa limitación ambiental como hallazgo del código.

## Conclusiones por fase

### Fase 0 — Preparación y decisiones: PARTIAL

Los artefactos base, README, AGENTS, constitución y ADR-0001..0006 existen. La constitución contiene los diez principios y reglas de gobierno esperados. No obstante, `AGENTS.md:27` sigue diciendo que la Fase 0 está cerrada y que el repositorio inicia Fase 1, mientras `PLAN.md:14` y `PLAN.md:356-366` declaran cerradas las Fases 0–3. `README.md:20-24` también enumera fases duplicadas o desordenadas.

### Fase 1 — Standard v0.1.0: PARTIAL

Existen cinco contratos de agente, cinco estándares, tres workflows, cinco plantillas, cinco skills documentales, ejemplo mínimo, `VERSION` y `CHANGELOG.md`. El validador pasa y los workflows son parseables. Las limitaciones son:

- los contratos no declaran `tools` ni una allowlist ejecutable;
- los permisos sólo son Markdown/YAML y no tienen gateway, sandbox o pruebas allow/deny;
- las plantillas viven en `templates/`, no en `.specify/templates/`, y la guía no documenta comandos `specify` para crear/validar cada artefacto;
- `skills/*/README.md` documenta prácticas, pero no constituye un mecanismo de descubrimiento o ejecución de skills de Codex;
- `constitution.md:3` permanece `0.1.0-draft` aunque el estándar está en `0.2.0`.

La compatibilidad es suficiente para lectura manual por Codex y uso documental con Spec Kit, pero no está demostrada como integración reutilizable de descubrimiento/carga.

### Fase 2 — Agent Registry: PARTIAL

La separación Domain/Application/Infrastructure/API/Web está presente; SQLite, migración, CRUD, transiciones y 19 pruebas existen. La UI `/agents` sólo consulta y muestra una tabla (`src/Mak.AgentRegistry.Web/Components/Pages/Agents.razor:7-47`), por lo que no implementa el CRUD visual declarado. La spec conserva todos sus criterios con `[ ]` (`specs/001-agent-registry/spec.md:38-49`) aunque el reporte y la validación dicen `pass`. No hay test automatizado de arquitectura ni autenticación/autorización en las APIs.

### Fase 3 — Agent Studio mínimo: PARTIAL/FAIL

El dominio contiene estados, aprobación textual, evidencias, logs y límite de tres iteraciones; la persistencia SQLite y 9 pruebas existen. Pero `CreateExecutionRequest` acepta `Workflow`, `AgentId` y `Stages` arbitrarios (`src/Mak.AgentStudio.Api/Controllers/StudioController.cs:7-27`), y `StudioService` sólo valida que exista el proyecto (`src/Mak.AgentStudio.Application/StudioService.cs:15-21`). `ApproveExecution` acepta `Actor` desde el body (`StudioController.cs:9,30-37`) sin identidad o autorización verificable. El ejecutor completa todas las etapas sin evaluar quality gates (`IWorkflowExecutor.cs:10-20`). La página `/studio` es estática (`src/Mak.AgentStudio.Web/Components/Pages/Studio.razor:1-13`).

## Independencia de proveedores y responsabilidades

La inspección de `*.csproj` no encontró SDKs de OpenAI, Anthropic, Copilot, MCP, Microsoft Agent Framework o `Microsoft.Extensions.AI`; los proyectos de dominio no referencian infraestructura ni transporte. El ejecutor determinista está detrás de `IWorkflowExecutor`, lo que mantiene el núcleo razonablemente independiente.

La separación documental de roles es clara, pero no es enforcement: no existe un runtime/gateway que haga cumplir las rutas y comandos declarados, y la API de Studio permite que el cliente suministre actor, agente, workflow y etapas. La independencia de proveedores, por tanto, pasa a nivel de dependencias, no a nivel de gobernanza operativa.

## Reutilización en un proyecto nuevo

**Resultado: CONDITIONAL.** Un proyecto nuevo puede reutilizar estándares, plantillas, ADRs, workflows y contratos como documentación versionada, con revisión manual de cada permiso. No debe tratarse todavía como framework gobernado ni como runtime seguro. Antes de usarlo para ejecutar agentes deben resolverse H-001..H-004, cerrar la matriz de aceptación, alinear AGENTS/PLAN/README, documentar el layout real de Spec Kit y añadir CI/gates automatizados.

## Siguiente fase

`PLAN.md:121-123` define la Fase 4 como escalamiento controlado y exige necesidad demostrada, ADR, threat model, prueba de carga y criterio operativo para cada incorporación. Esos artefactos no existen para una capacidad concreta y la recomendación es no iniciar Fase 4.

## Seguimiento de remediación Agent Studio

En la rama de remediación se añadieron API key obligatoria, política `HumanApprover`, objetivos aprobados persistidos, endpoints de quality gate/retry, UI funcional de proyectos/ejecuciones y pruebas HTTP. H-003 y H-004 quedan cubiertos para el alcance Agent Studio; H-001 y H-002 requieren todavía una auditoría de seguimiento y control cruzado con Agent Registry.
