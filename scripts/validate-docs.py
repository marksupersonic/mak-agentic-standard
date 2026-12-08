#!/usr/bin/env python3
"""Validate the required Fase 1 documentation structure and local links."""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
REQUIRED = [
    "AGENTS.md", "README.md", "PLAN.md", "LICENSE",
    ".specify/memory/constitution.md",
    "agents/orchestrator.md", "agents/architect.md", "agents/developer.md",
    "agents/qa.md", "agents/reviewer.md",
    "standards/architecture.md", "standards/coding.md", "standards/security.md",
    "standards/database.md", "standards/testing.md",
    "workflows/feature.yaml", "workflows/bugfix.yaml", "workflows/refactoring.yaml",
    "templates/spec.md", "templates/plan.md", "templates/tasks.md",
    "templates/adr.md", "templates/validation-report.md",
]

missing = [path for path in REQUIRED if not (ROOT / path).exists()]
if missing:
    print("Missing required files:")
    print("\n".join(f"- {path}" for path in missing))
    sys.exit(1)

broken = []
for source in ROOT.rglob("*.md"):
    if ".git" in source.parts:
        continue
    for target in re.findall(r"\]\(([^)#]+)", source.read_text()):
        if "://" in target or target.startswith("mailto:"):
            continue
        if not (source.parent / target).resolve().exists():
            broken.append(f"{source.relative_to(ROOT)}: {target}")
if broken:
    print("Broken local links:")
    print("\n".join(f"- {item}" for item in broken))
    sys.exit(1)

print(f"Documentation validation passed: {len(REQUIRED)} required files checked.")
