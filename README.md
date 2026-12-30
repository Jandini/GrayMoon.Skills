# GrayMoon.Skills

The plugin that teaches your AI tool to work with [GrayMoon](https://graymoon.io), the multi-repository development workspace. Then you can say "commit workspace", "is CI green?" or "merge the feature", and the AI tool uses GrayMoon for it.

The plugin is called `graymoon`. You install it once, for all your workspaces.

## Before you start

In GrayMoon Desktop:

1. Connect your AI tool in **Settings > AI agents**.
2. Turn on **Let AI agents use GrayMoon** for the Workspace.

The plugin needs this connection and does not set it up. What an AI tool may do is decided there and in GrayMoon's approvals, never by the plugin.

## Install

Pick your AI tool, run the commands in a terminal, and start a new session. You get the latest release, the state of `main`.

### Claude Code

```bash
claude plugin marketplace add Jandini/GrayMoon.Skills
claude plugin install graymoon@graymoon-skills
```

### Codex

```bash
codex plugin marketplace add Jandini/GrayMoon.Skills
codex plugin add graymoon@graymoon-skills
```

### Grok Build

Nothing to do when the plugin is installed in Claude Code: Grok Build reads it from there. Otherwise:

```bash
grok plugin install Jandini/GrayMoon.Skills --trust
```

### Cursor

In PowerShell or Git Bash, then restart Cursor:

```bash
git clone https://github.com/Jandini/GrayMoon.Skills "$HOME/.cursor/plugins/local/graymoon"
```

### A fixed release

In Claude Code, add the version to the first command to stay on one of the [releases](#releases): `claude plugin marketplace add Jandini/GrayMoon.Skills@0.3.2`. You then get no updates. Most people do not need this.

### Check it

Ask your AI tool: "What is the status of my GrayMoon workspace?"

The Claude Code and Codex commands were run on 2026-12-28 (Claude Code 2.1.358, Codex 0.180.0). The Grok Build and Cursor steps follow the vendors' documentation and were not run.

## Update

| Tool | Command |
|---|---|
| Claude Code | `claude plugin marketplace update graymoon-skills`, then `claude plugin update graymoon@graymoon-skills`. Or turn on auto-update once in `/plugin`, **Marketplaces** |
| Codex | `codex plugin marketplace upgrade graymoon-skills` |
| Grok Build | `grok plugin update graymoon` |
| Cursor | `git -C "$HOME/.cursor/plugins/local/graymoon" pull`, then restart Cursor |

Start a new session afterwards.

## Remove

| Tool | Command |
|---|---|
| Claude Code | `claude plugin uninstall graymoon@graymoon-skills` |
| Codex | `codex plugin remove graymoon@graymoon-skills` |
| Grok Build | `grok plugin uninstall graymoon` |
| Cursor | Delete the folder `.cursor/plugins/local/graymoon` in your user profile |

More about plugins: [Claude Code](https://code.claude.com/docs/en/discover-plugins), [Codex](https://learn.chatgpt.com/docs/plugins), [Grok Build](https://docs.grok.com/build/features/skills-plugins-marketplaces), [Cursor](https://docs.grok.com/build/agents-window/plugins).

## What it can do

Just ask in your own words. The AI tool picks the skill.

| Skill | What you get |
|---|---|
| `graymoon-workspace` | The state of all repositories and how they depend on each other |
| `graymoon-changes` | Review and commit changes, and push them when you ask |
| `graymoon-ci` | Whether CI is green, and why it failed |
| `graymoon-feature` | A Feature: one branch and folder across all repositories, or only those the work needs |
| `graymoon-publish` | Push in dependency order and open pull requests |
| `graymoon-merge` | Merge pull requests in dependency order and wrap up |
| `graymoon-operation-recovery` | Safe handling of an interrupted or partly finished operation |

Want a complete engineering method on top, with specification, reviews and delivery? See [GrayMoon.Engineer](https://github.com/Jandini/GrayMoon.Engineer).

## Releases

| Version | What is new |
|---|---|
| 0.3.2 | Agents do other work first, then wait in one open call for your decision, CI or running work, and go on by themselves. Corrects how a call is repeated while an approval is pending |
| 0.3.1 | No change to the skills. Removes a reference to a missing release skill from the instructions of this repository |
| 0.3.0 | For MCP contract 2. Agents create a Feature with only the repositories the work needs, add others when they need them, and repair a Feature. Says when a retry needs a new key and when to stop and ask |
| 0.2.1 | Says that GrayMoon pulls the main checkouts after a complete merge of a Feature, and what to do when one cannot be pulled |
| 0.2.0 | A plugin of each AI tool, which installs and updates it: Claude Code, Codex, Grok Build and Cursor. Agents commit in Features by themselves where GrayMoon allows it. Says when the plugin and GrayMoon do not fit together |
| 0.1.0 | First release |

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
