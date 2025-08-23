# Future Enhancements & Product Vision

> **Note:** See the [`TRACEABILITY_MATRIX.md`](./TRACEABILITY_MATRIX.md) for status and implementation tracking of these enhancements.

**Date:** 2025-08-23
**Status:** Living Document

## 1. Purpose

This document serves as a dedicated "parking lot" for new ambitions and feature ideas that have emerged during development but are not part of the current, committed roadmap. It is meant to capture long-term vision without disrupting the alignment and verification process of the active development phases.

---

## 2. Planned Technical Enhancements

This section lists specific technical features and improvements that are candidates for future development phases.

*   **Improved Error Handling:**
    *   Refactor the current generic `try...catch` blocks to use more specific, typed exceptions. This will make debugging easier and allow for more granular error handling.
    *   Implement user-facing notifications for critical failures (e.g., email sending fails repeatedly).
*   **Code Refactoring:**
    *   Break down the large `Scraper.cs` and `HTMLBuilder.cs` classes into smaller, more focused services to improve maintainability and testability, following the Single Responsibility Principle.
*   **Expanded Test Coverage:**
    *   Add comprehensive unit tests for all public methods in the core logic classes.
    *   Create integration tests that cover the full workflow from scanning to email sending.
*   **Alternative Image Hosting:**
    *   Add support for alternative image hosting services beyond Imgur and local hosting, such as a user-configurable S3 bucket or other cloud storage providers.
*   **Email Provider Presets:**
    *   To simplify setup, add pre-configured SMTP settings for popular email providers like Gmail, Outlook, etc.
*   **Performance Optimizations:**
    *   Optimize the database queries in `Scraper.cs` and `HTMLBuilder.cs`, particularly the multiple checks for existing items, to improve performance on large Jellyfin libraries.
*   **Modernize Email Library:**
    *   Migrate the email sending logic from the deprecated `System.Net.Mail.SmtpClient` to a modern, more robust library like `MailKit`. This will improve security (better support for modern authentication protocols), provide better error handling, and ensure long-term maintainability.

---

## 3. UI/UX Enhancements

*   **Configuration Page Redesign:**
    *   Improve the layout and user experience of the plugin's configuration page.
    *   Add more interactive elements, such as a "Test Connection" button for the database or more detailed feedback from the "Send Test Email" button.

---
