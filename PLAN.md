# PLAN.md — MAKBot Agentic Standard y MAK Agent Studio

**Versión:** 0.1.0-draft  
**Estado:** plan maestro pendiente de aprobación y ejecución  
**Idioma operativo:** español; nombres de código y artefactos técnicos en inglés cuando convenga  
**Primer objetivo:** construir `makbot-agentic-standard v0.1.0` antes de iniciar `MAK Agent Studio`

## 1. Propósito

Este documento define el plan de implementación de una arquitectura de desarrollo de software asistido por agentes para proyectos .NET. El resultado debe ser reproducible, auditable y utilizable con Codex, OpenCode, GitHub Copilot u otros proveedores compatibles.

El plan separa dos productos:

1. **MAKBot Agentic Standard:** repositorio de estándares, constitución, contratos de agentes, workflows, plantillas y skills reutilizables.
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
| Tool Adapters | Adaptadores para modelos, Codex, OpenCode, Spec Kit, Git, MCP y CI |
| Infrastructure | Persistencia, sandbox, mensajería, observabilidad y secretos |

El núcleo debe ser independiente de OpenAI, Anthropic, GitHub, Microsoft Agent Framework y cualquier proveedor concreto. Los proveedores se integran mediante puertos y adaptadores.

### 3.2 Patrones de coordinación

- **Sequential:** specification → architecture → implementation → QA → review.
- **Parallel:** tareas independientes después de fijar contratos y límites.
- **Evaluator–Optimizer:** Developer entrega; QA/Reviewer evalúan; Developer corrige con un máximo de tres iteraciones.
- **Supervisor:** Orchestrator delega, controla estados, aplica permisos y escala conflictos a una persona.

En el MVP los workflows serán principalmente secuenciales y deterministas. La delegación dinámica y la concurrencia quedan fuera hasta que existan métricas y controles suficientes.

## 4. Roadmap por fases

### Criterio de alcance del MVP

En este plan, **MVP** significa la validación del estándar mediante un piloto mínimo, no la construcción de Agent Studio:

- **MVP del estándar (Fases 0–1):** artefactos reutilizables y validados documentalmente.
- **MVP de validación (Fase 2):** piloto Agent Registry que demuestra el flujo completo con una funcionalidad pequeña.
- **Agent Studio (Fase 3):** producto posterior; no es requisito para declarar terminado el MVP de validación.

La Fase 2 sólo comienza tras la aprobación humana de la Fase 1. La Fase 3 sólo comienza tras revisar los resultados del piloto y aprobar su alcance mediante una spec.

### Fase 0 — Preparación y decisiones

**Objetivo:** confirmar el alcance y crear el repositorio base sin construir todavía el runtime.

**Tareas:**

- crear `makbot-agentic-standard`;
- registrar las decisiones iniciales en `docs/adr/`;
- definir convenciones de nombres, versionado y revisión;
- documentar prerrequisitos de .NET, Git, Spec Kit, Codex y OpenCode;
- establecer que `main` requiere revisión humana;
- nombrar a una persona responsable de aprobar alcance, ADRs y cierre de fase;
- aprobar el alcance del MVP y los criterios de aceptación de las Fases 1 y 2;
- registrar riesgos iniciales y las decisiones que quedan abiertas.

**Entregables:** repositorio inicial, `README.md`, `AGENTS.md`, constitución, ADRs aprobados y registro de riesgos con responsables.

**Quality Gate:** una persona ajena al diseño puede, siguiendo `README.md`, identificar el propósito, preparar el entorno, proponer un cambio y localizar el proceso de aprobación sin depender de contexto oral. Registrar la revisión y sus observaciones.

### Fase 1 — MAKBot Agentic Standard v0.1.0

**Objetivo:** producir el estándar reutilizable que gobernará cualquier proyecto piloto.

**Tareas:**

