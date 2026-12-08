# Estándar de seguridad

- Aplicar mínimo privilegio por agente, herramienta, ruta y comando.
- Aislar ejecuciones en worktree y usar contenedor cuando el riesgo lo requiera.
- Validar rutas y bloquear escapes del workspace.
- Nunca conceder acceso directo a producción en el MVP.
- No poner secretos en prompts, logs, commits o artefactos.
- Revisar dependencias y crear threat model antes de conectar servicios externos.
- Registrar decisiones y herramientas sin almacenar datos sensibles.
