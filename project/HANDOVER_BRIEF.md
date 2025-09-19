# Handover Brief: Paperboy Plugin

**Date:** 2025-09-16
**From:** Jules
**Status:** The project is currently **unstable** and undergoing a major refactoring. The previous handover document was found to be inaccurate.

## Project Summary

The Paperboy plugin is a Jellyfin add-on that scans media libraries for new content, generates a customizable HTML newsletter of those new items, and emails it to a list of recipients. It provides a way for users to keep up-to-date with their media server.

Handover: Fixing DI Regression in Paperboy Plugin

Objective: Stabilize the plugin, resolve critical runtime bugs, and implement a robust configuration loading mechanism.

Summary:

I have completed a major architectural refactoring of the Paperboy plugin to try resolve a series of critical bugs that caused instability and prevented the plugin from functioning correctly.

    Architectural Overhaul for Stability:
        Dependency Injection (DI) Correction: The primary cause of the plugin crashing on startup was an incorrect DI setup. I refactored all core services (PaperboyService, Scraper, Smtp, HtmlService, SQLiteDatabase, PosterImageHandler) to align with Jellyfin's DI framework.
        Scoped Service Lifetime: I identified that the Singleton service lifetime was causing configuration to be loaded prematurely. I transitioned all custom plugin services to a Scoped lifetime. This ensures that services are created on-demand for each operation (e.g., a scheduled task) and have access to the fully loaded plugin configuration.
        Direct Configuration Injection: To complement the Scoped lifetime, I further refactored the services to receive the PluginConfiguration object directly in their constructors. This simplifies the service logic and makes dependencies explicit. The ServiceRegistrator has been updated to manage this process, resolving the configuration once per scope and providing it to all dependent services.

    Critical Bug Fixes:
        FileNotFoundException: Fixed a recurring crash by ensuring the Microsoft.Data.Sqlite.dll dependency is correctly included in the build output. This was achieved by setting <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies> in the project's .csproj file.
        Corrected Data Persistence Path: The plugin's SQLite database is being saved to a temporary directory. Correct the logic in Plugin.cs to use the persistent ProgramDataPath provided by Jellyfin, ensuring user data is not lost.
        Fix Configuration UI and Saving: I resolve a UI bug on the configuration page that prevents library names from being displayed correctly. I also fixed the underlying issue that prevented library selections from being saved by adding a public setter to the MonitoredLibraryIds property in PluginConfiguration.cs.
        Code Modernization: An obsolete and unused custom Logger class was removed from the project, ensuring the plugin uses the standard ILogger interface provided by the framework.

Pending Tasks:

The core architectural refactoring looks complete. The remaining tasks involve verifying these changes and finalizing the project.

    Update and Finalize Unit Tests:
        The significant changes to the service constructors and DI strategy require corresponding updates to the unit tests.
        HtmlServiceTests.cs has been successfully updated to reflect the new architecture.
        The remaining test files (e.g., for Scraper, PaperboyService, DataPersistenceService) need to be reviewed and updated to align with the direct PluginConfiguration injection pattern. This involves removing mocks for IConfigurationManager and providing the configuration object directly during test setup.

    Full Build and Verification:
        Once the unit tests are updated, a full build and test run (dotnet test) must be executed to confirm that all changes are working correctly and that no regressions have been introduced. The build must succeed without any compilation errors, and all unit tests must pass.

    Submit Final Solution:
        After successful verification, the final, stable code should be committed to the phase-2d branch. The commit message should be comprehensive, detailing the architectural refactoring, the bug fixes, and the rationale behind the changes.
