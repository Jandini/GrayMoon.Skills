---
name: graymoon-changes
description: Review and commit file changes across GrayMoon repositories in one call each, and push them in the same call when asked. Use after each finished step in a Feature, and when the user asks what changed, to commit, or to commit and push, including "commit workspace" or "commit feature".
metadata:
  graymoon-bundle: "18"
---
# Changes and commits

One call covers many repositories; never loop over them with git status. Tell the user about uncommitted changes.

1. `gm_workspace_status` with `refresh: true` shows which repositories have changes; `view: files` lists the files.
2. Writing the message for changes you did not make: `view: evidence` (files with line counts); read single diffs only where needed.
3. `gm_changes_commit` commits every repository with changes in one call with one concise `message`; all changes when nothing is staged, else what is staged. It reads local Git itself: no refresh before or after. Name `repositories` only to leave others out.
   - In a Feature, when `access` holds `commit_in_features` or `commit`: commit after each finished step, without asking. When other agents work in the same Feature, the one that leads them commits, and names in `repositories` only those the finished step changed and nobody is still writing to.
   - Otherwise, and always in the main checkouts: only when the user asked to commit.
4. Commit **and push**:
   - one repository, or several that do not use each other's packages: `push: true` on the commit. That is the whole job: no refresh, no second push.
   - several that use each other's packages: commit, then `gm_publish` once.
5. Never run `git commit` yourself, also not in one repository.
6. `DefaultBranchCommits` lists repositories on their default branch: ask the user before `allowDefaultBranch: true`.

One bad entry changes nothing. On `Partial`, report what failed and do not repeat what succeeded: a commit whose push failed is made, so push it with `gm_publish`.
