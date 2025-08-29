# Activity Log

---

## ACT-019: Major Refactoring and Bug Fixes

**Date:** 2025-08-29
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To address critical bugs reported by the user, including incorrect email content, UI display errors, and application crashes. This required a complete overhaul of the plugin's core architecture.

### Outcome
- **Two-Task Workflow Restored:** The plugin now correctly uses two separate scheduled tasks: one for scanning for new media (`ScanLibraryTask`) and one for sending the email (`EmailNewsletterTask`). This separation of concerns fixes the critical bug that caused the entire library's content to be emailed on every run.
- **Database Overhauled:** The database was redesigned for efficiency and clarity. The old, confusing three-table system was replaced with a two-table system:
    - `ScannedHistory`: A permanent, lightweight table that only stores the ID of every item ever scanned.
    - `PendingNewsletter`: A queue that holds the full details of new items waiting to be emailed.
- **Robustness and Error Handling:**
    - Implemented `Guid.TryParse` safety checks when processing library IDs from the configuration. The plugin no longer crashes on invalid data (e.g., library names); it now logs a warning and skips the invalid entry.
    - Fixed a bug where items without posters would result in broken images; a fallback is now used.
    - Fixed a bug that caused malformed `//` in deep-links in emails.
- **API and UI Fixes:**
    - Introduced a `LibraryDto` to create a stable API contract for the configuration page, fixing bugs related to displaying library names and saving incorrect IDs.
    - Added a "Random 10" button and backend endpoint to allow for easy testing of the email generation workflow, as requested by the user.
- **Code Cleanup:** Removed several obsolete files and classes (`NewsletterDataService`, the old `Smtp` controller).
- **Test Suite Updated:** Refactored the entire unit test suite to align with the new, cleaner architecture. All 12 unit tests are now passing.

### Related Documents
- `Jellyfin.Plugin.Paperboy/ScheduledTasks/`
- `Jellyfin.Plugin.Paperboy/Services/Persistence/DataPersistenceService.cs`
- `Jellyfin.Plugin.Paperboy/Shared/Database/SQLiteDatabase.cs`
- `Jellyfin.Plugin.Paperboy/Scanner/Scraper.cs`
- `Jellyfin.Plugin.Paperboy/Controllers/ConfigController.cs`
- `tests/`

---

## ACT-018: Simplify Configuration and Remove Imgur

**Date:** 2025-08-24
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To simplify the plugin's configuration and remove the now-redundant Imgur integration.

### Outcome
- Removed the "Scraper Config" section from the configuration page, leaving only a single "Hostname" field for the Image Proxy.
- Fixed a javascript bug that was causing the configuration page to hang.
- Removed all Imgur-related code from the C# files and tests.
- The plugin is now simpler, more robust, and easier to configure.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Configuration/configPage.html`
- `Jellyfin.Plugin.Paperboy/Scanner/PosterImageHandler.cs`
- `Jellyfin.Plugin.Paperboy/Configuration/PluginConfiguration.cs`

---

## ACT-017: Final Fixes for Image Proxy and Test Mail

**Date:** 2025-08-24
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To address the final set of bugs reported by the user related to the new Image Proxy feature.

### Outcome
- Fixed the "duplicate column name" errors in the database initialization by adding a check for existing columns. This will make the logs cleaner.
- Made the "Test Mail" feature more robust by correctly handling items without images and by ensuring the image URL is always constructed correctly.
- Refactored the `ImageProxyController` to use an `IItemImageResolver` service to improve testability, and successfully resolved all build and test issues related to this change.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Shared/Database/SQLiteDatabase.cs`
- `Jellyfin.Plugin.Paperboy/Emails/smtp.cs`

---

## ACT-016: Implement Self-Hosted Image Proxy

**Date:** 2025-08-24
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To remove the dependency on external image hosting services by creating a self-hosted image proxy within the plugin.

