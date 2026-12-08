# Agent Registry

**Estado:** aprobada
**Versión:** 0.1.0  
**Workflow:** feature

## Problema

MAK necesita un registro mínimo y auditable de agentes para almacenar su identidad, versión, rol, capacidades, permisos y estado sin depender todavía de un runtime de agentes ni de un proveedor de modelos.

## Alcance

Incluye una aplicación web .NET 10 con Clean Architecture que permita crear, consultar, actualizar, activar y desactivar agentes. Incluye persistencia SQL Server mediante EF Core, API HTTP, interfaz Blazor y pruebas unitarias e integración.

## Fuera de alcance

- Ejecución real de agentes o workflows.
- Integración con proveedores de IA, MCP o Microsoft Agent Framework.
- Acceso a producción, secretos, multi-tenancy, billing y auditoría avanzada.
- Concurrencia distribuida, colas, Redis y despliegue cloud.

## Modelo funcional

Un agente tiene `id`, `name`, `version`, `role`, `objective`, `capabilities`, `permissions` y `status`. Los estados permitidos son `Draft`, `Active` e `Inactive`.

Reglas:

1. `name`, `version`, `role` y `objective` son obligatorios.
2. `name` es único sin distinguir mayúsculas/minúsculas.
3. Un agente nuevo comienza en `Draft`.
4. Sólo un agente `Draft` puede activarse.
5. Sólo un agente `Active` puede desactivarse.
6. Actualizar no puede cambiar el identificador ni producir una versión vacía.
7. Las capacidades y permisos no pueden contener valores vacíos o duplicados.

## Criterios de aceptación

- [ ] Crear un agente válido devuelve `201 Created` y estado `Draft`.
- [ ] Crear un agente con campos obligatorios ausentes devuelve `400 Bad Request` con errores verificables.
- [ ] Crear un nombre duplicado devuelve `409 Conflict`.
- [ ] Consultar por id devuelve el agente o `404 Not Found`.
- [ ] Listar agentes permite filtrar por estado y devuelve resultados deterministas.
- [ ] Actualizar un agente válido conserva su id y persiste los cambios.
- [ ] Activar un agente `Draft` lo cambia a `Active`.
- [ ] Desactivar un agente `Active` lo cambia a `Inactive`.
- [ ] Las transiciones inválidas devuelven `409 Conflict` y no modifican datos.
- [ ] Las reglas de dominio tienen pruebas unitarias.
- [ ] API, persistencia y UI tienen pruebas de integración proporcionales.
- [ ] La solución conserva dependencias dirigidas hacia el dominio.

## Seguridad y gobernanza

- No se almacenan secretos ni prompts.
- Las capacidades y permisos son metadatos declarativos; no conceden acceso por sí mismos.
- La activación requiere autorización del caso de uso; no hay acceso directo a producción.
- Los endpoints de escritura validan entrada y tamaño de colecciones.

## Aprobación

- Aprobador: @macosfetabasco
- Fecha: 2026-12-08
- PR: #7 — https://github.com/marksupersonic/mak-agentic-standard/pull/7
