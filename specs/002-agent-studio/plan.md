# Plan técnico: Agent Studio mínimo

## Arquitectura

```text
Studio.Domain → Studio.Application → Studio.Infrastructure
                                      ↑
                           API / Blazor / Tool Adapters
```

El dominio modela proyectos, ejecuciones, etapas, aprobaciones y evidencias. Application contiene la máquina de estados y puertos. Infrastructure persiste y registra logs resumidos. Los adaptadores de herramientas son explícitos y el ejecutor determinista se usa sólo para el MVP.

## Máquina de estados

`Draft → PendingApproval → Running → Succeeded`  
`Running → Blocked | Failed`  
`Blocked → PendingApproval` sólo si aún no se agotaron tres iteraciones.

## Límites

- Máximo de tres iteraciones correctivas.
- Sin credenciales dentro del modelo de ejecución.
- Validación de rutas dentro del workspace autorizado.
- Handoff explícito entre etapas.

## Quality gates

- [ ] Spec aprobada.
- [ ] Transiciones y permisos cubiertos por pruebas.
- [ ] Evidencia y logs sin secretos.
- [ ] API y UI validadas.
- [ ] Revisión humana final.
