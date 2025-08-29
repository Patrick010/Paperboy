# High-Level Design (HLD) – Paperboy Plugin

**Status:** Live Document

## 1. Purpose
This document outlines the high-level architecture, scope, and guiding principles for the Paperboy Plugin. It serves as a blueprint for the development team to maintain alignment with long-term goals.

## 2. Scope
The project aims to:
- Provide a robust, configurable system for generating and emailing newsletters of new media in a Jellyfin library.
- Improve the testability, maintainability, and separation of concerns of the existing codebase.
- Establish a "living documentation" workflow where all documentation is kept in constant alignment with the codebase.

## 3. Architecture Overview
**Key Components:**
1.  **Plugin Core (`Plugin.cs`)**: The main entry point, responsible for loading configuration and registering the plugin with Jellyfin.
2.  **Scheduled Tasks (`ScanLibraryTask`, `EmailNewsletterTask`)**: Two distinct, independent tasks that form the core workflow.
    *   `ScanLibraryTask`: Scans the filesystem for new media and populates a "pending newsletter" queue in the database.
    *   `EmailNewsletterTask`: Reads the pending queue, generates the email, sends it, and clears the queue.
3.  **Configuration (`PluginConfiguration.cs`)**: Manages all user-configurable settings.
4.  **Services (`PaperboyService.cs`, `HtmlService.cs`, etc.)**: A layer of services that encapsulate the core business logic.
5.  **Persistence Service (`DataPersistenceService.cs`)**: A dedicated service responsible for all database interactions. It manages a two-table SQLite database:
    *   `ScannedHistory`: An efficient, permanent record of all item IDs that have ever been scanned.
    *   `PendingNewsletter`: A queue that holds the full details of new items waiting to be emailed.
6.  **Email Sending (`Smtp.cs`)**: A simple service class that handles SMTP communication using the modern `MailKit` library.
7.  **API (`ConfigController.cs`)**: An API controller that exposes endpoints for the configuration page, including fetching libraries, running the "Catch Up" and "Random 10" features, and resetting the database.
8.  **DTOs (`LibraryDto.cs`)**: Simple Data Transfer Objects used to create a stable contract between the API and the frontend.
9.  **Image Proxy (`ImageProxyController.cs`)**: A custom API endpoint that serves Jellyfin images to unauthenticated clients (e.g., email clients).

**Data Flow Example (Standard Workflow):**
1.  `ScanLibraryTask` runs on its schedule.
2.  It instantiates a `Scraper` and calls `ScanForNewItems()`.
3.  The `Scraper` queries the libraries and, for each item, checks if it exists in the `ScannedHistory` table via `DataPersistenceService`.
4.  If an item is new, the `Scraper` parses its details into a `JsonFileObj`, adds its ID to the `ScannedHistory` table, and adds the full `JsonFileObj` to the `PendingNewsletter` table.
5.  Later, `EmailNewsletterTask` runs on its schedule.
6.  It calls `DataPersistenceService.GetPendingNewsletterItems()` to get the queue.
7.  If the queue is not empty, it passes the list of items to `HtmlService` to build the email body.
8.  It then calls `Smtp.SendMail()` to send the email.
9.  Finally, it calls `DataPersistenceService.ClearPendingNewsletter()` to empty the queue.

## 4. Non-Functional Requirements
- **Test Coverage**: Increase unit test coverage to >80%.
- **Performance**: Ensure library scanning does not significantly impact Jellyfin server performance. The new database design with a simple history table is critical to this.
- **Security**: Securely handle user credentials (SMTP password).
- **Extensibility**: The architecture should allow for adding new features in a modular way.

## 5. Documentation Governance
The project will adopt a "living documentation" approach, where documentation is updated in lock-step with code changes to ensure accuracy.

## 6. Deployment Model
- The plugin is packaged using the `dotnet publish` command, which bundles the main DLL with all its dependencies.
- The `BuildScripts/package.sh` script automates this process, creating a zip file in the `RELEASES/` directory.
- It is configured through the Jellyfin web UI.

## 7. Risks & Mitigations
- **Risk**: Unstable development environment makes testing difficult.
  **Mitigation**: Focus on robust, self-contained unit tests. The new "Random 10" feature also helps test the email pipeline independently.
- **Risk**: Invalid user configuration (e.g., storing library names instead of IDs) causes crashes.
  **Mitigation**: Implemented `Guid.TryParse` checks to gracefully handle and log invalid data without crashing the application.
