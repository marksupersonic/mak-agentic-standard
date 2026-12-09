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

## Agent Studio local

Agent Studio requiere una clave local para sus APIs. Nunca la guardes en Git:

```bash
export MAK_API_KEY='local-development-key'
export MAK_API_ACTOR='mark'
export MAK_API_ACTOR_TYPE='human'
```

El cliente Blazor envía estos valores mediante configuración de entorno:

```bash
MAK_API_KEY="$MAK_API_KEY" \
MAK_API_ACTOR="$MAK_API_ACTOR" \
dotnet run --project src/Mak.AgentStudio.Web --urls http://localhost:5100
```

La API valida `X-MAK-API-KEY` y exige actor humano para aprobar objetivos, ejecuciones, quality gates y reintentos. La UI usa Blazor Interactive Server y Radzen; los eventos de formularios requieren `AddInteractiveServerComponents`. Esta autenticación por API key es una protección de desarrollo local; antes de producción debe sustituirse por un proveedor de identidad y rotación de secretos.
