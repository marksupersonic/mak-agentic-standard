# Estándar de pruebas

- Cubrir reglas de dominio y casos de uso con pruebas deterministas.
- Añadir integración para persistencia y adaptadores relevantes.
- Mapear cada criterio de aceptación a `pass`, `fail` o `blocked`.
- Las pruebas deben verificar comportamiento observable, no sólo presencia o truthiness.
- No ocultar fallos con excepciones amplias, reintentos indiscriminados o aserciones débiles.
- Registrar comando, entorno, resultado y evidencia reproducible.
