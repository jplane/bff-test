---
name: test-backed-bugfix
description: Fix a task-tracker bug with a failing HTTP regression test, a minimal implementation change, and reviewable evidence.
---

Read the issue, `.github/copilot-instructions.md`, and the affected code.
Confirm that the issue has human-written acceptance criteria and fits
the permitted work type before changing code.

1. Add a focused test in the existing integration-test project.
2. Run the test and record how it fails against the old implementation.
3. Fix the behavior without weakening existing tests or changing gates.
4. Run formatting, Release build, and the full test project.
5. Prepare a small PR containing the issue link, acceptance criteria,
   the before/after test evidence, and rollback by revert.

Stop and explain the blocker if the task requires changes outside the
work-type boundaries. Never merge or release on the reviewer's behalf.
