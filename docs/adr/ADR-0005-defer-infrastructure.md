# ADR-0005: Defer infrastructure until a demonstrated need

- **Status:** accepted
- **Date:** 2026-12-09
- **Decision owner:** Project owner
- **Approver:** Pending

## Context
Redis, RabbitMQ, vector stores, microservices and production integrations impose operational and security costs.

## Decision
Defer these components until a measured requirement exists; each addition requires an ADR, threat model, load criterion and operational owner.

## Alternatives considered
- Adopt a full distributed stack upfront: increases operational burden without validated demand.
- Prohibit future infrastructure: prevents justified evolution.

## Consequences
The initial standard and pilot remain small; future expansion must be evidence-led.

## Security and reversibility
Deferral limits exposed systems. Reconsider only with least-privilege design and operational readiness.

## Approval evidence
Approved by the project owner at the user's explicit request on 2026-12-09.
