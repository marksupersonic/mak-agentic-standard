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

Las Fases 0–3 están cerradas y el MVP está publicado. La Fase 4 requiere necesidad demostrada, ADR, threat model, prueba de carga y criterio operativo antes de iniciar. Registrar bloqueos y decisiones en los artefactos correspondientes.