- definir los cinco contratos de agente del MVP;
- crear estándares de arquitectura, código, seguridad, base de datos y pruebas;
- crear workflows `feature`, `bugfix` y `refactor`;
- crear plantillas para especificación, plan, tareas, ADR y reporte de validación;
- documentar y validar estructuralmente las integraciones de Codex y OpenCode, además del flujo con Spec Kit;
- mantener `AGENTS.md` y `.agents/skills/` como capa compartida, con adaptadores nativos por cliente;
- añadir ejemplos mínimos, sin credenciales ni dependencias propietarias;
- añadir validadores automáticos para enlaces internos, estructura requerida y sintaxis de YAML;
- crear una matriz que relacione cada principio, contrato y gate con su evidencia de validación;
- probar al menos un flujo de ejemplo de principio a fin en un repositorio limpio.

**Entregables:** `makbot-agentic-standard v0.1.0`, changelog, documentación y suite de validación documental.

**Quality Gate:**

1. Los validadores documentales terminan sin errores y su comando está documentado.
2. Cada workflow referencia artefactos y roles existentes; YAML y ejemplos pasan validación automatizada.
3. Cada criterio de aceptación del flujo de ejemplo tiene resultado `pass`, `fail` o `blocked` y evidencia enlazada.
4. Las pruebas negativas demuestran que el rol Developer no puede escribir fuera de sus rutas autorizadas ni cambiar constitución, permisos o gates.
5. Una revisión humana aprueba la versión y las excepciones pendientes quedan registradas con responsable y fecha objetivo.

La declaración de permisos en Markdown/YAML es descriptiva por sí sola: el estándar debe indicar qué componente los hace cumplir y cómo se verifica esa aplicación. Si no existe aún runtime, el gate valida el contrato y el prototipo de enforcement, y marca explícitamente lo que sólo podrá probarse en la Fase 2.

### Fase 2 — Proyecto piloto Agent Registry

**Objetivo:** validar el estándar construyendo un registro mínimo de agentes.

**Alcance funcional:** crear, consultar, actualizar, activar y desactivar agentes; mostrar nombre, versión, rol, capacidades, permisos y estado.

**Stack candidato, sujeto a ADR y a la spec del piloto:** .NET 10, ASP.NET Core, Blazor, Radzen, EF Core, SQL Server y xUnit. No incorporar componentes que el alcance aprobado no necesite. Confirmar soporte y versiones vigentes antes de fijarlas en código y registrar las versiones efectivamente usadas.

El primer incremento debe probar el flujo de trabajo con el mínimo de infraestructura posible. La interfaz y la persistencia se incluyen sólo si son necesarias para validar los criterios de aceptación del Agent Registry.

**Quality Gate:** todos los criterios de la spec tienen evidencia; build y pruebas pasan en entorno limpio; las pruebas de autorización cubren accesos permitidos y denegados; no hay vulnerabilidades críticas/altas sin una excepción aprobada; se revisan las dependencias arquitectónicas; y una persona aprueba el cambio.

### Fase 3 — Agent Studio mínimo

**Objetivo:** convertir el flujo validado en una aplicación supervisable.

**Capacidades:** proyectos, agentes, ejecuciones, estados, aprobaciones, evidencias, logs resumidos y configuración no sensible.

**Posibles componentes posteriores:** Microsoft Agent Framework, abstracción de modelos mediante `Microsoft.Extensions.AI`, MCP, OpenTelemetry y sandbox por worktree.

**Quality Gate:** ninguna ejecución puede saltarse permisos, quality gates ni aprobaciones configuradas.

### Fase 4 — Escalamiento controlado

Evaluar sólo después del MVP: Redis para working memory, SQL Server para historial, RabbitMQ para eventos, vector store para recuperación semántica, Docker para sandbox, CI/CD y cliente .NET MAUI. Cada incorporación requiere ADR, threat model, prueba de carga y criterio de operación.

No se incorporará una tecnología por anticipación: cada propuesta debe identificar el problema observado, la alternativa más simple evaluada, el coste operativo, el plan de salida y métricas que justificarían mantenerla.

## 4.1 Criterios de éxito y no objetivos

Se considera validado el enfoque cuando un equipo puede, desde un entorno limpio:

