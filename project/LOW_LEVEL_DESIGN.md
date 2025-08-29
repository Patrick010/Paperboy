# Low-Level Design (LLD) – Paperboy Plugin

**Status:** Live Document

## 1. Purpose
This LLD describes the specific implementation details of the Paperboy's subsystems, with a focus on its two-task architecture, data persistence, and API design.

---

## 2. Core Architecture

The plugin's logic is separated into two distinct scheduled tasks, orchestrated by services and a centralized persistence layer.

### 2.1. Persistence Service (`DataPersistenceService`)
This service handles all interactions with the two-table SQLite database.

*   **Database Schema:**
    1.  `ScannedHistory`: A permanent, lightweight table (`ItemId`, `ItemPath`) that tracks every item ever scanned to prevent duplicates.
    2.  `PendingNewsletter`: A queue table with a full schema that holds the details of new items waiting to be emailed.

*   **Public Methods:**
    *   `OpenConnection()` / `CloseConnection()`: Manages the database connection.
    *   `IsItemInHistory(string itemPath)`: Checks if an item exists in the `ScannedHistory` table.
    *   `MarkItemInHistory(string itemId, string itemPath)`: Adds a new item's ID and path to the `ScannedHistory` table.
    *   `SaveItemToPending(JsonFileObj item)`: Saves a new item's full details to the `PendingNewsletter` table.
    *   `GetPendingNewsletterItems()`: Retrieves all items from the `PendingNewsletter` table.
    *   `ClearPendingNewsletter()`: Deletes all records from the `PendingNewsletter` table after an email has been sent.
    *   `ResetDatabase()`: Deletes the entire database file for a clean start.

### 2.2. Core Logic Components

*   **`ScanLibraryTask` & `Scraper.cs`**
    *   **Purpose:** The `ScanLibraryTask` initiates the scanning process. It creates a `Scraper` instance which contains the core scanning logic.
    *   **`Scraper.ScanForNewItems()`**:
        1.  Queries all items from the user's monitored libraries.
        2.  For each item, it calls `DataPersistenceService.IsItemInHistory()`.
        3.  If an item is new, it calls its internal `ParseItem()` method to create a `JsonFileObj`.
        4.  It then immediately calls `MarkItemInHistory()` and `SaveItemToPending()` to add the item to both database tables.
    *   **Hardening:** The logic uses `Guid.TryParse` when processing the list of library IDs from the configuration, preventing crashes if the config contains invalid data.

*   **`EmailNewsletterTask` & `HtmlService.cs` & `Smtp.cs`**
    *   **Purpose:** The `EmailNewsletterTask` orchestrates the email generation and sending process.
    *   **Logic:**
        1.  Calls `DataPersistenceService.GetPendingNewsletterItems()` to get the list of new items.
        2.  If the list is not empty, it passes it to `HtmlService.BuildNewsletterHtml(List<JsonFileObj> newItems)`.
        3.  The `HtmlService` generates the final HTML string in memory, including grouping series episodes.
        4.  The task then passes the HTML string to `Smtp.SendMail(string htmlBody)`.
        5.  The `Smtp` service, using `MailKit`, sends the email.
        6.  Finally, the task calls `DataPersistenceService.ClearPendingNewsletter()`.

### 2.3. API and Configuration

*   **`ConfigController.cs`**
    *   **Purpose:** Provides all backend API endpoints for the plugin's configuration page.
    *   **Endpoints:**
        *   `GET /Libraries`: Fetches the list of available libraries using `LibraryDto` for a stable contract.
        *   `POST /CatchUp`: Marks all items in selected libraries as "seen" by adding them to the `ScannedHistory` table. Hardened with `Guid.TryParse`.
        *   `POST /Test`: Sends a test email to verify SMTP settings.
        *   `POST /Reset`: Deletes the plugin's database.
        *   `POST /Random10`: A test utility that adds 10 random items to the `PendingNewsletter` table.

*   **`PaperboyService.cs`**
    *   **Purpose:** Acts as a service layer for the `ConfigController`, containing the business logic for fetching libraries and running the Catch Up process.

### 2.4. Image Proxy

*   **`ImageProxyController.cs`**
    *   **Purpose:** Securely serves Jellyfin images to unauthenticated email clients.
    *   **Endpoint:** `GET /Paperboy/Image`
    *   **`PosterImageHandler.cs`**: A helper class used by the `Scraper` and `ConfigController` to generate the full, absolute URL for the image proxy (e.g., `https://mydomain.com/Paperboy/Image?id=...`). It also handles providing a fallback image URL for items without a poster.

---

## 3. Ongoing Maintenance
All development tasks must follow the [Task Execution Checklist](./TASK_CHECKLIST.md) to ensure consistency, quality, and security.
