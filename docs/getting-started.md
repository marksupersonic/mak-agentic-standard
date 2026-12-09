# Getting started

## Prerequisites

- Git.
- Python 3.9 or later for the dependency-free documentation validator.
- `uv`, .NET SDK and Spec Kit only when the consuming project or workflow needs them.
- A provider CLI is optional; the standard artifacts are Markdown and declarative workflow files.

Record the versions actually used in [`tool-versions.md`](tool-versions.md). Do not install tools or pin versions without a project decision. Codex and OpenCode share `AGENTS.md` and `.agents/skills/`, but use different native agent and permission configuration; see [`integrations/`](integrations/README.md).

## Use the standard in a project

1. Copy or reference the approved constitution and `AGENTS.md`.
2. Create a feature spec from `templates/spec.md`; set owner and approver.
3. Review scope and acceptance criteria with a human before planning.
4. Create a plan, tasks and any required ADRs. Keep ADRs proposed until approved.
5. Choose Codex or OpenCode and follow its integration guide.
6. Execute only approved tasks in an isolated worktree with least-privilege tools.
7. Run tests and gates, record `pass`, `fail` or `blocked` with evidence, and request human review.
8. Integrate only after all required approvals.

## Validate this repository

Run `python3 scripts/validate_docs.py`. The validator checks required artifacts, internal Markdown links, and JSON-formatted YAML workflow files. JSON is used as a valid YAML subset to avoid adding a parser dependency; consumers may use a standards-compliant YAML 1.2 parser.

## Limitations

This repository is policy and template material, not a security sandbox, permission gateway or agent runtime. A consumer must implement and test enforcement in its execution environment.
