# PLAN.md — MAK Agentic Standard y MAK Agent Studio

**Versión:** 0.2.0
**Estado:** MVP completado; escalamiento posterior pendiente
**Idioma operativo:** español; nombres de código y artefactos técnicos en inglés cuando convenga  
**Primer objetivo:** construir `mak-agentic-standard v0.1.0` antes de iniciar `MAK Agent Studio`

## 1. Propósito

Este documento define el plan de implementación de una arquitectura de desarrollo de software asistido por agentes para proyectos .NET. El resultado debe ser reproducible, auditable y utilizable con Codex, GitHub Copilot u otros proveedores compatibles.

El plan separa dos productos:

1. **MAK Agentic Standard:** repositorio de estándares, constitución, contratos de agentes, workflows, plantillas y skills reutilizables.
2. **MAK Agent Studio:** aplicación posterior para registrar, configurar, ejecutar y supervisar agentes y workflows.

La primera versión no pretende construir una plataforma autónoma completa. Pretende demostrar un flujo controlado de especificación → planificación → implementación → pruebas → revisión, con aprobación humana en los puntos críticos.

## 2. Principios obligatorios

La constitución de referencia para `.specify/memory/constitution.md` es la siguiente:

1. **Specification First:** ninguna funcionalidad se implementa sin especificación, alcance y criterios de aceptación.
2. **Clean Architecture:** las dependencias apuntan hacia el dominio; el dominio no depende de frameworks, proveedores de IA ni infraestructura.
3. **Domain Integrity:** las reglas de negocio viven en el dominio y tienen pruebas verificables.
4. **Agent Specialization:** cada agente tiene responsabilidad, contexto, herramientas, permisos y entregables explícitos.
5. **Testability:** cada cambio incluye pruebas proporcionales al riesgo.
6. **Security by Design:** los agentes no tienen acceso directo a producción ni a secretos fuera del alcance autorizado.
7. **Human Governance:** las decisiones arquitectónicas, cambios críticos y merge final requieren autorización humana.
8. **Traceability:** cada cambio se vincula con una especificación, tarea, commit y evidencia de validación.
9. **Provider Independence:** el núcleo no depende directamente de un proveedor de modelos.
10. **Continuous Improvement:** los estándares evolucionan mediante cambios versionados, revisados y aprobados.

## 3. Arquitectura objetivo

La arquitectura conceptual es **MAK Agentic Development Architecture (MADA)** y combina:

- desarrollo dirigido por especificaciones (SDD);
- Clean Architecture;
- colaboración multiagente con roles delimitados;
- supervisión humana;
- prácticas DevSecOps;
- workflows explícitos y trazables.

### 3.1 Capas del sistema

| Capa | Responsabilidad |
|---|---|
| Constitution Core | Principios, políticas, restricciones y estándares |
| Agent Domain | Agentes, especificaciones, tareas, estados, contratos y evidencias |
| Agent Application | Casos de uso, workflows, handoffs, reintentos y quality gates |
| Tool Adapters | Adaptadores para modelos, Codex, Spec Kit, Git, MCP y CI |
| Infrastructure | Persistencia, sandbox, mensajería, observabilidad y secretos |

El núcleo debe ser independiente de OpenAI, Anthropic, GitHub, Microsoft Agent Framework y cualquier proveedor concreto. Los proveedores se integran mediante puertos y adaptadores.

### 3.2 Patrones de coordinación

- **Sequential:** specification → architecture → implementation → QA → review.
- **Parallel:** tareas independientes después de fijar contratos y límites.
- **Evaluator–Optimizer:** Developer entrega; QA/Reviewer evalúan; Developer corrige con un máximo de tres iteraciones.
- **Supervisor:** Orchestrator delega, controla estados, aplica permisos y escala conflictos a una persona.

En el MVP los workflows serán principalmente secuenciales y deterministas. La delegación dinámica y la concurrencia quedan fuera hasta que existan métricas y controles suficientes.

## 4. Roadmap por fases

### Fase 0 — Preparación y decisiones

**Objetivo:** confirmar el alcance y crear el repositorio base sin construir todavía el runtime.

**Tareas:**

- crear `mak-agentic-standard`;
- registrar las decisiones iniciales en `docs/adr/`;
- definir convenciones de nombres, versionado y revisión;
- documentar prerrequisitos de .NET, Git, Spec Kit y Codex;
- establecer que `main` requiere revisión humana.

**Entregables:** repositorio inicial, `README.md`, `AGENTS.md`, constitución y ADR-0001.

