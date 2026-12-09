#!/usr/bin/env python3
"""Validate docs, portable workflows, and static Codex/OpenCode adapter artifacts."""

from __future__ import annotations

import json
import re
import sys
from pathlib import Path


REQUIRED_FILES = (
    "README.md",
    "AGENTS.md",
    "PLAN.md",
    ".specify/memory/constitution.md",
    "agents/orchestrator.md",
    "agents/architect.md",
    "agents/developer.md",
    "agents/qa.md",
    "agents/reviewer.md",
    "standards/architecture.md",
    "standards/coding.md",
    "standards/database.md",
    "standards/security.md",
    "standards/testing.md",
    "workflows/feature.yaml",
    "workflows/bugfix.yaml",
    "workflows/refactoring.yaml",
    "specs/001-standard-v0.1/spec.md",
    "specs/002-codex-opencode-integration/spec.md",
    "specs/002-codex-opencode-integration/plan.md",
    "specs/002-codex-opencode-integration/tasks.md",
    "docs/integrations/README.md",
    "docs/integrations/codex.md",
    "docs/integrations/opencode.md",
    "docs/validation/codex-opencode-adapters.md",
    ".codex/config.toml",
    "opencode.jsonc",
    ".opencode/agents/orchestrator.md",
    ".opencode/agents/architect.md",
    ".opencode/agents/developer.md",
    ".opencode/agents/qa.md",
    ".opencode/agents/reviewer.md",
    ".opencode/commands/feature.md",
    ".opencode/commands/bugfix.md",
    ".opencode/commands/refactor.md",
    "docs/adr/proposed/README.md",
    ".agents/skills/mak-feature/SKILL.md",
    ".agents/skills/mak-bugfix/SKILL.md",
    ".agents/skills/mak-refactor/SKILL.md",
    ".agents/skills/clean-architecture/SKILL.md",
    ".agents/skills/dotnet/SKILL.md",
    ".agents/skills/blazor/SKILL.md",
    ".agents/skills/entity-framework/SKILL.md",
    ".agents/skills/testing/SKILL.md",
)
LINK_RE = re.compile(r"(?<!!)\[[^\]]*\]\(([^)]+)\)")
FRONTMATTER_RE = re.compile(r"\A---\n(.*?)\n---\n", re.DOTALL)


def parse_frontmatter(path: Path) -> dict[str, str] | None:
    match = FRONTMATTER_RE.match(path.read_text(encoding="utf-8"))
    if not match:
        return None
    fields: dict[str, str] = {}
    for line in match.group(1).splitlines():
        if ":" in line and not line[:1].isspace():
            key, value = line.split(":", 1)
            fields[key.strip()] = value.strip().strip("\"'")
    return fields