- aplicar el estándar a una feature pequeña sin instrucciones orales;
- seguir el flujo y encontrar evidencia enlazada para especificación, tareas, pruebas, revisión y aprobación;
- detectar una tarea no aprobada o un permiso denegado antes de integrar cambios;
- repetir las validaciones documentales y de software mediante comandos documentados.

No se medirá el éxito por cantidad de agentes, velocidad sin línea base, porcentaje de código generado ni autonomía. La automatización no sustituye aprobación humana ni demuestra por sí sola calidad o seguridad.

## 5. Estructura del repositorio estándar

```text
makbot-agentic-standard/
├── AGENTS.md
├── README.md
├── CHANGELOG.md
├── LICENSE
├── .gitignore
├── .specify/
│   ├── memory/constitution.md
│   └── templates/{spec.md,plan.md,tasks.md}
├── agents/
│   ├── orchestrator.md
│   ├── architect.md
│   ├── developer.md
│   ├── qa.md
│   └── reviewer.md
├── .agents/skills/
│   ├── clean-architecture/SKILL.md
│   ├── dotnet/SKILL.md
│   ├── blazor/SKILL.md
│   ├── entity-framework/SKILL.md
│   ├── testing/SKILL.md
│   ├── mak-feature/SKILL.md
│   ├── mak-bugfix/SKILL.md
│   └── mak-refactor/SKILL.md
├── .codex/
│   └── config.toml
├── .opencode/
│   ├── agents/
│   └── commands/
├── opencode.jsonc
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
├── docs/
│   ├── architecture.md
│   ├── getting-started.md
│   ├── validation-map.md
│   ├── tool-versions.md
│   ├── risks.md
│   ├── adr/
│   │   └── proposed/
│   ├── validation/
│   └── integrations/
├── specs/
│   └── NNN-feature/{spec.md,plan.md,tasks.md}
└── scripts/validate_docs.py
```

Estructura recomendada para los proyectos consumidores:

```text
Project/
├── AGENTS.md
├── .specify/
├── .agents/skills/       # shared Codex/OpenCode skills
├── .codex/               # optional project-scoped Codex config
├── .opencode/            # OpenCode-native agents and commands
├── opencode.jsonc        # OpenCode project config
├── workflows/            # portable declarations; not auto-executed
├── specs/001-feature/{spec.md,plan.md,tasks.md,contracts/}
├── docs/{architecture/,adr/}
├── src/
├── tests/
└── .github/workflows/
```

`AGENTS.md` y `.agents/skills/` son descubrimientos nativos/compatibles de Codex y OpenCode. `.codex/`, `.opencode/` y `opencode.jsonc` son específicos de cada cliente. `agents/` y `workflows/` contienen contratos normativos: ninguno de los dos clientes ejecuta automáticamente el YAML. El runtime debe cargar explícitamente sólo los artefactos autorizados.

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

## 7. Codex, OpenCode y flujo operativo

Spec Kit será la base del desarrollo dirigido por especificaciones. Codex y OpenCode consumen el mismo `AGENTS.md` y las skills ubicadas en `.agents/skills/`; sus configuraciones de agentes, permisos y comandos son distintas y se mantienen en adaptadores separados. Ningún cliente convierte por sí solo los archivos `workflows/*.yaml` en una ejecución segura o determinista.

Guías y artefactos de integración:

- [`docs/integrations/codex.md`](docs/integrations/codex.md): AGENTS.md, skills, configuración de sandbox/aprobaciones y límites de subagentes.
- [`docs/integrations/opencode.md`](docs/integrations/opencode.md): `opencode.jsonc`, agentes, comandos y permisos V2.
- `AGENTS.md`: instrucciones compartidas; no es enforcement.
- `.agents/skills/`: skills compatibles para descubrimiento de ambos clientes.
- `.codex/config.toml` y `.opencode/`: adaptadores nativos, revisados por separado.

Prerrequisitos a comprobar en la máquina de desarrollo:

```bash
uv --version
git --version
dotnet --info
specify check
```

