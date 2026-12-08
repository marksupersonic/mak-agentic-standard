# Tareas: Agent Registry

| ID | Tarea | Dependencia | Verificación | Estado |
|---|---|---|---|---|
| T001 | Aprobar spec y criterios de aceptación | — | PR #7 aprobada y fusionada | done |
| T002 | Crear solución y proyectos Clean Architecture | T001 | `dotnet build Mak.AgentRegistry.slnx` | done |
| T003 | Implementar entidad y reglas de dominio | T002 | `AgentTests` | done |
| T004 | Implementar casos de uso y puertos | T003 | `AgentServiceTests` | done |
| T005 | Implementar EF Core, SQLite y migración | T004 | migración `InitialCreate` | done |
| T006 | Implementar API y Problem Details | T004 | build de API | done |
| T007 | Implementar UI Blazor mínima | T006 | build de Web | done |
| T008 | Ejecutar revisión de arquitectura y seguridad | T005, T006, T007 | reporte de revisión | done |
| T009 | Validar cada criterio y preparar merge | T008 | reporte de validación y aceptación UI | done |
