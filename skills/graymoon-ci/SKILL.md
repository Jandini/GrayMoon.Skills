---
name: graymoon-ci
description: Check CI for the repositories of a GrayMoon Workspace or Feature in one call and find out why a build failed. Use after a push, or when the user asks whether CI, the build or the pipeline is green, or why it is red.
---
# CI results

`gm_ci` reads CI for every repository of the context in one call. It works with whatever CI system the Workspace uses; never poll with gh or open the CI website.

1. Call `gm_ci` after a push, for the whole context; `repositoryIds` only for repositories the user named.
2. Do other work first. With none, `wait: true` keeps the call open until CI is done or the first failure, and you go on by yourself: do not end your turn to wait for the user, or repeat short calls. Still pending: call it again. Not needed inside a merge: `gm_merge` waits for CI itself.
3. A failure names its job, step and the log lines that say why. Fix the lowest dependency level first: its failure often causes the ones above it. In a Feature commit the fix, and publish it when you may push there; in the main checkouts only when the user asked for it. Then check again.
4. Only `passed` is green. `not_pushed` means CI never saw the commit, `unknown` means nobody answered, `none` means there is no CI for it. Say so; never report them as green.

GrayMoon cannot start, rerun or cancel CI: ask the user.