Si Spec Kit no está instalado, documentar la versión y seguir la documentación oficial vigente antes de instalarlo. El plan no fija una versión que pueda quedar obsoleta; la versión usada debe registrarse en `docs/tool-versions.md`.

Las versiones exactas y validaciones de cada cliente se registran en `docs/tool-versions.md`. No se incluye un modelo, proveedor ni credencial en los archivos compartidos. Si un cliente no está instalado, sus artefactos se consideran documentados pero no probados en runtime.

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

### Aplicación y verificación de controles

- Para cada permiso se especifican el sujeto, recurso, operación, alcance y mecanismo de enforcement; los permisos no definidos se deniegan por defecto.
- Los comandos y herramientas permitidos se enumeran explícitamente; comandos desconocidos requieren aprobación.
- Las pruebas incluyen casos permitidos y denegados, intento de modificar archivos protegidos, escape de rutas y acceso a secretos.
- Los logs registran actor, acción, resultado, referencia de tarea y aprobación, pero no prompts o salidas que puedan contener secretos sin una política explícita de retención/redacción.
- Se documentan límites y fallos conocidos: worktree no es una frontera de seguridad equivalente a un sandbox del sistema operativo.

Antes de conectar herramientas externas, credenciales o datos no públicos, se requiere threat model aprobado, alcance de datos, política de retención y procedimiento de respuesta ante incidentes.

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

### Evidencia mínima por ejecución

Cada ejecución debe producir un manifiesto con identificador, commit base, spec/tareas aplicables, agentes y versiones, herramientas usadas, comandos de validación, resultados, enlaces a logs sanitizados, decisiones y aprobaciones. Los estados permitidos de un gate son `pass`, `fail` y `blocked`; `blocked` nunca equivale a aprobado. No se almacenan secretos en el manifiesto.

## 10. Entregables y definición de terminado

### Entregables de Fase 1

- repositorio `makbot-agentic-standard`;
- `AGENTS.md` y `README.md`;
- constitución v0.1.0;
- cinco definiciones de agente;
- integración compartida Codex/OpenCode (`AGENTS.md` y `.agents/skills/`);
- adaptadores nativos Codex/OpenCode documentados y validados estructuralmente;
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

Además, el cierre debe registrar fecha, responsable, versión/revisión del estándar, excepciones aceptadas, riesgos transferidos a la fase siguiente y enlaces a la evidencia. Los criterios sin evidencia permanecen abiertos; no se infieren como cumplidos.

## 11. Límites explícitos del MVP

El MVP **sí incluye**: cinco agentes, ejecución secuencial, especificaciones en Markdown, worktrees, permisos básicos, trazabilidad documental, pruebas, revisión humana y un piloto Agent Registry.

El MVP **no incluye**: quince agentes especializados, auto-merge, acceso a producción, modificación autónoma de permisos, aprendizaje autónomo, memoria vectorial obligatoria, Redis, RabbitMQ, microservicios, despliegue multi-cloud, facturación, optimización avanzada de costos, cliente móvil, concurrencia libre ni una interfaz completa de Agent Studio.

La ausencia de estos componentes es intencional. Sólo se incorporan después de demostrar una necesidad real y aprobar el ADR correspondiente.

## 12. Instrucciones para Codex y OpenCode

Lee completamente este archivo antes de actuar. Inspecciona el repositorio y el entorno; no asumas que existen herramientas, versiones o integraciones. No modifiques repositorios ajenos al alcance.

Ejecuta las fases en orden. Comienza por Fase 0 y Fase 1: crea y valida `makbot-agentic-standard v0.1.0` antes de iniciar Agent Studio. La Fase 1 requiere aprobación humana antes de iniciar la Fase 2. Mantén el progreso, decisiones, riesgos y bloqueos en los artefactos correspondientes.

Usa `AGENTS.md` como guía común, skills desde `.agents/skills/` y el adaptador correspondiente al cliente activo. No asumas que Codex y OpenCode aplican las mismas reglas de permisos, sandbox, descubrimiento de agentes o ejecución de workflows; valida cada cliente por separado.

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

