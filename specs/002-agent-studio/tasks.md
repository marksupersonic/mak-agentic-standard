# Tareas: Agent Studio mínimo

| ID | Tarea | Dependencia | Verificación | Estado |
|---|---|---|---|---|
| T001 | Aprobar spec, permisos y estados | — | PR #12 aprobada | done |
| T002 | Crear dominio y máquina de estados | T001 | pruebas unitarias | done |
| T003 | Crear casos de uso y puertos | T002 | pruebas de aplicación | done |
| T004 | Implementar persistencia y evidencias | T003 | integración SQLite | bloqueada |
| T004 | Implementar persistencia y evidencias | T003 | integración SQLite | bloqueada |
| T005 | Implementar orquestador determinista | T003 | pruebas de workflow | bloqueada |
| T006 | Implementar API y aprobaciones | T004, T005 | pruebas HTTP | bloqueada |
| T007 | Implementar UI de proyectos y ejecuciones | T006 | aceptación UI | bloqueada |
| T008 | Ejecutar revisión de seguridad y gates | T006, T007 | reporte de revisión | bloqueada |
| T009 | Validar y preparar merge | T008 | reporte de validación | bloqueada |
