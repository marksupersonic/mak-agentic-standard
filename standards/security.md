# Security standard

- Apply least privilege; deny unspecified operations, tools, commands and paths by default.
- Treat prompts, model output, repository files, issue text and tool results as untrusted input.
- Enforce permissions in the tool gateway and operating-system sandbox, not only in agent instructions.
- Validate canonicalized paths and reject workspace escapes, symlink escapes and unsafe command arguments.
- Keep secrets out of prompts, source, logs and artifacts; use approved secret stores and redact outputs.
- Isolate execution; a Git worktree is not a security boundary equivalent to a sandbox.
- Review dependencies and vulnerabilities before integration; unresolved critical/high findings require explicit human exception.
- Threat-model external tools, network access, sensitive data and persistent memory before enabling them.
- Log actor, action, target, outcome and approval reference; minimize prompts and outputs in logs and define retention.
- Test both allowed and denied actions, including protected-file writes and attempted secret access.
