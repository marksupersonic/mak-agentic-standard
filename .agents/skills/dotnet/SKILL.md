---
name: dotnet
description: Use when changing a .NET project; inspect SDK, target frameworks and repository commands before proposing or applying changes.
---

# Skill: .NET project workflow

Use only when the consuming project is .NET. Inspect its target framework, SDK pin, project style and existing commands before proposing changes.

## Procedure
1. Read `global.json`, project files, shared build files and repository instructions.
2. Use the repository's pinned SDK and package conventions; do not upgrade versions incidentally.
3. Run the documented build, tests and analyzers for affected projects.
4. Report exact commands and results; preserve failures and environment limitations.

Do not infer a runtime, framework or project template from the presence of a local SDK.
