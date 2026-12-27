# AGENTS.md

Guidance for AI coding agents working in GrayMoon.Skills, the GrayMoon plugin for AI tools. Each tool installs it from GitHub with its own plugin manager; GrayMoon holds no copy of it.

- **LF line endings only** (`.gitattributes`).
- **A merge to `main` is the release.** Raise the version in `plugin.json` and `.claude-plugin/plugin.json` with every change of the plugin, and run `dotnet run scripts/validate.cs`. The steps are in the `release-skills` skill of the GrayMoon workspace (`.claude/skills/release-skills/SKILL.md` in the workspace repository).
- **Skills name only what the MCP contract has.** `scripts/mcp-contract.json` is a copy of `src/GrayMoon.App.Tests/TestAssets/mcp-contract.json` in GrayMoon; never edit it here.
- **Never move or reuse a published tag.** The owner pushes the tag; an agent does not.
- **Never commit or push without an explicit request.** In a GrayMoon workspace, commit, push, pull requests and merges go through the `gm_` tools, never raw `git commit`, `git push` or a `gh` merge.
- No AI attribution: no `Co-Authored-By` line and no "Generated with" line in commits or pull request bodies.
- Do not use Python: never run `python`, `python3`, `py` or `pip`. Use PowerShell 7 or Node.js.
- Only instructions and metadata are distributed: no tokens, workspace manifests, secrets, hooks or executables.
