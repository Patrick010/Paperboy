# Project Backlog

**Date:** 2025-08-23
**Status:** Live Document

## 1. Purpose

This document serves as the tactical backlog for the JellyNews Plugin. It contains a list of clearly defined, approved tasks for future implementation. The process for managing this backlog is defined in the `PID.md`.

---

## 2. Backlog Items

All new tasks added to this backlog **must** use the template defined in the `PID.md`'s "Project Controls" section.

### High Priority

-   **Task ID:** `REFACTOR-001`
-   **Source:** `project/HIGH_LEVEL_DESIGN.md`
-   **Priority:** HIGH
-   **Dependencies:** None
-   **Description:** Refactor the `Scraper.cs` and `HTMLBuilder.cs` classes to improve maintainability. This involves breaking them down into smaller, more focused classes with single responsibilities (e.g., a dedicated `DatabaseService`).
-   **Acceptance Criteria:**
    -   `[ ]` The `Scraper` class is refactored into smaller, more manageable components.
    -   `[ ]` The `HTMLBuilder` class is refactored.
    -   `[ ]` All existing functionality remains intact and is covered by unit tests.
-   **Estimated Effort:** Large

### Medium Priority

-   **Task ID:** `FEAT-HOSTING-001`
-   **Source:** `project/FUTURE_ENHANCEMENTS.md`
-   **Priority:** MEDIUM
-   **Dependencies:** A stable API
-   **Description:** Add support for a new image hosting service (e.g., a user-configurable S3 bucket) as an alternative to Imgur.
-   **Acceptance Criteria:**
    -   `[ ]` Users can select the new hosting service in the plugin configuration.
    -   `[ ]` Posters are successfully uploaded to and served from the new service.
-   **Estimated Effort:** Medium

### Low Priority

-   **Task ID:** `TECH-DEBT-001`
-   **Source:** `Code Analysis`
-   **Priority:** LOW
-   **Dependencies:** None
-   **Description:** Improve error handling throughout the plugin by replacing generic `try...catch` blocks with more specific exception handling.
-   **Acceptance Criteria:**
    -   `[ ]` A review of the codebase is conducted to identify areas for improved error handling.
    -   `[ ]` Specific exceptions are implemented for common error conditions (e.g., database connection failure, API errors).
-   **Estimated Effort:** Small
