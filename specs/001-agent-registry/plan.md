# Plan técnico: Agent Registry

## Arquitectura

```text
AgentRegistry.Domain
        ↑
AgentRegistry.Application
        ↑
AgentRegistry.Infrastructure
        ↑
AgentRegistry.Api / AgentRegistry.Web
```

El dominio contiene entidad, estados y reglas de transición. Application contiene casos de uso y puertos. Infrastructure implementa EF Core y SQL Server. API expone HTTP; Web consume casos de uso mediante un adaptador autorizado.

## Contratos

- `IAgentRepository`: obtener, listar, insertar y actualizar agentes.
- `IAgentService`: casos de uso de registro y transiciones.
- `AgentDto`: representación externa sin filtrar detalles de persistencia.
- `CreateAgentRequest`, `UpdateAgentRequest` y `AgentQuery`.
- Problem Details para errores HTTP.

## Datos

Tabla `Agents`: `Id`, `Name`, `Version`, `Role`, `Objective`, `Status`, `CreatedAtUtc`, `UpdatedAtUtc`. Capacidades y permisos se almacenan mediante tablas relacionadas o conversión revisada; la decisión final se documentará antes de implementar.

## Riesgos

| Riesgo | Mitigación |
|---|---|
| EF Core filtra al dominio | Tests de arquitectura y puertos en Application |
| Transiciones inconsistentes | Métodos de dominio y pruebas por estado |
| API acepta permisos inseguros | Validación, límites y metadatos no ejecutables |
| Versiones incompatibles | Fijar SDK/dependencias en restore reproducible |

## Quality gates

- [ ] Spec aprobada.
- [ ] Build limpio sin warnings críticos nuevos.
- [ ] Pruebas unitarias e integración pasan.
- [ ] Dependencias respetan Clean Architecture.
- [ ] Seguridad y migraciones revisadas.
- [ ] Revisión humana y evidencia de aceptación.
