# GrayMoon.Skills

The official plugin for AI tools that work with [GrayMoon](https://graymoon.io), the multi-repository development workspace.

Its agent skills teach AI agents when and how to call the GrayMoon MCP tools. The skills themselves do not run Git, authenticate or grant permissions: GrayMoon enforces every operation through its MCP access controls, whatever a skill says.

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

## Install

Your AI tool installs, updates and removes the plugin. GrayMoon does not, and works without it.

The skills need the GrayMoon MCP server, which the plugin does not configure: in GrayMoon Desktop, connect your AI tool in **Settings > AI agents** and turn on **Let AI agents use GrayMoon** for the Workspace.

### Claude Code

```bash
claude plugin marketplace add Jandini/GrayMoon.Skills
claude plugin install graymoon@graymoon-skills
```

Then start a new session, or run `/reload-plugins`.

| | |
|---|---|
| Update | `claude plugin marketplace update graymoon-skills`, then `claude plugin update graymoon@graymoon-skills`. Or turn on auto-update for `graymoon-skills` in `/plugin`, **Marketplaces** |
| Remove | `claude plugin uninstall graymoon@graymoon-skills` |
| Documentation | [Discover and install plugins](https://code.claude.com/docs/en/discover-plugins) |

### Codex

```bash
codex plugin marketplace add Jandini/GrayMoon.Skills
codex plugin add graymoon@graymoon-skills
```

Then start a new session.

| | |
|---|---|
| Update | `codex plugin marketplace upgrade graymoon-skills` (updates the installed plugin too) |
| Remove | `codex plugin remove graymoon@graymoon-skills` |
| Documentation | [Plugins](https://learn.chatgpt.com/docs/plugins) |

### Grok Build

Grok Build also reads the plugins of Claude Code, so it needs nothing when the plugin is installed there. Otherwise:

```bash
grok plugin install Jandini/GrayMoon.Skills --trust
```

| | |
|---|---|
| Update | `grok plugin update graymoon` |
| Remove | `grok plugin uninstall graymoon` |
| Documentation | [Skills, plugins and marketplaces](https://docs.grok.com/build/features/skills-plugins-marketplaces) |

### Cursor

Clone the plugin into Cursor's folder for local plugins (PowerShell or Git Bash), then restart Cursor or run **Developer: Reload Window**:

```bash
git clone https://github.com/Jandini/GrayMoon.Skills "$HOME/.cursor/plugins/local/graymoon"
```

| | |
|---|---|
| Update | `git -C "$HOME/.cursor/plugins/local/graymoon" pull`, then reload Cursor |
| Remove | Delete the folder `.cursor/plugins/local/graymoon` in your user profile |
| Documentation | [Plugins](https://docs.grok.com/build/agents-window/plugins) |

The Claude Code and Codex commands were run on 2026-12-28 (Claude Code 2.1.358, Codex 0.180.0). The Grok Build and Cursor steps follow the vendors' documentation and were not run.

## Package format

| File | Purpose |
|---|---|
| `plugin.json` | [Agent Plugins](https://agent-plugins.org) 1.0 manifest (read by Codex, Cursor, VS Code and GitHub Copilot) |
| `.claude-plugin/plugin.json`, `.claude-plugin/marketplace.json` | Claude Code plugin and marketplace |
| `skills/<name>/SKILL.md` | [Agent Skills](https://agentskills.io/specification), one folder per skill |

There is no MCP configuration, hook or executable in the plugin. All files are LF only (`.gitattributes`).

## Versions and compatibility

- The plugin has its own SemVer `version`, the same in `plugin.json` and `.claude-plugin/plugin.json`. It does not follow the version of GrayMoon. The AI tools install from `main`, and a tag marks each released version.
- `extensions.io.graymoon.mcpContract` in `plugin.json` is the GrayMoon MCP tool contract the skills are written for. GrayMoon reports its own as `mcpContract` in `gm_workspace_status`. When they differ, the `graymoon-workspace` skill makes the agent tell you which side to update. Nothing is blocked.

## Development

```bash
dotnet run scripts/validate.cs
```

`validate.cs` is a .NET 10 file-based app. It checks the manifests, the skills, and that every tool and argument a skill names is in the MCP contract (`scripts/mcp-contract.json`, a copy of `src/GrayMoon.App.Tests/TestAssets/mcp-contract.json` in GrayMoon). The `Validate` workflow runs it on every push, and in a pull request to `main` it also requires a higher version when the plugin changed. It does not test an installation or a running GrayMoon.

## Security

Only instructions and metadata are distributed; no MCP bearer tokens, workspace manifests, environment secrets, hooks or executables. Authentication, approvals and destructive action safety are enforced by GrayMoon itself, not by skill text.

## License

Consult the main [GrayMoon repository](https://github.com/Jandini/GrayMoon) for project licensing. This package does not assert a separate licence for its skill content.