### Outcome
- Created a new `ImageProxyController` that exposes a public endpoint at `/Paperboy/Image` to serve images from the Jellyfin server to unauthenticated clients.
- Decoupled the controller from Jellyfin internals by creating a new `IItemImageResolver` service, improving testability.
- Registered the new service with Jellyfin's DI container using the `IPluginServiceRegistrator` interface.
- Updated the plugin configuration to make the new "Paperboy Proxy" the default image hosting option.
- Updated the `README.md` and design documents to reflect the new feature and provide guidance on reverse proxy configuration.
- Added a full suite of unit tests for the new components.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Controllers/ImageProxyController.cs`
- `Jellyfin.Plugin.Paperboy/Services/IItemImageResolver.cs`
- `Jellyfin.Plugin.Paperboy/Services/ItemImageResolver.cs`
- `Jellyfin.Plugin.Paperboy/ServiceRegistrator.cs`
- `README.md`
- `project/HIGH_LEVEL_DESIGN.md`
- `project/LOW_LEVEL_DESIGN.md`

---

## ACT-015: Core Logic Refactoring and Unit Testing

**Date:** 2025-08-24
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To improve the robustness of the core plugin logic and increase test coverage, as per Phase 2 of the execution plan.

### Outcome
- Refactored the monolithic `Scraper.cs` and `HTMLBuilder.cs` classes into smaller, single-responsibility services (`DataPersistenceService`, `NewsletterDataService`, `HtmlService`).
- Implemented dependency injection throughout the application to support unit testing.
- Added a comprehensive unit test suite for `HtmlService`, `DataPersistenceService`, and `NewsletterDataService`. All tests are passing.
- Improved error handling with specific, custom exceptions (`DatabaseException`, `ScraperException`).
- Fixed various bugs related to database operations, test isolation, and plugin packaging.
- Updated all relevant project documentation, including the HLD, LLD, Traceability Matrix, and Changelog.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Services/`
- `tests/`
- `project/HIGH_LEVEL_DESIGN.md`
- `project/LOW_LEVEL_DESIGN.md`
- `project/TRACEABILITY_MATRIX.md`
- `CHANGELOG.md`

---

## ACT-014: Migrate to MailKit Email Library

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To replace the obsolete `System.Net.Mail` library with the modern, recommended `MailKit` library for sending emails.

### Outcome
- Added the `MailKit` NuGet package to the project.
- Refactored `Smtp.cs` to use `MailKit.Net.Smtp.SmtpClient` and `MimeKit.MimeMessage`.
- This resolves potential issues with the deprecated library and improves long-term maintainability.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Emails/smtp.cs`

---

## ACT-013: Fix Plugin Packaging Script

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To resolve runtime `FileNotFoundException` errors by ensuring all required dependencies are included in the final plugin package.

### Outcome
- Updated the `BuildScripts/package.sh` script to use the `dotnet publish` command.
- The new script now correctly gathers the main plugin DLL and all of its dependencies (like `MailKit.dll` and `MimeKit.dll`) into the final zip archive.

### Related Documents
- `BuildScripts/package.sh`

---

## ACT-012: Project Documentation Update

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To update all relevant design and process documentation to reflect the recent architectural refactoring and addition of a test suite.

### Outcome
- Updated `HIGH_LEVEL_DESIGN.md` to describe the new service-oriented architecture.
- Updated `LOW_LEVEL_DESIGN.md` to detail the new service classes and exception handling strategy.
- Updated `TRACEABILITY_MATRIX.md` to link the refactoring and testing work to project requirements.

### Related Documents
- `project/HIGH_LEVEL_DESIGN.md`
- `project/LOW_LEVEL_DESIGN.md`
- `project/TRACEABILITY_MATRIX.md`

---

## ACT-011: Add Unit Test Framework

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To add a unit testing framework to the project to enable test-driven development and improve code quality, as per Phase 2 of the execution plan.

### Outcome
- Added a new xUnit test project `Jellyfin.Plugin.Paperboy.Tests` to the solution.
- Added the Moq package for mocking dependencies.
- Wrote the first passing unit tests for the `HtmlService`.
- Refactored the entire application to use dependency injection to make the code testable.

### Related Documents
- `tests/`

---

## ACT-010: Improve Error Handling

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To improve the robustness of the application by replacing generic exception handling with specific, custom exceptions, as per Phase 2 of the execution plan.

### Outcome
- Created a new `Exceptions` directory.
- Implemented a base `PaperboyPluginException` and specific exceptions like `DatabaseException` and `ScraperException`.
- Refactored the service layer to throw and catch these specific exceptions, providing better error logging and traceability.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Exceptions/`

