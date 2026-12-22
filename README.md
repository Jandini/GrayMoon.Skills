# GrayMoon.Skills

Official Agent Skills and plugin package for [GrayMoon](https://graymoon.io), the multi-repository development workspace.

This repository is the canonical source of GrayMoon's agent skills. They teach AI agents when and how to call the GrayMoon MCP tools. The skills themselves do not run Git, authenticate or grant permissions: GrayMoon enforces every operation through its MCP access controls, whatever a skill says.

## Skills

| Skill | Purpose |
|---|---|
| `graymoon-workspace` | Discover a workspace or feature context and its dependency levels |
| `graymoon-changes` | Review, commit and optionally push changes |
| `graymoon-ci` | Inspect CI outcomes across repositories |
| `graymoon-feature` | Create and work inside managed feature worktrees |
| `graymoon-merge` | Dependency-ordered merge and wrap-up workflows |
| `graymoon-publish` | Prepare, push, publish and create pull requests |
| `graymoon-operation-recovery` | Track receipts and recover safely from partial or uncertain operations |

## Installation

### With GrayMoon Desktop (recommended)

GrayMoon Desktop ships a pinned, verified copy of this package and installs the skills for you, at user level, so every Workspace and Feature on the computer has them: **Settings > AI agents > GrayMoon skills**. It needs no Git, Node.js, Python or package manager, verifies every file against `graymoon-package.json` before it installs, and updates the skills when GrayMoon Desktop itself updates.

| Folder | Read by |
|---|---|
| `~/.claude/skills` | Claude Code |
| `~/.agents/skills` | Codex, Cursor, GitHub Copilot (VS Code and CLI), Gemini CLI |

### Manually

Copy the folders under `skills/` into one of the folders above. Or install the plugin with your client's own plugin manager; for example in Claude Code:

```bash
claude plugin marketplace add Jandini/GrayMoon.Skills
claude plugin install graymoon@graymoon-skills
```

A plugin's skills are namespaced (`graymoon:graymoon-workspace`), so a client can list them twice next to the skills older GrayMoon releases put in Workspace repositories (`.claude/skills`, `.agents/skills`). GrayMoon Desktop installs plain user-level skills for that reason: a personal skill overrides a project skill of the same name.

## Package format

| File | Purpose |
|---|---|
| `plugin.json` | [Agent Plugins](https://agent-plugins.org) 1.0 manifest (read by Codex, Cursor, VS Code and GitHub Copilot) |
| `.claude-plugin/plugin.json`, `.claude-plugin/marketplace.json` | Claude Code plugin and marketplace |
| `skills/<name>/SKILL.md` | [Agent Skills](https://agentskills.io/specification), one folder per skill |
| `graymoon-package.json` | GrayMoon's package manifest: `version`, `mcpContract` and the SHA-256 of every distributed file |

There is no MCP configuration, hook or executable in the package. GrayMoon Desktop installs only `skills/**/*.md` and refuses a package with any other content under `skills/`.

All files are LF only (`.gitattributes`), because the hashes are of the exact bytes.

## Versions and compatibility

- `version` is the package's own SemVer, the same in `plugin.json`, `.claude-plugin/plugin.json`, the marketplace entry and `graymoon-package.json`.
- `mcpContract` names the GrayMoon MCP tool contract the skills are written for. GrayMoon installs only a package with its own contract number. Raise it when a skill starts to depend on a tool, parameter or result that an older GrayMoon does not have; a text-only change keeps it.
- GrayMoon pins one commit of this repository (`src/GrayMoon.App/Resources/AgentPlugin/source.json` in GrayMoon) and never downloads a newer package on its own.

## Connect GrayMoon MCP separately

The skills need the GrayMoon MCP server: turn on **Let AI agents use GrayMoon** for the Workspace in GrayMoon and create a token for the client in Settings. A standalone install of this package does **not** configure credentials or reach the local server. GrayMoon Desktop serves MCP on the loopback interface only.

## Development

```powershell
dotnet run scripts/validate.cs             # check manifests, skills and graymoon-package.json
dotnet run scripts/validate.cs -- --write  # after editing a file: rewrite the hashes, then check
```

`validate.cs` is a .NET 10 file-based app; the `Validate` workflow runs it on every push. It checks the manifests against the Agent Plugins and Agent Skills rules and the hashes of every file. It does not test a client installation or a running GrayMoon.

To ship a change in GrayMoon: commit here, then run `dev/Sync-AgentPlugin.ps1 -Ref <commit or tag>` in the GrayMoon repository, which copies the package from that commit and records it.

## Security

Only instructions and metadata are distributed; no MCP bearer tokens, workspace manifests, environment secrets, hooks or executables. Authentication, approvals and destructive action safety are enforced by GrayMoon itself, not by skill text.

## License

Consult the main [GrayMoon repository](https://github.com/Jandini/GrayMoon) for project licensing. This package does not assert a separate licence for its skill content.
