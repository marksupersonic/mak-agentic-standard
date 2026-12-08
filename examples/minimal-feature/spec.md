# Feature specification: document validation

## Problem

El estándar necesita una comprobación reproducible de que sus artefactos esenciales y enlaces locales existen.

## Scope

- In scope: validar estructura requerida y enlaces Markdown locales.
- Out of scope: compilar proyectos consumidores o ejecutar agentes.

## Acceptance criteria

- [x] Given un checkout limpio, when se ejecuta `python3 scripts/validate-docs.py`, then la validación termina correctamente.
- [x] Given un archivo requerido ausente, when se ejecuta el validador, then la validación falla e identifica el archivo.

## Approval

- Status: approved
- Approver: human reviewer via PR #5
- Date: 2026-12-08
