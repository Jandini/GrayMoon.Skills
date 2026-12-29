---
name: graymoon-feature
description: Create a GrayMoon Feature (a set of worktrees on one branch), add repositories to it, repair it and work in it. Use when the user wants a new Feature, when a Feature lacks a repository the work needs, or needs repair or removal; in a GrayMoon Workspace "feature" or "workspace feature" means this.
---
# Features

A Feature has a worktree of every repository, or only of chosen ones, on a branch named after it, in its own folder, with its own `contextId`.

- **Create:** `gm_feature_create` with `workspaceId` and `name`; for narrow work also `repositoryIds`, only what you will change or build. The Workspace repository comes along. Use the receipt's `contextId` in every later call, and work in the Feature's folder.
- **Not created** (`create_with_different_name`, state `creation_failed`): use a new name, not the old one. GrayMoon clears what is left when it holds no work.
- **A repository is missing** (`nextAction` `add_repositories`, `absentRepositories`): when the work needs it, add it without asking: `gm_feature_add_repositories`, all in one call. Never change, build or read it in the main checkouts instead. Being affected is no reason to add one. Among several agents only the lead adds. `OperationBusy`: wait, then repeat; file edits can go on.
- **Repair** (`nextAction` `repair`, state `needs_repair`): `gm_feature_repair` once; until then merge, publish and update are refused. It locks the whole Workspace, and its receipt does not show whether it works or waits: when it still runs 10 minutes after `acceptedAt`, ask the user whether to cancel it. What fails again: ask the user.
- **Finish:** use the graymoon-merge skill: its approval also removes the Feature when nothing can be lost.
- **Remove without a merge, or roll back:** no tool; a person does it in GrayMoon.

Never use `git worktree` or delete Feature folders yourself. A change without `contextId` is refused once a Workspace has Features.
