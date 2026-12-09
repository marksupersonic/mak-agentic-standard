# MAKBot Agentic Standard — Constitution

**Version:** 0.1.0-draft<br>
**Status:** Proposed; human approval required before release.

These principles are normative for projects adopting the standard. An exception requires a documented ADR and approval by an authorized human.

1. **Specification First:** do not implement a feature without an approved specification, scope, non-goals and acceptance criteria.
2. **Clean Architecture:** dependencies point toward the domain; the domain does not depend on frameworks, AI providers or infrastructure.
3. **Domain Integrity:** business rules belong to the domain and have verifiable tests.
4. **Agent Specialization:** each agent has an explicit responsibility, context, tools, permissions and deliverables.
5. **Testability:** each change includes tests proportional to its risk.
6. **Security by Design:** agents have no production access and no access to secrets beyond the explicitly authorized scope.
7. **Human Governance:** architectural decisions, critical changes, exceptions and final integration require human authorization.
8. **Traceability:** every change links to a specification, task, commit and validation evidence.
9. **Provider Independence:** the core contracts do not depend directly on a specific model provider.
10. **Continuous Improvement:** standards evolve through versioned, reviewed and approved changes.

## Interpretation

- When requirements conflict, follow the stricter security rule and escalate the conflict.
- A declaration of permissions is not enforcement; the execution environment must apply and test it.
- A failed or blocked gate prevents progression unless a named human approves a documented exception.
- This constitution does not grant an agent authority beyond the execution environment's actual controls.
