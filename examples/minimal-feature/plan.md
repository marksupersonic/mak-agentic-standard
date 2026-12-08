# Technical plan: document validation

## Context boundaries

El validador opera sólo sobre archivos del repositorio y no accede a red, secretos ni producción.

## Architecture

Un script Python independiente verifica una lista declarativa de archivos y resuelve enlaces Markdown relativos.

## Contracts and data

Entrada: checkout del repositorio. Salida: mensaje de éxito o lista de fallos y código de salida distinto de cero.

## Quality gates

- [x] Build: no aplica; artefactos documentales.
- [x] Tests: ejecución del validador.
- [x] Architecture: script aislado en `scripts/`.
- [x] Security: sin red ni secretos.
- [x] Human approval: PR #5.
