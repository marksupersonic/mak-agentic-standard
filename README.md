# MAKBot Agentic Standard

Estándar reutilizable para desarrollar software con agentes de IA de forma especificada, trazable y supervisada por personas.

## Estado

Versión objetivo: `0.1.0`. Este repositorio contiene el plan maestro y los artefactos iniciales de las Fases 0 y 1. Las fases no se consideran terminadas hasta que sus quality gates y aprobaciones estén documentados en [`PLAN.md`](PLAN.md).

## Principios

- Especificar y aprobar el alcance antes de implementar.
- Mantener las reglas de negocio independientes de frameworks y proveedores de IA.
- Dar a cada agente permisos mínimos y verificables.
- Probar cambios proporcionalmente al riesgo y conservar evidencia reproducible.
- Reservar decisiones críticas, excepciones y merge final a personas autorizadas.

## Empezar

1. Lee [`PLAN.md`](PLAN.md) y [`AGENTS.md`](AGENTS.md).
2. Comprueba las herramientas y versiones en [`docs/tool-versions.md`](docs/tool-versions.md).
3. Usa las plantillas de [`.specify/templates/`](.specify/templates/) para crear una spec, plan y tareas.
4. Ejecuta `python3 scripts/validate_docs.py` para validar los artefactos documentales.
5. No marques una fase como completada sin evidencia y aprobación humana.

## Estructura

- `agents/`: contratos neutrales de los cinco roles iniciales.
- `.agents/skills/`: skills compatibles con Codex y OpenCode.
- `.codex/` y `.opencode/`: adaptadores nativos por cliente; requieren revisión de sus políticas.
- `docs/integrations/`: guía de configuración y límites de ambos clientes.
- `standards/`: estándares de arquitectura, código, base de datos, seguridad y pruebas.
- `workflows/`: definiciones de flujo declarativas.
- `templates/` y `.specify/templates/`: plantillas reutilizables.
- `docs/adr/`: decisiones arquitectónicas; los ADRs iniciales requieren aprobación.
- `docs/validation/`: evidencias de validación y bloqueos abiertos.
- `scripts/`: validación documental sin dependencias externas.

## Compatibilidad

El núcleo es agnóstico respecto al proveedor. Hay adaptadores para Codex y OpenCode. Consulta [`docs/integrations/`](docs/integrations/README.md) antes de usar los archivos específicos de cada cliente. OpenCode v2.0.28 está disponible en el entorno; Codex CLI no está instalado, por lo que esa integración aún no se ha validado en runtime.

## Licencia

Este proyecto usa la licencia MIT. El aviso de copyright identifica a Mark Supersonic como titular.
