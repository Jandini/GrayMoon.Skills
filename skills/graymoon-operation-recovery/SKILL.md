---
name: graymoon-operation-recovery
description: Follow GrayMoon operations and handle an interrupted call, a partial or unknown result, a hold or an abort without unsafe retries. Use when a GrayMoon call returned an operationId or a nextAction such as retry_same_call or ask_user.
---
# Operations and recovery

A change returns a receipt: `operationId`, outcome, `nextAction`. A one-line `Committed. ...` is finished.

- Running: `gm_operation` with `operationId` and `waitMs`. It goes on when your request is dropped; do not start it again. Without an id it lists yours.
- `idempotencyKey` names one attempt. Lost answer: the same key returns the first receipt. A retry after a result needs a new key, or you get the old receipt again.
- `wait` on a refusal: something else runs. Wait, then the same arguments with a new key.
- `retry_same_call`: the same arguments with a new key, once. The same failure twice: ask the user.
- `add_repositories`, `repair`, `create_with_different_name`: see the graymoon-feature skill. `push_parent_branch`: ask the user to have it pushed.
- `Partial`: `targets: problems` lists what failed; a target's `detail` can have its own `reason` and `nextAction`. Repeat only those. After a partial Update and Push never run the same call again: `gm_publish` with `mode: push`, or ask the user.
- `Unknown` after a push, merge or pull request: the remote may have changed. Read state again (`gm_workspace_refresh`, `gm_workspace_status`); never blindly repeat it.
- `cancel: true` only when the user wants it stopped, also for a long repair. Wait for its final state.
- `gm_authorization` that answers `awaiting_approval`: tell the user once that it is on the Agents page in GrayMoon, and go on with what needs no push.
- `ask_user`, a hold, or an operation a person aborted: stop and tell the user. Do not go on with another tool or git.
