# Instrucciones para agentes y colaboradores

Estas instrucciones son la capa común para Codex y OpenCode. Los adaptadores de cada cliente viven en `.codex/` y `.opencode/`; los roles normativos permanecen en `agents/`, y las skills compartidas en `.agents/skills/`.

## Antes de actuar

1. Lee `PLAN.md`, `.specify/memory/constitution.md` y los artefactos de la tarea.
2. No implementes trabajo sin spec aprobada y criterios de aceptación verificables.
3. Inspecciona el estado del repositorio y conserva cambios que no sean tuyos.
4. Si falta información o una aprobación, registra el bloqueo y pregunta; no la inventes.

## Alcance y permisos

- Trabaja sólo en tareas aprobadas y dentro de las rutas autorizadas por el contrato del agente.
- Deniega por defecto herramientas, comandos, rutas y recursos no especificados.
- No accedas a producción ni expongas secretos en prompts, código, logs o artefactos.
- No modifiques constitución, permisos, quality gates ni reglas de aprobación para eludir controles.
- Usa un worktree aislado para cambios de software cuando el entorno lo permita; el worktree no sustituye un sandbox de seguridad.

## Calidad y evidencia

- Conserva pruebas y resultados reales; nunca alteres resultados para hacer pasar un gate.
- Todo criterio de aceptación termina con `pass`, `fail` o `blocked`; `blocked` no equivale a aprobación.
- Registra decisiones en ADRs y enlaza evidencia al commit y a la spec correspondiente.
- Detente y escala tras tres iteraciones fallidas o ante un riesgo de seguridad.
- No hagas merge ni cambies ramas protegidas; la integración final es humana.

## Cambios a este estándar

Los cambios normativos requieren spec, revisión humana, validación documental y actualización del changelog. Los agentes pueden proponer cambios, pero no aprobarlos.

## Clientes compatibles

- **Codex:** usa `AGENTS.md`, skills `.agents/skills/` y configuración opcional `.codex/config.toml` si el usuario confía el proyecto.
- **OpenCode:** usa `AGENTS.md`, skills `.agents/skills/`, `opencode.jsonc`, agentes `.opencode/agents/` y comandos `.opencode/commands/`.
- Los archivos de cliente adaptan el contrato; no reemplazan aprobaciones humanas, sandbox del sistema operativo ni controles externos.
