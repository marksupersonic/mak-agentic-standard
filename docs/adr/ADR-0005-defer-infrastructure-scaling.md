# ADR-0005: Posponer infraestructura de escalamiento

- **Estado:** aceptada
- **Fecha:** 2026-12-08

## Decisión

Redis, RabbitMQ, vector stores, microservicios, despliegue multi-cloud y acceso productivo quedan fuera del MVP. Cada incorporación posterior requiere necesidad demostrada, ADR, threat model y criterios operativos.

## Consecuencia

El MVP mantiene una superficie operativa pequeña y controlable; las capacidades distribuidas se añadirán sólo cuando exista evidencia.
