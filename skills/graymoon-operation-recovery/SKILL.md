---
name: graymoon-operation-recovery
description: Follow GrayMoon operations and handle an interrupted call, a partial or unknown result, a hold or an abort without unsafe retries. Use when a GrayMoon call returned an operationId or a nextAction such as retry_same_call or ask_user.
---
# Operations and recovery

A change returns a receipt: `operationId`, outcome, `nextAction`. `Committed. ...` alone is finished.

- Waiting: other work first. With none left, one call with the largest `waitMs` the tool permits, or with the `approvalId`. It stays open and you go on when it answers: never end your turn to wait for the user, or repeat short calls. Still pending: call again.
- Running: `gm_operation` with `operationId`. A dropped request does not stop it; do not start it again. Without an id it lists yours.
- `idempotencyKey` names one attempt. Lost answer: the same key returns the first receipt. A retry after a result needs a new key.
- `wait` on a refusal: something else runs; then the same arguments with a new key. On ApprovalPending: the same arguments and the `approvalId`, no new key. A used one returns the receipt of its work.
- `retry_same_call`: the same arguments with a new key, once. The same failure twice: ask the user.
- `add_repositories`, `repair`, `create_with_different_name`: graymoon-feature skill. `push_parent_branch`: ask the user to push it.
- `Partial`: `targets: problems` lists what failed; a target's `detail` can have its own `nextAction`. Repeat only those. After a partial Update and Push never run it again: `gm_publish` with `mode: push`, or ask the user.
- `Unknown` after a push, merge or pull request: the remote may have changed. Read state (`gm_workspace_refresh`) before any repeat.
- `cancel: true` only when the user wants it stopped.
- `gm_authorization` that answers `awaiting_approval`: tell the user once (Agents page in GrayMoon). `action: get` waits.
- `ask_user`, a hold, or a person's abort: stop and tell the user; no other tool or git.
