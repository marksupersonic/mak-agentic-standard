---
name: clean-architecture
description: Use when designing or reviewing application boundaries and dependency direction in a consuming software project.
---

# Skill: Clean Architecture boundaries

Use when designing or reviewing dependencies and layer boundaries in a consuming project.

## Procedure
1. Identify the domain rules and the owners of each dependency.
2. Keep domain and application policy independent of frameworks and provider SDKs.
3. Place I/O implementations in outer adapters; define ports at the appropriate inner boundary.
4. Verify dependency direction with architecture checks or focused source inspection.
5. Record significant trade-offs in an ADR.

Do not introduce layers or abstractions without a concrete change in testability, replaceability or ownership.
