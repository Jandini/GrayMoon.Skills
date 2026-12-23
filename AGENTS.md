# AGENTS.md

Guidance for AI coding agents working in GrayMoon.Skills, the agent skills and plugin package that ships inside GrayMoon.

- **LF line endings only** (`.gitattributes`). The hashes in `graymoon-package.json` are of the exact bytes.
- **A change here is not finished until GrayMoon ships it.** Follow the `release-skills` skill of the GrayMoon workspace (`.claude/skills/release-skills/SKILL.md` in the workspace repository): raise the version in the four manifests, run `dotnet run scripts/validate.cs -- --write`, then ship that version in GrayMoon.
- **Never move or reuse a published tag.** The owner pushes the tag; an agent does not.
- **Never commit or push without an explicit request.** In a GrayMoon workspace, commit, push, pull requests and merges go through the `gm_` tools, never raw `git commit`, `git push` or a `gh` merge.
- No AI attribution: no `Co-Authored-By` line and no "Generated with" line in commits or pull request bodies.
- Do not use Python: never run `python`, `python3`, `py` or `pip`. Use PowerShell 7 or Node.js.
- Only instructions and metadata are distributed: no tokens, workspace manifests, secrets, hooks or executables.
