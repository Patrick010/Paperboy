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
1. **Plugin Core (`Plugin.cs`)**: The main entry point, responsible for loading configuration and registering the plugin with Jellyfin.
2. **Scheduled Tasks (`ScanLibraryTask`, `EmailNewsletterTask`)**: Trigger the core functionality of the plugin on a schedule.
3. **Configuration (`PluginConfiguration.cs`)**: Manages all user-configurable settings.
4. **Scanner (`Scraper.cs`)**: An orchestrator class that uses other services to scan the Jellyfin library for new media items.
5. **Persistence Services (`DataPersistenceService.cs`, `NewsletterDataService.cs`)**: A set of services responsible for all database interactions. `DataPersistenceService` handles low-level saving and checking of items, while `NewsletterDataService` handles higher-level queries for generating the newsletter.
6. **Email Generation (`HtmlService.cs`)**: A service responsible for constructing the HTML for the email using user-provided templates and data from the persistence services.
7. **Email Sending (`Smtp.cs`)**: An API controller that orchestrates the email generation and sending process. It uses the modern `MailKit` library to handle SMTP communication, replacing the obsolete `System.Net.Mail`.
8. **Image Proxy (`ImageProxyController.cs`)**: A custom API endpoint that serves Jellyfin images to unauthenticated clients (e.g., email clients). This removes the need for external image hosting services.

**Data Flow Example (Email Generation):**
1. `EmailNewsletterTask` runs on its schedule.
2. It calls the `Smtp.SendEmail()` API endpoint.
3. The `Smtp` class instantiates the `HtmlService` and its dependencies (`NewsletterDataService`, `SQLiteDatabase`, `Logger`).
4. The `HtmlService` calls the `NewsletterDataService` to get the newsletter items.
5. The `NewsletterDataService` queries the SQLite database for the data.
6. The `HtmlService` uses the data to construct the final HTML string.
7. The `Smtp` class sends the email.

**Data Flow Example (Image Proxy):**
1. An email client requests an image from a URL like `http://<your-jellyfin>/Paperboy/Image?id=<item-id>`.
2. The `ImageProxyController` receives the request.
3. It uses the `item-id` to look up the image's real path on the server using the Jellyfin API.
4. It reads the image file from disk and streams it back to the email client in the HTTP response.

## 4. Non-Functional Requirements
- **Test Coverage**: Increase unit test coverage to >80%.
- **Performance**: Ensure library scanning does not significantly impact Jellyfin server performance.
- **Security**: Securely handle user credentials (SMTP password, Imgur API key).
- **Extensibility**: The architecture should allow for adding new image hosting providers or email services in the future.

## 5. Documentation Governance
The project will adopt a "living documentation" approach, where documentation is updated in lock-step with code changes to ensure accuracy.

## 6. Deployment Model
- The plugin is packaged using the `dotnet publish` command, which bundles the main DLL with all its dependencies (e.g., `MailKit.dll`, `MimeKit.dll`).
- The `BuildScripts/package.sh` script automates this process, creating a zip file in the `RELEASES/` directory.
- The entire contents of the `publish` directory (or the unzipped file) must be deployed to the Jellyfin plugins directory to ensure all dependencies are available at runtime.
- It is configured through the Jellyfin web UI.

## 7. Risks & Mitigations
- **Risk**: Unstable development environment makes testing difficult.
  **Mitigation**: Focus on robust, self-contained unit tests. Request environment fixes when blocked.
- **Risk**: Hardcoded strings and paths make rebranding or configuration changes difficult.
  **Mitigation**: The current rebranding effort addresses this. Future development should avoid hardcoding.
