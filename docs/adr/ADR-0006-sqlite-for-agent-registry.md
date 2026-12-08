# ADR-0006: Usar SQLite para Agent Registry MVP

- **Estado:** aceptada — aprobada en la PR #9
- **Fecha:** 2026-12-08

## Contexto

El Agent Registry MVP necesita persistencia reproducible y local para desarrollo y pruebas. SQL Server añade una dependencia externa que no está disponible en el entorno actual.

## Decisión

Usar SQLite mediante EF Core para el piloto Agent Registry. La conexión por defecto será un archivo local fuera de los secretos del repositorio. El diseño mantiene `IAgentRepository`, por lo que un proveedor posterior puede sustituirse mediante un adaptador.

## Consecuencias

El desarrollo local y la integración son más simples y reproducibles. SQLite no representa todas las capacidades operativas de SQL Server; cualquier migración posterior requiere validación específica, ADR y pruebas de compatibilidad.
