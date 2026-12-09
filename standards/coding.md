# Coding standard

- Follow the language and framework conventions already established by the consuming project.
- Prefer small, cohesive changes with explicit names and predictable behavior.
- Validate untrusted input at system boundaries; use structured errors and avoid leaking sensitive details.
- Avoid hidden global state, unnecessary abstractions and unrelated cleanup.
- Keep public APIs backward-compatible unless the approved spec explicitly permits a breaking change.
- Format and analyze with repository-pinned tools; report warnings introduced by the change.
- Never commit credentials, personal data, generated secrets or machine-specific configuration.
