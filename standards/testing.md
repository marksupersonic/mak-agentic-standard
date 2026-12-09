# Testing standard

- Derive tests from acceptance criteria and risk; test observable behavior rather than implementation details.
- Cover important success, boundary, validation and failure paths.
- Keep tests deterministic; isolate external services and ambient state where practical.
- Use unit tests for domain/application rules and integration tests for persistence and adapters that matter to the feature.
- Preserve meaningful assertions and clear failure messages; do not accept a test merely because it runs.
- Record exact validation commands, tool versions and results; `blocked` is not `pass`.
- Review flaky tests and security-negative tests independently.
