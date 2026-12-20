#!/usr/bin/env python3
"""Validate plugin manifests, source inventory and Agent Skills frontmatter. Stdlib only."""
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
NAMES = {"graymoon-workspace", "graymoon-changes", "graymoon-ci", "graymoon-feature", "graymoon-merge", "graymoon-publish", "graymoon-operation-recovery"}

def fail(message):
    raise ValueError(message)

def load_json(path):
    return json.loads((ROOT / path).read_text(encoding="utf-8"))

def main():
    portable = load_json("plugin.json")
    claude = load_json(".claude-plugin/plugin.json")
    marketplace = load_json(".claude-plugin/marketplace.json")
    lock = load_json("source-lock.json")
    if portable.get("$schema") != "https://agent-plugins.org/schemas/1.0.0/plugin.schema.json": fail("Unsupported plugin schema")
    if portable.get("name") != "graymoon" or claude.get("name") != "graymoon": fail("Plugin names do not match")
    if portable.get("version") != claude.get("version") or not re.fullmatch(r"\d+\.\d+\.\d+", portable.get("version", "")): fail("Plugin versions do not match SemVer")
    if marketplace.get("name") != "graymoon-skills" or len(marketplace.get("plugins", [])) != 1: fail("Unexpected marketplace")
    entry = marketplace["plugins"][0]
    if entry.get("name") != "graymoon" or entry.get("source") != "./": fail("Marketplace source must refer to the plugin root")
    if lock.get("sourceRepository") != "Jandini/GrayMoon" or lock.get("sourceBundle") != 17: fail("Unexpected source lock")
    actual = {p.parent.name for p in (ROOT / "skills").glob("*/SKILL.md")}
    if actual != NAMES or set(lock.get("skills", {})) != NAMES: fail(f"Wrong skills: {actual}")
    for name in sorted(NAMES):
        data = (ROOT / "skills" / name / "SKILL.md").read_text(encoding="utf-8")
        match = re.match(r"\A---\n(.*?)\n---\n", data, re.S)
        if not match: fail(f"{name} missing YAML frontmatter")
        front = match.group(1)
        if not re.search(r"^name: " + re.escape(name) + r"$", front, re.M): fail(f"{name} has wrong name")
        if not re.search(r"^description: .+", front, re.M): fail(f"{name} missing description")
        if not re.search(r'^  graymoon-bundle: "17"$', front, re.M): fail(f"{name} has wrong bundle version")
        if len(re.search(r"^description: (.+)$", front, re.M).group(1)) > 1024: fail(f"{name} description too long")
        if not lock["skills"][name]["path"].endswith(f"/{name}/SKILL.md"): fail(f"{name} source path mismatch")
    print("Valid: portable and Claude plugin manifests; 7 Agent Skills; source bundle 17")

if __name__ == "__main__":
    try:
        main()
    except (ValueError, OSError, json.JSONDecodeError) as exc:
        print(f"INVALID: {exc}", file=sys.stderr)
        sys.exit(1)
