# Paperboy Roadmap

**Date:** 2025-08-24
**Status:** Live Document

## 1. Introduction

This document provides a high-level, strategic roadmap for the Paperboy plugin. It is organized by major themes and outlines the development trajectory from the current stable state to future enhancements.

This document is not a detailed task tracker. For a log of completed work, see [`ACTIVITY.md`](./logs/ACTIVITY.md). For the immediate next steps, see [`CURRENT_STATE.md`](./logs/CURRENT_STATE.md). For a list of all potential long-term ideas, see [`FUTURE_ENHANCEMENTS.md`](./FUTURE_ENHANCEMENTS.md).

---

## 2. Phase 1: Foundational Setup & Rebranding

This phase focused on establishing a clean, rebranded project skeleton and configuring basic tooling.

-   **Project Renaming:** Rename project files and namespaces from "Newsletters" to "Paperboy".
-   **Documentation Update:** Update all documentation and configuration files with new names and URLs.
-   **Build Script Simplification:** Simplify build scripts for the current execution environment.

---

## 3. Phase 2: Core Logic Hardening & Testing

This phase focused on improving the robustness of the core plugin logic and increasing test coverage.

-   **Core Logic Refactoring:** Refactor `Scraper.cs` and `HTMLBuilder.cs` into smaller, more focused classes.
-   **Error Handling Improvement:** Improve error handling with more specific, typed exceptions.
-   **Test Coverage Expansion:** Add comprehensive unit tests for all core components.
-   **Dependency Issue Resolution:** Address the `dotnet` dependency issue to enable CI/CD.

---

## 4. Phase 3: Feature Enhancements

This next major phase of work focuses on implementing new features.

-   **Self-Hosted Image Proxy:** Implement a self-hosted image proxy to remove the dependency on external image hosting services.
-   **Email Provider Presets:** Add pre-configured settings for popular email providers.
-   **UI/UX Improvements:** Improve the UI/UX of the plugin configuration page.
-   **Performance Optimizations:** Optimize database queries for large libraries.

---

## 5. Future Vision

Beyond the next major phase, development will focus on expanding the core feature set and improving the user experience.

-   **Advanced API Governance:** Introduce rate limiting, usage quotas, and more sophisticated security controls.
-   **Enhanced User Interface:** Develop a more feature-rich web UI for managing all aspects of the platform.