---

## ACT-009: Refactor Core Services

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To refactor the core logic of the plugin to improve modularity, maintainability, and testability, as per Phase 2 of the execution plan.

### Outcome
- Refactored the monolithic `Scraper.cs` class, extracting its database logic into a new `DataPersistenceService`.
- Refactored the monolithic `HTMLBuilder.cs` class, separating its concerns into a new `NewsletterDataService` and `HtmlService`.
- Renamed `HTMLBuilder.cs` to `HtmlService.cs`.
- Updated all call sites to use the new service-oriented architecture.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Services/`

---

## ACT-008: Fix `.gitignore`

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To fix the `.gitignore` file to correctly ignore temporary build artifacts, resolving a `git pull` issue for the user.

### Outcome
- Replaced outdated, specific rules with robust, case-insensitive patterns (`**/[Bb]in/`, `**/[Oo]bj/`).

### Related Documents
- `.gitignore`

---

## ACT-007: Resolve SQLite Runtime Conflict

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To resolve a runtime `FileNotFoundException` caused by a conflict between the plugin's SQLite dependency and the version provided by the Jellyfin host environment.

### Outcome
- Added the `SQLitePCLRaw.bundle_e_sqlite3` package to the project. This provides a self-contained native library, isolating the plugin from the host's dependencies.

### Related Documents
- `Jellyfin.Plugin.Paperboy/Jellyfin.Plugin.Paperboy.csproj`

---

## ACT-006: Fix Initial Project Build

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To get the project into a buildable state after discovering that the previous rebranding effort had left numerous compilation errors.

### Outcome
- Fixed syntax errors, incorrect namespaces, and broken references in multiple files.
- Successfully compiled the project, unblocking further development.

### Related Documents
- `Jellyfin.Plugin.Paperboy.sln`

---

## ACT-005: Documentation Process Refinement

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To refine the project's documentation process based on user feedback.

### Outcome
- Updated `PROJECT_REGISTRY.md` (both in `project/` and `templates/`) to include a description of the `templates/` directory and to add the `HANDOVER_BRIEF.md`.
- Created a new `templates/INITIATION.md` document to guide future project setups.
- Updated `INITIATION.md` to include a note about PRINCE2 and guidance on handling missing documents.

### Related Documents
- `project/PROJECT_REGISTRY.md`
- `templates/PROJECT_REGISTRY.md`
- `templates/INITIATION.md`

---

## ACT-004: Project Handover Preparation

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To prepare the project for handover to a new developer.

### Outcome
- Created `project/ONBOARDING.md` and `project/TASK_CHECKLIST.md` from templates.
- Authored a comprehensive `project/HANDOVER_BRIEF.md` detailing the project's status, work completed, known issues, and next steps.

### Related Documents
- `project/HANDOVER_BRIEF.md`
- `project/ONBOARDING.md`
- `project/TASK_CHECKLIST.md`

---

## ACT-003: Documentation Overhaul

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To establish a full suite of PRINCE2-aligned documentation for the project.

### Outcome
- Following the `ONBOARDING.md` process, created all missing core project documents in the `project/` directory from the `templates/`.
- This included the PID, LLD, Traceability Matrix, Use Cases, and various logs.
- Populated all new documents with the project name "Paperboy".

### Related Documents
- `project/`
- `templates/`

---

## ACT-002: Project Rebranding

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To rebrand the project from "JellyNews" to "Paperboy".

### Outcome
- Performed a comprehensive search-and-replace across the entire codebase.
- Updated all C# files, namespaces, configuration files, manifests, build scripts, and documentation.
- Worked around an unstable environment to rename project files and update all relevant paths.

### Related Documents
- `Jellyfin.Plugin.Paperboy.sln`
- `README.md`

---

## ACT-001: Initial Template Generation

**Date:** 2025-08-23
**Status:** ✅ Done
**Assignee:** Jules

### Objective
To generate a full set of reusable, content-rich documentation templates from the original project documents.

### Outcome
- Analyzed the original documents in the `project/` directory.
- Created 33 new templates in the `templates/` directory, preserving the original content while replacing project-specific details with placeholders.

### Related Documents
- `templates/`

---
