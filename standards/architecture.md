# Architecture standard

- Keep domain rules independent of UI, persistence, frameworks and model-provider SDKs.
- Direct dependencies toward the domain; expose infrastructure through ports owned by inner layers.
- Keep provider integrations behind replaceable adapters and contract tests.
- Make boundaries and data ownership explicit; avoid introducing distributed services without demonstrated need and an approved ADR.
- Validate dependency direction in CI where a project provides an architecture test mechanism.
- Document significant trade-offs in ADRs; do not treat proposed ADRs as accepted decisions.