def validate(root: Path) -> list[str]:
    errors: list[str] = []

    for relative in REQUIRED_FILES:
        if not (root / relative).is_file():
            errors.append(f"missing required file: {relative}")

    for markdown in root.rglob("*.md"):
        if ".git" in markdown.parts:
            continue
        text = markdown.read_text(encoding="utf-8")
        for target in LINK_RE.findall(text):
            target = target.strip()
            if not target or target.startswith(("http://", "https://", "mailto:", "#")):
                continue
            path_part = target.split("#", 1)[0].split("?", 1)[0]
            if not path_part:
                continue
            resolved = (markdown.parent / path_part).resolve()
            if not resolved.is_relative_to(root.resolve()):
                errors.append(f"link escapes repository: {markdown.relative_to(root)} -> {target}")
            elif not resolved.exists():
                errors.append(f"broken local link: {markdown.relative_to(root)} -> {target}")

    for workflow in sorted((root / "workflows").glob("*.yaml")):
        try:
            value = json.loads(workflow.read_text(encoding="utf-8"))
        except (json.JSONDecodeError, OSError) as exc:
            errors.append(f"invalid JSON-compatible YAML in {workflow.relative_to(root)}: {exc}")
            continue
        if not isinstance(value, dict) or not value.get("id") or not isinstance(value.get("steps"), list):
            errors.append(f"workflow needs an id and steps array: {workflow.relative_to(root)}")
            continue
        for step in value["steps"]:
            role = step.get("role") if isinstance(step, dict) else None
            if not role:
                errors.append(f"workflow step missing role: {workflow.relative_to(root)}")
            elif role != "human" and not (root / "agents" / f"{role}.md").is_file():
                errors.append(f"workflow references undefined role '{role}': {workflow.relative_to(root)}")

    for skill in sorted((root / ".agents/skills").glob("*/SKILL.md")):
        fields = parse_frontmatter(skill)
        if not fields or not fields.get("name") or not fields.get("description"):
            errors.append(f"shared skill needs name and description frontmatter: {skill.relative_to(root)}")
        elif fields["name"] != skill.parent.name:
            errors.append(f"skill name must match directory ID: {skill.relative_to(root)}")

    opencode_agents = root / ".opencode/agents"
    for agent in sorted(opencode_agents.glob("*.md")):
        fields = parse_frontmatter(agent)
        if not fields or not fields.get("description") or fields.get("mode") not in {"primary", "subagent", "all"}:
            errors.append(f"OpenCode agent needs description and valid mode: {agent.relative_to(root)}")
        if not (root / "agents" / f"{agent.stem}.md").is_file():
            errors.append(f"OpenCode agent has no canonical role contract: {agent.relative_to(root)}")
    architect_adapter = opencode_agents / "architect.md"
    if architect_adapter.is_file() and 'resource: "docs/adr/proposed/*"' not in architect_adapter.read_text(encoding="utf-8"):
        errors.append("OpenCode Architect must be restricted to proposed ADRs, not accepted ADRs")

    opencode_config = root / "opencode.jsonc"
    try:
        config = json.loads(opencode_config.read_text(encoding="utf-8"))
        if config.get("default_agent") != "orchestrator" or not (opencode_agents / "orchestrator.md").is_file():
            errors.append("OpenCode default_agent must resolve to the orchestrator agent")
        permissions = config.get("permissions", [])
        required_rules = (
            ("shell", "git push *", "deny"),
            ("shell", "*", "ask"),
            ("external_directory", "*", "ask"),
            ("read", "*.env", "deny"),
        )
        for action, resource, effect in required_rules:
            if not any(rule.get("action") == action and rule.get("resource") == resource and rule.get("effect") == effect for rule in permissions):
                errors.append(f"OpenCode config must include {effect} rule for {action}:{resource}")
    except (json.JSONDecodeError, OSError, AttributeError) as exc:
        errors.append(f"invalid OpenCode JSONC (expected strict JSON-compatible JSONC): {exc}")

    for command in sorted((root / ".opencode/commands").glob("*.md")):
        fields = parse_frontmatter(command)
        body = command.read_text(encoding="utf-8").split("---", 2)[-1]
        if not fields or fields.get("agent") != "orchestrator" or not fields.get("description"):
            errors.append(f"OpenCode command must target orchestrator and have a description: {command.relative_to(root)}")
        if re.search(r"!`", body):
            errors.append(f"OpenCode command must not run an embedded shell block: {command.relative_to(root)}")
        workflow = {"feature": "feature", "bugfix": "bugfix", "refactor": "refactoring"}.get(command.stem)
        skill = {"feature": "mak-feature", "bugfix": "mak-bugfix", "refactor": "mak-refactor"}.get(command.stem)
        if skill and skill not in body:
            errors.append(f"OpenCode command must reference skill `{skill}`: {command.relative_to(root)}")
        if workflow and skill:
            skill_path = root / ".agents/skills" / skill / "SKILL.md"
            if not skill_path.is_file() or f"workflows/{workflow}.yaml" not in skill_path.read_text(encoding="utf-8"):
                errors.append(f"OpenCode command skill must reference workflow `{workflow}`: {command.relative_to(root)}")

    codex_config = root / ".codex/config.toml"
    if codex_config.is_file():
        text = codex_config.read_text(encoding="utf-8")
        for setting in ('approval_policy = "on-request"', 'sandbox_mode = "workspace-write"', "network_access = false"):
            if setting not in text:
                errors.append(f"Codex project config missing safe default `{setting}`")

    return errors


def main() -> int:
    root = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else Path(__file__).resolve().parents[1]
    errors = validate(root)
    if errors:
        for error in errors:
            print(f"FAIL: {error}")
        print(f"Validation failed with {len(errors)} error(s).")
        return 1
    print("PASS: docs, links, workflow YAML, shared skills, and static Codex/OpenCode adapter checks.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
