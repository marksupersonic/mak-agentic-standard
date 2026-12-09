# Standard architecture

The standard separates policy and contracts from provider-specific execution. `AGENTS.md`, `.agents/skills/`, role contracts and workflow definitions are the shared layer; Codex and OpenCode adapters translate them into each client's native configuration. The repository defines reusable artifacts; it does not itself implement a trusted agent runtime or enforce operating-system permissions.

## Conceptual layers

1. **Constitution Core:** principles, policies and standards.
2. **Agent Domain:** agents, specs, tasks, states, contracts and evidence.
3. **Agent Application:** workflows, handoffs, retries and quality gates.
4. **Tool Adapters:** Codex, OpenCode, model providers, Spec Kit, Git, MCP and CI integrations.
5. **Infrastructure:** persistence, sandbox, messaging, observability and secrets.

Dependencies point inward. Provider-specific implementations belong behind adapters. The current v0.1.0 scope specifies contracts and workflows; client configuration is not an equivalent security boundary. Enforcement by a runtime and OS sandbox is a later validation concern, not a capability this documentation repository claims to provide.

## Coordination

The initial workflows are sequential and bounded. Parallel work requires explicit task independence and stable contracts. The orchestrator cannot implement tasks or approve its own run; human approval is required for significant decisions and final integration.