**Quality Gate:** una persona puede entender el propósito, el flujo y la forma de contribuir sin depender de contexto oral.

### Fase 1 — MAK Agentic Standard v0.1.0

**Objetivo:** producir el estándar reutilizable que gobernará cualquier proyecto piloto.

**Tareas:**

- definir los cinco contratos de agente del MVP;
- crear estándares de arquitectura, código, seguridad, base de datos y pruebas;
- crear workflows `feature`, `bugfix` y `refactor`;
- crear plantillas para especificación, plan, tareas, ADR y reporte de validación;
- documentar el uso de Spec Kit con Codex;
- añadir ejemplos mínimos, sin credenciales ni dependencias propietarias.

**Entregables:** `mak-agentic-standard v0.1.0`, changelog, documentación y suite de validación documental.

**Quality Gate:** todos los artefactos son consistentes entre sí; los permisos declarados son verificables; una ejecución piloto puede producir evidencia de cada etapa.

### Fase 2 — Proyecto piloto Agent Registry

**Objetivo:** validar el estándar construyendo un registro mínimo de agentes.

**Alcance funcional:** crear, consultar, actualizar, activar y desactivar agentes; mostrar nombre, versión, rol, capacidades, permisos y estado.

**Stack objetivo:** .NET 10, ASP.NET Core, Blazor, Radzen, EF Core y xUnit. Para el MVP se adoptó SQLite como persistencia local, conforme a ADR-0006; SQL Server queda como opción de evolución y no es un requisito del MVP.

**Quality Gate:** la funcionalidad se implementa desde una spec, pasa pruebas, satisface las reglas de arquitectura y tiene revisión humana.

### Fase 3 — Agent Studio mínimo

**Objetivo:** convertir el flujo validado en una aplicación supervisable.

**Capacidades:** proyectos, agentes, ejecuciones, estados, aprobaciones, evidencias, logs resumidos y configuración no sensible.

**Posibles componentes posteriores:** Microsoft Agent Framework, abstracción de modelos mediante `Microsoft.Extensions.AI`, MCP, OpenTelemetry y sandbox por worktree.

**Quality Gate:** ninguna ejecución puede saltarse permisos, quality gates ni aprobaciones configuradas.

### Fase 4 — Escalamiento controlado

Evaluar sólo después del MVP: Redis para working memory, SQL Server para historial, RabbitMQ para eventos, vector store para recuperación semántica, Docker para sandbox, CI/CD y cliente .NET MAUI. Cada incorporación requiere ADR, threat model, prueba de carga y criterio de operación.

## 5. Estructura del repositorio estándar

```text
mak-agentic-standard/
├── AGENTS.md
├── README.md
├── CHANGELOG.md
├── LICENSE
├── .gitignore
├── .specify/
│   ├── memory/constitution.md
│   └── templates/
├── agents/
│   ├── orchestrator.md
│   ├── architect.md
│   ├── developer.md
│   ├── qa.md
│   └── reviewer.md
├── skills/
│   ├── clean-architecture/
│   ├── dotnet/
│   ├── blazor/
│   ├── entity-framework/
│   └── testing/
├── standards/
│   ├── architecture.md
│   ├── coding.md
│   ├── database.md
│   ├── security.md
│   └── testing.md
├── workflows/
│   ├── feature.yaml
│   ├── bugfix.yaml
│   └── refactoring.yaml
├── templates/
│   ├── spec.md
│   ├── plan.md
│   ├── tasks.md
│   ├── adr.md
│   └── validation-report.md
└── docs/
    ├── architecture.md
    ├── getting-started.md
    └── adr/
```

Estructura recomendada para los proyectos consumidores:

```text
Project/
├── AGENTS.md
├── .specify/
├── .agents/
├── .skills/
├── .workflows/
├── specs/001-feature/{spec.md,plan.md,tasks.md,contracts/}
├── docs/{architecture/,adr/}
├── src/
├── tests/
└── .github/workflows/
```

`.agents`, `.skills` y `.workflows` son convenciones de MAK; no deben presentarse como mecanismos universales de descubrimiento. El runtime debe cargar explícitamente los archivos autorizados.

## 6. Los cinco agentes del MVP

### Orchestrator

Coordina el workflow, valida precondiciones, asigna tareas, conserva estado, aplica límites de iteración y solicita aprobación humana. No implementa código ni puede aprobar su propia ejecución.

### Architect

Transforma la necesidad en especificación técnica, límites de contexto, contratos, riesgos y ADRs. No puede modificar producción ni saltarse la aprobación de decisiones significativas.

