# AGENTS.md

## Propósito

Este repositorio contiene el estándar reutilizable de desarrollo asistido por agentes de MAK. El plan maestro es [`PLAN.md`](PLAN.md); debe leerse antes de modificar el repositorio.

## Reglas obligatorias

1. Trabajar por fases y no iniciar una fase posterior si el quality gate anterior no está satisfecho.
2. No implementar funcionalidad sin una especificación aprobada, alcance y criterios de aceptación.
3. Mantener el núcleo independiente de proveedores de modelos y herramientas concretas.
4. No incluir secretos, credenciales, datos de producción ni información sensible en archivos, prompts, logs o commits.
5. Todo cambio arquitectónico requiere un ADR en `docs/adr/`.
6. Las declaraciones de permisos deben corresponder a controles verificables; la documentación por sí sola no concede permisos.
7. Validar enlaces, ejemplos, consistencia entre artefactos y quality gates antes de cerrar una fase.
8. La integración final y los cambios críticos requieren aprobación humana.

## Convenciones

- Documentación operativa en español; nombres técnicos y de código en inglés cuando sea conveniente.
- Versionado semántico para releases del estándar.
- Markdown es la fuente de verdad para especificaciones, contratos, decisiones y evidencias documentales.
- Usar worktrees aislados para cambios de implementación cuando exista código ejecutable.

## Alcance actual

La Fase 0 está cerrada y el repositorio inicia Fase 1. No crear todavía Agent Studio ni un runtime de agentes. Registrar bloqueos y decisiones en los artefactos correspondientes.
