# GrayMoon.Skills

Official portable Agent Skills and plugin distribution for [GrayMoon](https://graymoon.io), the multi-repository development workspace.

The seven skills come from the **GrayMoon `main` branch, AgentSkillBundle version 17**. They teach AI agents when and how to call the GrayMoon MCP tools; the skills themselves do not perform Git operations, authenticate, or grant permissions.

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

### Portable Agent Plugins clients

Install this repository as an Agent Plugin from its Git URL or GitHub listing using **your client's supported plugin installation workflow**. The root `plugin.json` follows the [Agent Plugins specification](https://agent-plugins.org/specification); the skills use the [Agent Skills specification](https://agentskills.io/specification).

### Claude Code

```bash
claude plugin marketplace add Jandini/GrayMoon.Skills
claude plugin install graymoon@graymoon-skills
```

The Claude-specific metadata is in `.claude-plugin/`; the seven skill files are shared with all compatible clients. There is no bundled MCP server configuration, so the plugin will not create a second MCP server entry or change existing tool namespaces.

### Other Agent Skills clients

Install the `skills/` directory using the agent's supported skill manager or a direct local copy. For example, a user with Node.js may choose `npx skills add Jandini/GrayMoon.Skills -g`, but **Node.js is not required to run these skills**.

## Required: connect GrayMoon MCP separately

Install and enable GrayMoon Desktop, configure the workspace's existing MCP integration in GrayMoon, and authorize the agent. A standalone installation of this skills plugin does **not** configure credentials or make the local server accessible. GrayMoon Desktop currently exposes its MCP endpoint on the local loopback interface; cloud-hosted agents cannot reach that address without an independently authorized connection.

An agent should discover its current context with `gm_workspace_status` using its working directory. Do not direct operations at another workspace. Respect read-only repositories, holds and approval prompts; never use other Git/MCP tools to bypass GrayMoon refusals. Commit, push and merge only within the scope approved by the user.

## Updating and compatibility

Skills here are a **versioned snapshot**, not dynamically loaded from GrayMoon Desktop. Compare their documented source bundle and tool names against the installed GrayMoon release before upgrading. The source of truth for tool execution and authorization remains GrayMoon MCP. The plugin uses independent SemVer; its first plugin release is `0.1.0`.

The current GrayMoon Desktop still installs workspace-local skill projections. If both this plugin and legacy project skills are installed, a client may surface duplicates. Migration and automated updates in the GrayMoon application are a **separate application change** and are not included here.

## Development and verification

Run `python3 scripts/validate.py` (Python is a development-only tool, not a plugin runtime dependency). It checks the manifests, exact skill inventory and frontmatter, and the pinned GrayMoon source paths in `source-lock.json`. Optionally run `claude plugin validate .` if Claude Code is installed. The validator does not test actual client installation or a running GrayMoon MCP instance.

## Security

Only instructions and metadata are distributed; no MCP bearer tokens, user workspace manifests, environment secrets or arbitrary executable hooks are included. Authentication, approvals and destructive action safety are enforced by GrayMoon itself, not by skill text.

## License

Consult the main [GrayMoon repository](https://github.com/Jandini/GrayMoon) for project licensing. This package does not assert a separate licence for copied skill content.
