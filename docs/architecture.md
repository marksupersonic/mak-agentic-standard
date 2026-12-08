# Arquitectura del estándar

MAK Agentic Standard separa Constitution Core, Agent Domain, Agent Application, Tool Adapters e Infrastructure. El núcleo permanece independiente del proveedor de modelos.

Los workflows del MVP son secuenciales: especificación → planificación → implementación → QA → revisión → aprobación humana. Los agentes operan con worktrees aislados y permisos explícitos; el orquestador y el gateway deben hacer cumplir esos permisos.

## Trazabilidad

Cada cambio debe enlazar spec, plan, tareas, commit, resultados de validación y aprobación. Un gate fallido bloquea el siguiente paso y después de tres iteraciones se escala a una persona.