### Mensaje de arranque para OpenCode

> Lee `AGENTS.md`, `PLAN.md`, `.specify/memory/constitution.md` y la guía en `docs/integrations/opencode.md`. Usa el agente `orchestrator` y los comandos `/feature`, `/bugfix` o `/refactor` sólo con una spec aprobada. Sigue los gates y permisos configurados; detente ante aprobaciones faltantes. La configuración de OpenCode es una capa de permisos de herramientas, no un sandbox del sistema operativo.

## 13. Registro inicial de decisiones

- **ADR-0001:** construir primero el estándar reutilizable antes de Agent Studio.
- **ADR-0002:** iniciar con cinco agentes y roles explícitos.
- **ADR-0003:** usar Git y Markdown como fuente de verdad para specs, contratos, decisiones y código.
- **ADR-0004:** mantener el núcleo independiente del proveedor de IA.
- **ADR-0005:** posponer Redis, RabbitMQ, vector store, microservicios y acceso productivo hasta que exista necesidad demostrada.

Estas decisiones se formalizaron en ADR-0001 a ADR-0005 y fueron aceptadas con aprobación humana el 2026-12-09. Cada ADR conserva contexto, alternativas, decisión, consecuencias, responsable, estado (`proposed`, `accepted`, `rejected`, `superseded`), fecha y evidencia de aprobación. En general, ninguna decisión en estado `proposed` se trata como aprobada.

## 14. Riesgos iniciales y mitigaciones

| Riesgo | Mitigación / condición para avanzar |
|---|---|
| Permisos declarados pero no aplicados | No afirmar enforcement sin pruebas negativas; documentar límite del prototipo y bloquear integraciones sensibles. |
| Alcance del piloto crece hacia Agent Studio | Mantener spec independiente para Fase 2; cambios de alcance requieren aprobación y actualización de estimación. |
| Herramientas o versiones cambian | Registrar versiones usadas, validar en entorno limpio y revisar compatibilidad antes de cada release. |
| Evidencia contiene secretos o datos privados | Sanitizar antes de persistir; minimizar contenido y definir acceso/retención antes de conectar servicios externos. |
| Éxito basado sólo en una demo | Repetir el flujo desde un entorno limpio y conservar comandos y resultados reproducibles. |
| Coste o duración de agentes no controlados | Definir límites por ejecución y registrar consumo cuando la plataforma lo permita; cancelar al exceder límites. |

Cada riesgo debe tener responsable y estado antes de cerrar la fase correspondiente.

## 15. Estado del plan

| Fase | Estado | Evidencia requerida |
|---|---|---|
| 0 — Preparación | En curso; revisión independiente pendiente | repositorio, ADRs aceptados y prerrequisitos |
| 1 — Standard v0.1.0 | En curso; validación runtime pendiente | artefactos, contratos, validación automatizada y pruebas por cliente |
| 2 — Agent Registry | Pendiente | spec, código, pruebas y revisión |
| 3 — Agent Studio mínimo | Pendiente | runtime supervisable y gates |
| 4 — Escalamiento | Fuera del MVP | ADR y necesidad demostrada |

**Progreso inicial (2026-12-09):** creados los artefactos base de las Fases 0 y 1, cinco contratos, estándares, workflows, plantillas y adaptadores para Codex/OpenCode. `python3 scripts/validate_docs.py`, `git diff --check`, `opencode debug config` y `opencode debug agents` pasan; evidencia y bloqueos: `docs/validation/phase-0-1-bootstrap.md` y `docs/validation/codex-opencode-adapters.md`. ADR-0001 a ADR-0005 fueron aceptados por aprobación explícita del usuario; se seleccionó MIT y se registró a Mark Supersonic como titular de copyright. Siguen pendientes la revisión independiente, la validación live de comandos/permisos OpenCode, la instalación/validación de Codex y la prueba de enforcement real. La Fase 2 no ha comenzado.

**Regla de cierre:** no marcar una fase como completada sólo porque sus archivos fueron creados; debe existir evidencia de validación y aprobación.
