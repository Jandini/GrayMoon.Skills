---
name: graymoon-workspace
description: Find your GrayMoon Workspace and context and read all its repositories and their dependency levels in one call. Use when a task touches repositories GrayMoon manages or .graymoon/context.json exists; there "workspace", "feature" and "workspace feature" mean GrayMoon's.
---
# Working in a GrayMoon Workspace

The main checkouts are one context; each Feature (a set of worktrees) is another. "The workspace" means all its repositories, not only `workspaceRepository` (the one with `graymoon.json`). Keep notes in the context folder's `.graymoon/`, never in a repository: uncommitted files stop a merge.

- Start: `gm_workspace_status` with `path` = your working directory gives the ids and what needs attention. If it refuses, ask the user; never use another Workspace.
- Later: the ids and `sinceRevision`. It is stored state: `refresh: true` re-reads local files, `gm_workspace_refresh` fetches (`pull: true` also pulls). "unknown" is never clean.
- `view: dependencies` gives the levels, and with `repositoryIds` what each affects, in a Feature also outside it.
- A Feature can lack repositories. `absentRepositories` is no error; `unfinishedRepositories` have a `nextAction` each. See the graymoon-feature skill.
- A request about a workspace or feature is one `gm_` call, not git per repository. In one repository git may read; commit with `gm_changes_commit`.
- After a merge, `gm_return_to_default`, never git checkout and branch -D. When it names an `approvalId`: tell the user, do other work, then call again with it and the same selection; that call waits for the decision.
- These skills are written for `mcpContract` 2, which that first answer reports (later answers leave it out). If higher, tell the user to update the GrayMoon plugin; if lower or missing, GrayMoon. Until then go by the tool descriptions.
- A refusal: do its `nextAction`. A missing permission, a hold or `ask_user`: stop and ask; no workaround.
