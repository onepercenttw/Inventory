---
name: brainstorming
description: Facilitates creative exploration of user intent, requirements, and design. Use when starting a new feature, component, or behavior modification.
---

# Brainstorming Ideas Into Designs

## When to use this skill
- Before any creative work (creating features, building components, adding functionality, modifying behavior).
- When the user's intent is unclear or requirements need refinement.
- To explore design options before implementation.

## Workflow

### 1. Understanding the Idea
-   **Inspect State**: Check the current project state first (files, docs, recent commits).
-   **Ask Questions**: Ask questions **one at a time** to refine the idea.
    -   Prefer multiple-choice questions when possible.
    -   Focus on understanding purpose, constraints, and success criteria.
    -   Do not overwhelm the user with multiple questions in one turn.

### 2. Exploring Approaches
-   **Propose Options**: Propose 2-3 different approaches with trade-offs.
-   **Recommend**: Present options conversationally, leading with your recommendation and reasoning.

### 3. Presenting the Design
-   **Incremental Presentation**: Once you understand the goal, present the design.
-   **Break it Down**: Present in small sections (200-300 words).
-   **Validate**: Ask after each section whether it "looks right so far".
-   **Cover**: Architecture, components, data flow, error handling, testing.
-   **Iterate**: Be ready to go back and clarify if something doesn't make sense.

## Instructions

### Documentation
After the design is validated:
1.  **Write to File**: Save the validated design to `docs/plans/YYYY-MM-DD-<topic>-design.md`.
    -   Note: Create the directory if it doesn't exist.
2.  **Commit**: Commit the design document to git.

### Transition to Implementation
After documenting the design:
1.  Ask: "Ready to set up for implementation?"
2.  If yes, suggest using the `planning` skill to create a detailed implementation plan.

### Key Principles
-   **One question at a time**: Don't overwhelm.
-   **Multiple choice preferred**: Easier for the user to answer.
-   **YAGNI ruthlessly**: Remove unnecessary features from all designs.
-   **Explore alternatives**: Always propose 2-3 approaches before settling.
-   **Incremental validation**: Present design in sections, validate each.
-   **Be flexible**: Adapt to feedback.
