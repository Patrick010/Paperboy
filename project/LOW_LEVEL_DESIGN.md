# Low-Level Design (LLD) – Paperboy Plugin

**Status:** Live Document

## 1. Purpose
This LLD describes the specific implementation details of the Paperboy's subsystems, with a focus on its core service-oriented architecture, data persistence, and error handling.

---

## 2. Core Services Architecture

The plugin's core logic is decomposed into several single-responsibility services to improve modularity, testability, and maintainability. The main entry points (`ScanLibraryTask`, `Smtp`) are responsible for orchestrating these services.

### 2.1. Persistence Services
These services handle all interactions with the SQLite database.

*   **`DataPersistenceService`**
    *   **Purpose:** Provides low-level database operations. It wraps all SQLite calls to provide a clear persistence API and handles database-specific exceptions.
    *   **Public Methods:**
        *   `OpenConnection()` / `CloseConnection()`: Manages the database connection.
        *   `IsInDatabase(string table, string filename)`: Checks if a record exists.
        *   `SaveItem(JsonFileObj item)`: Saves a new media item record to the database.
        *   `CopyCurrRunDataToPaperboyData()`: Archives processed items for the current newsletter run.
        *   `FindImageURL(string title)`: Searches for a pre-existing image URL for a given title.

*   **`NewsletterDataService`**
    *   **Purpose:** Provides higher-level data retrieval logic specifically for building the newsletter. It uses the `DataPersistenceService` for its database access.
    *   **Public Methods:**
        *   `GetNewsletterItems()`: Fetches all items for the current newsletter.
        *   `GetSeriesSummary(JsonFileObj seriesItem)`: Calculates and formats the season/episode summary string for a given TV series.
        *   `IsReadyToSend()`: Checks if there is any data to be sent in the current newsletter.

### 2.2. HTML Generation Service

*   **`HtmlService`**
    *   **Purpose:** Responsible for generating the final HTML of the newsletter. It is a pure presentation-layer service that has no direct database access.
    *   **Public Methods:**
        *   `BuildNewsletterHtml()`: The main entry point. It orchestrates fetching data (via `NewsletterDataService`) and populating the HTML templates.

### 2.3. Other Core Components

*   **`Scraper.cs`**: Orchestrates the library scanning process. It uses the `DataPersistenceService` and `PosterImageHandler` to find new items, get their metadata, and save them to the database.
*   **`PosterImageHandler.cs`**: Handles the logic for creating the relative URL for the internal Image Proxy service.

### 2.4. Image Proxy Service

*   **`ImageProxyController.cs`**
    *   **Purpose:** To provide a secure, self-hosted way to serve Jellyfin images to unauthenticated clients (e.g., email clients).
    *   **Endpoint:** `GET /Paperboy/Image`
    *   **Parameters:** `id` (string, required) - The `ItemID` of the image to be served.
    *   **Logic:**
        1.  Receives a request with an `ItemID`.
        2.  Uses the `IItemImageResolver` service to get the path to the primary image for that item.
        3.  Reads the image file from disk and streams it back to the client with the appropriate `Content-Type` header.
    *   **Security:** This endpoint is public and does not require authentication. It only exposes images via their non-guessable `ItemID` (a GUID), which prevents casual browsing of the user's library.

*   **`IItemImageResolver.cs` / `ItemImageResolver.cs`**
    *   **Purpose:** To abstract the logic of retrieving an image path from a Jellyfin `BaseItem`. This decouples the `ImageProxyController` from the Jellyfin `ILibraryManager` and improves testability.
    *   **`GetPrimaryImagePath(Guid itemId)`**: Returns the path to the primary image for a given `ItemID`, or `null` if not found.

---

## 3. Dependency Injection

To facilitate unit testing and improve modularity, the project has been refactored to use constructor-based dependency injection.
- High-level classes (e.g., `ScanLibraryTask`, `Smtp`) are responsible for creating instances of the services and their dependencies (`Logger`, `SQLiteDatabase`).
- These instances are then "threaded" down through the constructors of the classes that need them.
- This approach removes the reliance on the static `Plugin.Instance` singleton, allowing services to be tested in isolation with mocked dependencies.

---

## 4. Custom Exception Handling

A set of custom exception classes has been introduced to provide more specific and meaningful error handling. All custom exceptions inherit from a base `PaperboyPluginException`.

*   **`DatabaseException`**: Thrown by the persistence services when a database operation fails. It wraps the underlying `SQLiteException`.
*   **`ScraperException`**: Thrown by the `Scraper` when it encounters an issue parsing a media item (e.g., a TV episode without a parent series).

The orchestrator classes (`Scraper`, `Smtp`) now have specific `catch` blocks for these exceptions, allowing them to log errors more accurately and handle them appropriately.

---

## 5. Ongoing Maintenance
All development tasks must follow the [Task Execution Checklist](./TASK_CHECKLIST.md) to ensure consistency, quality, and security.
