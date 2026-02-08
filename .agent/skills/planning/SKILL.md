---
name: planning
description: Generates detailed implementation plans for multi-step tasks. Use when the user has a spec or feature request but needs a structured plan before coding.
---

# Planning Implementation

## When to use this skill
- Before touching any code for a complex or multi-step task.
- When the user provides a feature request, spec, or requirements.
- When the `brainstorming` phase is complete and a design is ready.

## Workflow
1.  **Announce at start:** "I'm using the planning skill to create the implementation plan."
2.  **Context:** Ensure you are in the correct context (e.g., dedicated worktree or branch).
3.  **Create Plan Document:** Save the plan to `docs/plans/YYYY-MM-DD-<feature-name>.md`.
    - Note: If the directory does not exist, create it.

## Instructions

### 1. Plan Document Header
Every plan **MUST** start with this header:

```markdown
# [Feature Name] Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use executing-plans (if available) or follow this plan task-by-task.

**Goal:** [One sentence describing what this builds]

**Architecture:** [2-3 sentences about approach]

**Tech Stack:** [Key technologies/libraries]

---
```

### 2. Bite-Sized Task Granularity
Break down the plan into small, executable steps. Each step should be one action (2-5 minutes):
-   "Write the failing test"
-   "Run it to make sure it fails"
-   "Implement the minimal code to make the test pass"
-   "Run the tests and make sure they pass"
-   "Commit"

### 3. Task Structure Template
Use this structure for each task in the plan:

```markdown
### Task N: [Component Name]

**Files:**
- Create: `exact/path/to/file.py`
- Modify: `exact/path/to/existing.py:123-145`
- Test: `tests/exact/path/to/test.py`

**Step 1: Write the failing test**

```python
def test_specific_behavior():
    result = function(input)
    assert result == expected
```

**Step 2: Run test to verify it fails**

Run: `pytest tests/path/test.py::test_name -v`
Expected: FAIL with "function not defined"

**Step 3: Write minimal implementation**

```python
def function(input):
    return expected
```

**Step 4: Run test to verify it passes**

Run: `pytest tests/path/test.py::test_name -v`
Expected: PASS

**Step 5: Commit**

```bash
git add tests/path/test.py src/path/file.py
git commit -m "feat: add specific feature"
```
```

### 4. Key Principles
-   **Exact file paths always.**
-   **Complete code in plan** (e.g., include the actual implementation, not just "add validation").
-   **Exact commands** with expected output.
-   **DRY, YAGNI, TDD**: Prioritize clean, minimal code using Test Driven Development.
-   **Frequent commits**: One commit per task/logical unit.

### 5. Execution Handoff
After saving the plan, offer execution choices to the user:
-   **Execute immediately**: User stays in the session, and you (the agent) execute tasks one by one.
-   **Parallel/New Session**: User opens a new session dedicated to executing the plan file.