### Developer

Implementa únicamente tareas aprobadas en un worktree aislado. Produce código, pruebas y reporte de implementación. No modifica constitución, permisos, secretos ni rama protegida.

### QA

Ejecuta pruebas, verifica criterios de aceptación, inspecciona regresiones y documenta evidencia. No cambia el resultado de una prueba para hacerla pasar.

### Reviewer

Revisa calidad, arquitectura, seguridad, trazabilidad y deuda técnica. Puede rechazar o pedir cambios, pero la integración final es humana durante el MVP.

Contrato mínimo común de cada agente:

```yaml
agent:
  id: developer-agent
  version: 0.1.0
  objective: Implement approved work items.
  context: [AGENTS.md, .specify/memory/constitution.md, specs/**]
  permissions:
    read: [src/**, tests/**, specs/**, docs/**]
    write: [src/**, tests/**]
    deny: [production, secrets, protected-branches, constitution]
  execution:
    isolation: git-worktree
    max_iterations: 3
  quality_gates: [build-success, tests-pass, architecture-compliance]
  output: [source-code, tests, validation-report]
```

Declarar permisos no es suficiente: el orquestador, el gateway de herramientas y el sandbox deben hacerlos cumplir.

## 7. Spec Kit y flujo operativo

Spec Kit será la base del desarrollo dirigido por especificaciones. Codex leerá la constitución y los artefactos de la feature antes de actuar.

Prerrequisitos a comprobar en la máquina de desarrollo:

```bash
uv --version
git --version
dotnet --info
specify check
```

Si Spec Kit no está instalado, documentar la versión y seguir la documentación oficial vigente antes de instalarlo. El plan no fija una versión que pueda quedar obsoleta; la versión usada debe registrarse en `docs/tool-versions.md`.

Flujo por feature:

1. crear `spec.md` con problema, alcance, no-alcance y criterios de aceptación;
2. revisar y aprobar la especificación;
3. generar `plan.md` con arquitectura, contratos, datos y riesgos;
4. generar `tasks.md` con tareas pequeñas y verificables;
5. implementar en worktree aislado;
6. ejecutar build, pruebas, análisis y controles de seguridad;
7. revisar evidencia y crear ADRs si cambió una decisión;
8. solicitar aprobación humana para integrar.

## 8. Seguridad y gobernanza

- principio de mínimo privilegio por agente y herramienta;
- aislamiento por worktree y, cuando sea necesario, contenedor;
- prohibición de credenciales en prompts, logs, commits y artefactos;
- secretos sólo mediante el mecanismo autorizado del entorno;
- sin acceso directo a producción en el MVP;
- ramas protegidas y merge humano;
- límites de tiempo, costo, tokens, iteraciones y tamaño de cambios;
- registro de entradas, decisiones, herramientas, salidas y aprobaciones sin almacenar datos sensibles;
- validación de rutas para impedir escape del workspace;
- allowlist de comandos y herramientas;
- revisión de dependencias y vulnerabilidades;
- threat model antes de conectar herramientas externas o memoria persistente.

Los agentes no pueden modificar su propia constitución, permisos, quality gates, configuración de seguridad ni reglas de aprobación. Cualquier excepción requiere ADR y autorización humana.

## 9. Pruebas y Quality Gates

Cada fase debe incluir evidencia verificable:

- documentación: enlaces internos válidos y ejemplos reproducibles;
- compilación: build limpio sin warnings nuevos críticos;
- unitarias: dominio y casos de uso;
- integración: persistencia y adaptadores relevantes;
- arquitectura: dependencias dirigidas hacia el núcleo;
- seguridad: secretos ausentes, permisos aplicados y dependencias revisadas;
- workflow: estados válidos, reintentos limitados y handoffs trazables;
- aceptación: cada criterio de la spec tiene resultado `pass`, `fail` o `blocked`;
- revisión: observaciones resueltas o aceptadas explícitamente.

Un quality gate fallido bloquea la siguiente fase. El límite inicial es de tres iteraciones de corrección; después se escala a una persona.

## 10. Entregables y definición de terminado

### Entregables de Fase 1

- repositorio `mak-agentic-standard`;
- `AGENTS.md` y `README.md`;
- constitución v0.1.0;
- cinco definiciones de agente;
- estándares y workflows;
- plantillas Spec Kit;
- ADRs iniciales;
- `CHANGELOG.md` y guía de versionado;
- reporte de validación del estándar.

### Definition of Done

