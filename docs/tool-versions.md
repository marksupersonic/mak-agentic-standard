# Tool versions

Registro del entorno usado para Fase 0. Las versiones pueden cambiar; cada validación debe actualizar este archivo.

| Herramienta | Versión / estado | Verificación |
|---|---|---|
| macOS | 26.6, Darwin x64 | `dotnet --info` |
| Git | 2.33.0 | `git --version` |
| .NET SDK | 10.0.402; 11.0.100 seleccionado por defecto | `dotnet --list-sdks` |
| uv | 0.13.13 | `uv --version` |
| GitHub Spec Kit CLI | 1.4.10.dev0 | `specify --version` |
| `specify check` | correcto | ejecución local |
| Codex CLI | no instalado | `specify check` |
| OpenCode | disponible en el entorno de ejecución | `specify check` |

Fase 2 deberá fijar explícitamente el SDK .NET requerido mediante `global.json`, después de confirmar la disponibilidad real de las dependencias.
