# Análisis de brechas, hallazgos y criterios de resolución

**Fecha:** 2026-12-08  
**Severidad:** `Critical` bloquea seguridad o integridad esencial; `High` impide declarar el MVP gobernado o iniciar la siguiente fase; `Medium` reduce reproducibilidad/trazabilidad; `Low` es deuda acotada.

## Critical

No se identificó un acceso productivo ni un secreto versionado en el alcance inspeccionado. Esto no equivale a que el sistema sea seguro para producción: los hallazgos High siguientes impiden ese uso.

## High

### H-001 — Permisos y aprobación no tienen enforcement verificable

- **Evidencia:** `src/Mak.AgentStudio.Api/Controllers/StudioController.cs:9,30-37` acepta `Actor` en el body; `src/Mak.AgentRegistry.Api/Program.cs` y `src/Mak.AgentStudio.Api/Program.cs` no configuran autenticación/políticas y los controllers no tienen `[Authorize]`. Los contratos de `agents/*.md` sólo declaran permisos.
- **Impacto:** un cliente que alcance la API puede crear, activar, desactivar, aprobar o ejecutar sin identidad, rol ni permiso verificable. Contradice `AGENTS.md:14`, `PLAN.md:260-273`, `standards/security.md` y la regla de aprobación humana.
- **Recomendación:** derivar el actor de una identidad autenticada, definir políticas por proyecto/agente/workflow/operación y aplicar el control en API, aplicación y gateway de herramientas. Añadir pruebas explícitas de allow/deny.
- **Criterio de resolución:** petición sin permiso recibe `403`; actor no humano no puede aprobar; actor no puede aprobar su propia ejecución; pruebas cubren identidad ausente, rol insuficiente y autorización válida.

### H-002 — Agent Studio no valida agentes ni workflows aprobados

- **Evidencia:** `StudioController.cs:8,22-28` recibe `Workflow`, `AgentId` y `Stages`; `StudioService.cs:15-21` sólo comprueba que exista el proyecto. No existe puerto hacia Agent Registry ni catálogo de workflows aprobados.
- **Impacto:** se pueden ejecutar agentes inexistentes/inactivos y etapas arbitrarias, contradiciendo `specs/002-agent-studio/spec.md:32`.
- **Recomendación:** definir `IAgentCatalog`/`IWorkflowCatalog`, validar agente existente y `Active`, workflow permitido y aprobación asociada; no aceptar stages arbitrarios del cliente o validarlos contra el workflow.
- **Criterio de resolución:** tests de agente inexistente, inactivo, workflow desconocido y workflow no aprobado devuelven error de autorización/estado estable (`403`/`409`) y no persisten la ejecución.

### H-003 — La UI no satisface el alcance funcional declarado

- **Evidencia:** `src/Mak.AgentRegistry.Web/Components/Pages/Agents.razor:7-47` sólo lista; `src/Mak.AgentStudio.Web/Components/Pages/Studio.razor:1-13` sólo presenta texto estático. Las specs exigen gestión de agentes y visualización/gestión de proyectos, ejecuciones, aprobaciones, estados y evidencias.
- **Impacto:** `docs/validation/phase-2-validation.md` y `phase-3-validation.md` usan carga de página/HTTP 200 como aceptación, aunque eso no prueba los criterios funcionales.
- **Recomendación:** implementar operaciones y estados de UI, manejo de errores/autorización, listados y detalle; añadir pruebas de componente o evidencia manual reproducible por criterio.
- **Criterio de resolución:** cada criterio UI de ambas specs tiene `pass/fail/blocked`, enlace a prueba/evidencia y una interacción observable que modifica o consulta el estado real.

### H-004 — Quality gates y reintentos no son alcanzables end-to-end

- **Evidencia:** `AgentStudioExecution.cs` tiene `FailQualityGate`/`Retry`, pero `StudioController.cs` sólo expone create/approve/get/run; `IWorkflowExecutor.cs:10-20` completa todas las etapas sin resultado de gate.
- **Impacto:** la capacidad existe en el dominio pero no se puede demostrar desde runtime, persistencia y API; el límite de tres iteraciones no es un control operativo.
- **Recomendación:** modelar resultado de etapa/gate, persistir actor/motivo/evidencia, exponer casos de uso de fallo y retry y bloquear tras la tercera iteración.
- **Criterio de resolución:** prueba end-to-end demuestra `Running → Blocked → PendingApproval` hasta dos reintentos y `Blocked → Failed` al tercero, sin ejecutar etapas posteriores a un gate fallido.

## Medium

### M-001 — Estado de fase e instrucciones están desalineados

- **Evidencia:** `AGENTS.md:25-27` describe inicio de Fase 1; `PLAN.md:356-366` declara Fases 0–3 completadas; `README.md:20-24` repite el número 3 y mezcla nombres; `PLAN.md:329-345` conserva mensaje de arranque para ejecutar Fases 0 y 1.
- **Resolución:** actualizar AGENTS, README y mensaje de arranque al estado real, o etiquetar explícitamente esos bloques como históricos. Añadir una única tabla de fases como fuente de verdad.
- **Criterio de resolución:** una búsqueda de estado no encuentra instrucciones contradictorias y un proyecto nuevo identifica inequívocamente la siguiente fase.

### M-002 — Layout de Spec Kit y flujo Codex no están demostrados como reutilizables

