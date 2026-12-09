---
name: entity-framework
description: Use when the consuming project uses Entity Framework Core for persistence, queries or migrations.
---

# Skill: Entity Framework persistence

Use only when the consuming project uses Entity Framework Core.

## Procedure
1. Inspect the EF Core version, provider, model configuration and migration workflow.
2. Keep domain invariants independent of persistence annotations and change tracking.
3. Review query shape, tracking, concurrency and transaction behavior for the use case.
4. Test migrations and persistence behavior against the project's supported provider.
5. Require a verified backup and approved rollback plan for destructive data changes.

Do not assume SQL Server, SQLite or a provider version without an approved project decision.
