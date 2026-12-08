# ADR-0004: Núcleo independiente del proveedor de IA

- **Estado:** propuesta para aprobación
- **Fecha:** 2026-12-08

## Decisión

El dominio y la aplicación no dependerán directamente de OpenAI, Anthropic, GitHub, Microsoft Agent Framework ni otro proveedor concreto. Las integraciones usarán puertos y adaptadores.

## Consecuencia

Se conserva la capacidad de sustitución y prueba, a cambio de una capa inicial de abstracción.
