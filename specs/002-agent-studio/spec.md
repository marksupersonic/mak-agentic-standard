# Agent Studio mínimo

**Estado:** aprobada — PR #12
**Versión:** 0.1.0  
**Workflow:** feature

## Problema

El Agent Registry permite administrar agentes, pero todavía no existe una aplicación supervisable para organizar proyectos, ejecutar workflows, solicitar aprobaciones y conservar evidencias sin saltarse permisos ni quality gates.

## Alcance

Crear un Agent Studio mínimo que permita:

- registrar proyectos y asociar agentes aprobados;
- crear ejecuciones de workflows secuenciales;
- mostrar estados `Draft`, `PendingApproval`, `Running`, `Blocked`, `Succeeded` y `Failed`;
- detener una ejecución cuando falte aprobación o falle un quality gate;
- almacenar aprobaciones, evidencias y logs resumidos no sensibles;
- configurar límites no sensibles de iteraciones y tiempo;
- visualizar proyectos, ejecuciones y estado en una UI Blazor.

## Fuera de alcance

- Auto-merge, acceso a producción o secretos.
- Concurrencia libre, Redis, RabbitMQ, vector stores y multi-cloud.
- Ejecución de modelos real; se usará un adaptador determinista de prueba.
- Modificación autónoma de permisos, constitución o quality gates.

## Reglas

1. Una ejecución sólo puede iniciarse con workflow y agente aprobados.
2. Un estado `PendingApproval` bloquea el avance hasta aprobación humana.
3. Un quality gate fallido produce `Blocked` y no se reintenta más de tres veces.
4. El agente no puede aprobar su propia ejecución.
5. Cada transición registra actor, fecha, motivo y evidencia asociada.
6. Los logs se resumen y no contienen secretos, tokens ni prompts sensibles.

## Criterios de aceptación

- [x] Crear y consultar un proyecto.
- [x] Crear una ejecución con workflow y agente válidos tras aprobación explícita del objetivo.
- [x] Rechazar ejecución sin aprobación o con permiso insuficiente.
- [x] Avanzar una ejecución secuencial por sus etapas.
- [x] Pausar en `PendingApproval` y continuar tras aprobación humana.
- [x] Bloquear tras quality gate fallido y limitar correcciones a tres.
- [x] Registrar evidencias y logs resumidos por etapa.
- [x] Mostrar proyectos y ejecuciones en UI Blazor.
- [x] Impedir cambios autónomos de permisos, constitución o gates: no existe superficie de mutación para agentes.
- [x] Probar transiciones, permisos, aprobaciones y reintentos.

## Aprobación

- Aprobador: @macosfetabasco
- Fecha: 2026-12-08
- PR: https://github.com/marksupersonic/mak-agentic-standard/pull/12
