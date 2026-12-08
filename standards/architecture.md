# Estándar de arquitectura

- Organizar dependencias hacia el dominio: Domain → Application → Adapters → Infrastructure.
- El dominio no referencia frameworks, proveedores de IA, persistencia ni transporte.
- Definir puertos en el núcleo y adaptadores en los bordes.
- Cada cambio arquitectónico requiere ADR.
- Separar contratos públicos, casos de uso y detalles de infraestructura.
- Verificar dependencias con revisión automatizada o evidencia explícita.
