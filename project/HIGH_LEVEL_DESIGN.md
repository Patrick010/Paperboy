# High-Level Design (HLD) – JellyNews Plugin

**Status:** Live Document

## 1. Purpose
This document outlines the high-level architecture, scope, and guiding principles for the JellyNews Plugin. It serves as a blueprint for the development team to maintain alignment with long-term goals.

## 2. Scope
The project aims to:
- Provide a robust, configurable system for generating and emailing newsletters of new media in a Jellyfin library.
- Improve the testability, maintainability, and separation of concerns of the existing codebase.
- Establish a "living documentation" workflow where all documentation is kept in constant alignment with the codebase.

## 3. Architecture Overview
**Key Components:**
1. **Plugin Core (`Plugin.cs`)**: The main entry point, responsible for loading configuration and registering the plugin with Jellyfin.
2. **Scheduled Tasks (`ScanLibraryTask`, `EmailNewsletterTask`)**: Trigger the core functionality of the plugin on a schedule.
3. **Configuration (`PluginConfiguration.cs`)**: Manages all user-configurable settings.
4. **Scanner (`Scraper.cs`)**: Scans the Jellyfin library for new media items.
5. **Persistence (`SQLiteDatabase.cs`)**: Stores data about processed media in a SQLite database to prevent duplicates.
6. **Email Generation (`HTMLBuilder.cs`)**: Constructs the HTML for the email using user-provided templates.
7. **Email Sending (`Smtp.cs`)**: Sends the generated email via a user-configured SMTP server. It also provides an API endpoint for testing.

**Data Flow Example (Email Generation):**
1. `EmailNewsletterTask` runs on its schedule.
2. It calls `Smtp.SendEmail()`.
3. `Smtp` class instantiates `HtmlBuilder`.
4. `HtmlBuilder` queries the SQLite database for new media data.
5. `HtmlBuilder` constructs the HTML string.
6. `Smtp` class sends the email.
7. `HtmlBuilder` archives the processed data in the database.

## 4. Non-Functional Requirements
- **Test Coverage**: Increase unit test coverage to >80%.
- **Performance**: Ensure library scanning does not significantly impact Jellyfin server performance.
- **Security**: Securely handle user credentials (SMTP password, Imgur API key).
- **Extensibility**: The architecture should allow for adding new image hosting providers or email services in the future.

## 5. Documentation Governance
The project will adopt a "living documentation" approach, where documentation is updated in lock-step with code changes to ensure accuracy.

## 6. Deployment Model
- The plugin is deployed as a DLL file into the Jellyfin plugins directory.
- It is configured through the Jellyfin web UI.

## 7. Risks & Mitigations
- **Risk**: Unstable development environment makes testing difficult.
  **Mitigation**: Focus on robust, self-contained unit tests. Request environment fixes when blocked.
- **Risk**: Hardcoded strings and paths make rebranding or configuration changes difficult.
  **Mitigation**: The current rebranding effort addresses this. Future development should avoid hardcoding.
