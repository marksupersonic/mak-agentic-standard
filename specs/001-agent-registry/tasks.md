# Tareas: Agent Registry

| ID | Tarea | Dependencia | Verificación | Estado |
|---|---|---|---|---|
| T001 | Aprobar spec y criterios de aceptación | — | PR #7 aprobada y fusionada | done |
| T002 | Crear solución y proyectos Clean Architecture | T001 | `dotnet build` | bloqueada |
| T003 | Implementar entidad y reglas de dominio | T002 | pruebas unitarias | bloqueada |
| T004 | Implementar casos de uso y puertos | T003 | pruebas de aplicación | bloqueada |
| T005 | Implementar EF Core, SQL Server y migración | T004 | pruebas de integración | bloqueada |
| T006 | Implementar API y Problem Details | T004 | pruebas HTTP | bloqueada |
| T007 | Implementar UI Blazor mínima | T006 | prueba de aceptación | bloqueada |
| T008 | Ejecutar revisión de arquitectura y seguridad | T005, T006, T007 | reporte de revisión | bloqueada |
| T009 | Validar cada criterio y preparar merge | T008 | reporte de validación | bloqueada |