Una fase está terminada sólo cuando:

1. el alcance y el no-alcance están documentados;
2. todos los artefactos están versionados y revisados;
3. las pruebas y validaciones pasan o tienen una excepción aprobada;
4. los riesgos conocidos tienen responsable y seguimiento;
5. existe evidencia reproducible de los quality gates;
6. la documentación permite repetir el flujo desde un entorno limpio;
7. una persona autorizada aprueba el cierre.

## 11. Límites explícitos del MVP

El MVP **sí incluye**: cinco agentes, ejecución secuencial, especificaciones en Markdown, worktrees, permisos básicos, trazabilidad documental, pruebas, revisión humana y un piloto Agent Registry.

El MVP **no incluye**: quince agentes especializados, auto-merge, acceso a producción, modificación autónoma de permisos, aprendizaje autónomo, memoria vectorial obligatoria, Redis, RabbitMQ, microservicios, despliegue multi-cloud, facturación, optimización avanzada de costos, cliente móvil, concurrencia libre ni una interfaz completa de Agent Studio.

La ausencia de estos componentes es intencional. Sólo se incorporan después de demostrar una necesidad real y aprobar el ADR correspondiente.

## 12. Instrucciones para Codex

Lee completamente este archivo antes de actuar. Inspecciona el repositorio y el entorno; no asumas que existen herramientas, versiones o integraciones. No modifiques repositorios ajenos al alcance.

Ejecuta las fases en orden. Comienza por Fase 0 y Fase 1: crea y valida `mak-agentic-standard v0.1.0` antes de iniciar Agent Studio. Mantén el progreso, decisiones, riesgos y bloqueos en los artefactos correspondientes.

Antes de cada cambio relevante:

- identifica los archivos que cambiarán;
- verifica que la tarea esté respaldada por una spec aprobada;
- respeta permisos y worktree aislado;
- actualiza o crea un ADR si la decisión es arquitectónica;
- ejecuta los quality gates aplicables;
- detente y solicita aprobación ante una desviación significativa.

No avances si un gate está fallando. No inventes credenciales, requisitos, endpoints ni integraciones. Si una instrucción de este documento contradice una política de seguridad del entorno, prevalece la política de seguridad y debes reportar la discrepancia.

### Mensaje de arranque para Codex

> Lee completamente `PLAN.md` y utilízalo como plan maestro de implementación. Inspecciona el repositorio y el entorno de desarrollo. Identifica prerrequisitos y ejecuta la Fase 0 y la Fase 1 respetando la arquitectura, las restricciones y los criterios de aceptación establecidos. Mantén actualizado el progreso en los artefactos del proyecto. No avances a la siguiente fase sin satisfacer los Quality Gates. Documenta las decisiones arquitectónicas mediante ADRs y solicita aprobación para cualquier desviación significativa del plan.

## 13. Registro inicial de decisiones

- **ADR-0001:** construir primero el estándar reutilizable antes de Agent Studio.
- **ADR-0002:** iniciar con cinco agentes y roles explícitos.
- **ADR-0003:** usar Git y Markdown como fuente de verdad para specs, contratos, decisiones y código.
- **ADR-0004:** mantener el núcleo independiente del proveedor de IA.
- **ADR-0005:** posponer Redis, RabbitMQ, vector store, microservicios y acceso productivo hasta que exista necesidad demostrada.

Estas decisiones fueron formalizadas como ADRs aceptadas y aprobadas durante la Fase 0 mediante las PR #2 y #3.

## 14. Estado del plan

| Fase | Estado | Evidencia requerida |
|---|---|---|
| 0 — Preparación | Completada | PR #2, PR #3, constitución y ADRs aceptados |
| 1 — Standard v0.1.0 | Completada | PR #5, reporte de validación y release `0.1.0` |
| 2 — Agent Registry | Completada | PR #9, PR #10, PR #11 y aceptación UI |
| 3 — Agent Studio mínimo | Completada | PR #12, PR #13, PR #14, PR #15 y validación UI |
| 4 — Escalamiento | Fuera del MVP | ADR y necesidad demostrada |

**Regla de cierre:** no marcar una fase como completada sólo porque sus archivos fueron creados; debe existir evidencia de validación y aprobación.

**Nota de cierre del MVP:** las Fases 0–3 están completadas y cuentan con aprobación o validación documentada en `docs/approvals/phase-0-approval.md` y `docs/validation/phase-{1,2,3}-validation.md`. La Fase 4 no está pendiente de implementación del MVP: es una línea de evolución posterior.
