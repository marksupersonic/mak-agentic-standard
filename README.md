# MAK Agentic Standard

Estándar reutilizable para desarrollo de software asistido por agentes, basado en especificaciones, Clean Architecture, permisos explícitos, quality gates y supervisión humana.

## Estado

Versión: `0.2.0`. El MVP del estándar, Agent Registry y Agent Studio mínimo están completados. Consulta [`PLAN.md`](PLAN.md) para el alcance completo y el roadmap.

## Principios

- Specification First
- Clean Architecture y Domain Integrity
- Agent Specialization
- Testability y Security by Design
- Human Governance y Traceability
- Provider Independence

## Fases

1. Preparación y decisiones
2. Estándar reutilizable v0.1.0
3. Agent Registry y Agent Studio mínimo v0.2.0
3. Proyecto piloto Agent Registry
4. Agent Studio mínimo

No se debe iniciar una fase posterior sin la evidencia y aprobación definidas en el plan.

## Prerrequisitos

Las versiones verificadas del entorno están registradas en [`docs/tool-versions.md`](docs/tool-versions.md). El flujo requiere Git, .NET, `uv` y Spec Kit; las herramientas de proveedores son opcionales y no forman parte del núcleo.

## Estructura inicial

- `AGENTS.md`: reglas para agentes y colaboradores.
- `.specify/memory/constitution.md`: constitución normativa.
- `docs/adr/`: decisiones arquitectónicas versionadas.
- `PLAN.md`: plan maestro.
