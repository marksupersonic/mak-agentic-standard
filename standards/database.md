# Database standard

- Persistence models do not define or own domain invariants; enforce business rules in the domain/application boundary.
- Migrations must be reviewed, reversible where practical and tested against a representative database.
- Do not run destructive migrations or data changes without an approved plan and verified backup.
- Use parameterized queries and least-privilege database identities.
- Define retention, privacy classification, indexes and expected query patterns in the feature plan.
- Keep provider-specific persistence details behind infrastructure adapters.
- Select an engine only after the feature spec states its operational and data requirements.