- **Evidencia:** sólo existe `.specify/memory/constitution.md`; las plantillas están en `templates/`; `docs/getting-started.md:5-16` indica copiar plantillas pero no documenta comandos `specify` de creación/validación ni prueba en checkout limpio.
- **Resolución:** elegir el layout compatible con la versión registrada de Spec Kit, inicializar `.specify/templates/` si corresponde o documentar el adaptador de raíz, y probar el flujo desde checkout limpio con Codex.
- **Criterio de resolución:** un usuario nuevo puede crear spec/plan/tasks y ejecutar validación sin conocimiento oral; la evidencia incluye versión, comandos y resultados.

### M-003 — Criterios de aceptación y reportes se contradicen

- **Evidencia:** `specs/001-agent-registry/spec.md:38-49` y `specs/002-agent-studio/spec.md:41-50` conservan `[ ]`; los reportes/validaciones declaran `pass`. `docs/validation/phase-3-validation.md` declara 36 tests, mientras las suites auditadas ejecutan 19 Registry + 9 Studio = 28.
- **Resolución:** usar `pass|fail|blocked` con evidencia por criterio, corregir conteos y no declarar fase completada si hay criterios bloqueados. Generar el conteo desde una ejecución reproducible.
- **Criterio de resolución:** cero criterios ambiguos, cero conteos incompatibles y cada afirmación de validación enlaza a comando/test/evidencia.

### M-004 — Tareas duplicadas y persistencia con tracking ambiguo

- **Evidencia:** `specs/002-agent-studio/tasks.md:8-9` repite T004 con estados `done` y `bloqueada`. `SqliteStudioRepository.cs:12,41-47` mantiene un diccionario por scope y guarda dos veces por operación.
- **Resolución:** corregir el identificador/estado de T004; definir una unidad de trabajo clara, una transacción por operación y concurrencia optimista si el runtime conserva tracking.
- **Criterio de resolución:** todas las tareas tienen ID único y estado único; tests prueban rehidratación, actualización concurrente y una sola persistencia observable.

### M-005 — No hay CI versionada ni gates automatizados de arquitectura

- **Evidencia:** no hay archivos rastreados en `.github/workflows/`; tampoco hay NetArchTest, script equivalente o test que falle ante una referencia ilegal. Los gates son comandos manuales y referencias textuales.
- **Resolución:** añadir CI de restore/build/test, validación documental, auditoría de dependencias y arquitectura; convertir checks esenciales en required status checks.
- **Criterio de resolución:** un PR con fallo de build, test, documentación, dependencia vulnerable o dependencia Domain → Infrastructure no puede satisfacer el gate.

### M-006 — Stack documentado diverge del stack implementado

- **Evidencia:** `PLAN.md:107` declara Radzen, pero ningún `*.csproj` tiene `PackageReference` de Radzen y las páginas usan HTML básico.
- **Resolución:** eliminar Radzen del stack del MVP o implementarlo con decisión y evidencia; registrar el alcance real.
- **Criterio de resolución:** README, PLAN, specs y proyectos declaran el mismo stack, o la diferencia está justificada por ADR.

## Low

### L-001 — Contratos no declaran herramientas ni riesgos por comando

- **Evidencia:** los cinco bloques de agente declaran contexto/permisos/outputs, pero no `tools`, argumentos permitidos, riesgo ni gateway responsable.
- **Resolución:** añadir allowlist explícita y mapear cada herramienta a un control verificable.
- **Criterio de resolución:** cada herramienta declarada tiene control, ruta, límites y prueba negativa.

### L-002 — Constitución y contratos tienen política de versión ambigua

- **Evidencia:** `.specify/memory/constitution.md:3` es `0.1.0-draft`; agentes son `0.1.0`; `VERSION` es `0.2.0`.
- **Resolución:** documentar si son versiones independientes o actualizar constitución y contratos conforme a una política semántica.
- **Criterio de resolución:** una tabla de compatibilidad explica qué versión gobierna cada artefacto y qué cambio requiere ADR/revisión.

### L-003 — Assets Bootstrap generados son voluminosos y no tienen decisión documentada

- **Evidencia:** gran cantidad de archivos bajo `src/*/wwwroot/lib/bootstrap/dist/`.
- **Resolución:** decidir si se versionan para reproducibilidad o se gestionan mediante paquete/asset pipeline; documentar mantenimiento y licencias.
- **Criterio de resolución:** origen, versión y estrategia de actualización de assets documentados y reproducibles.

## Orden recomendado de remediación

1. H-001 y H-002: identidad, autorización y validación de catálogos.
2. H-004: gates/reintentos alcanzables y probados.
3. H-003: UI y aceptación real de Registry/Studio.
4. M-001..M-006: corregir trazabilidad, Spec Kit, CI, arquitectura y stack.
5. Repetir build, tests, validadores y esta auditoría; sólo entonces preparar ADR, threat model, prueba de carga y criterio operativo para una capacidad concreta de Fase 4.

## Decisión de fase

**NO GO.** No iniciar Fase 4 hasta cerrar los cuatro High, resolver la contradicción de aceptación y obtener aprobación humana del cierre.

## Seguimiento de remediación — Agent Studio

La implementación posterior a esta auditoría remedia parcialmente los High del alcance Agent Studio:

- H-001: API key obligatoria y política `HumanApprover` añadidas; Registry API aún requiere el mismo control.
- H-002: objetivos `agentId/workflow` deben aprobarse explícitamente y quedan persistidos; aún falta comprobar existencia/estado `Active` consultando Agent Registry.
- H-003: `/studio` ahora lista proyectos/ejecuciones y permite crear proyectos, aprobar objetivos, crear, aprobar, ejecutar, fallar gates y reintentar.
- H-004: endpoints `fail-gate` y `retry` añadidos con pruebas HTTP.

El dictamen global debe reevaluarse con una auditoría de seguimiento después de fusionar la remediación.
