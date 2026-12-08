# Estándar de base de datos

- El dominio no depende del motor de base de datos.
- Modelar cambios mediante migraciones revisadas y reversibles cuando sea posible.
- Aplicar restricciones, índices y claves explícitas según el caso de uso.
- No ejecutar migraciones contra producción desde un agente.
- Probar persistencia con una estrategia reproducible y datos no sensibles.
- Registrar proveedor, versión y decisiones de esquema en la documentación del proyecto.
