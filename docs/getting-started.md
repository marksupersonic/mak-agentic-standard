# Getting started

## Prerrequisitos

Instala Git, .NET, `uv` y Spec Kit. Comprueba las versiones contra [`tool-versions.md`](tool-versions.md) y ejecuta `specify check`.

## Flujo

1. Lee `AGENTS.md` y la constitución.
2. Crea una spec desde `templates/spec.md`.
3. Obtén aprobación humana.
4. Crea plan y tareas.
5. Ejecuta el workflow aplicable desde `workflows/` en un worktree.
6. Conserva evidencia usando `templates/validation-report.md`.
7. Solicita revisión y merge humano.

`.agents`, `.skills` y `.workflows` son convenciones explícitas de MAK; no son mecanismos universales de descubrimiento.
