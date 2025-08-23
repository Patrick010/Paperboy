# Logging System Design

**Status:** Implemented (Basic)
**Date:** 2025-08-23

## 1. Purpose
This document outlines the architecture for the logging system in the JellyNews Plugin. The current goal is to provide a simple, file-based logging mechanism for debugging and monitoring.

## 2. Core Architecture: Simple File Logger

The system is built around a `Logger` class that is instantiated wherever logging is needed.

- **`Logger.cs`:** A class responsible for writing log messages to a file.
- **Log Format:** Simple, human-readable text format with a timestamp and log level prefix (e.g., `[JNP]: [2025-08-23] :: [HH:mm:ss] - [INFO] Message`).
- **Output:** A log file named with the current date (e.g., `2025-08-23_JellyNews.log`) is created in the Jellyfin log directory.

## 3. Future Enhancements

The current logging system is very basic. A future enhancement could be to refactor it into a more robust, centralized service as described below.

### Pluggable Handler Architecture
- **`LoggingService`:** A potential future singleton service that would receive all log messages and dispatch them to registered "handlers."
- **Handlers:** Could include a `ConsoleHandler`, a `JsonAuditHandler` for structured audit logs, and a `DatabaseJobHandler` for tracking the status of long-running tasks like scanning.

### Pluggable Handler Interface
- A `BaseLogHandler` abstract class could define the interface for all handlers, allowing for easy extensibility.

## 4. Integration Points
- **Current:** The `Logger` class is instantiated directly in the constructors of classes that need it (e.g., `Scraper`, `Smtp`).
- **Future:** A `LoggingService` could be instantiated in `Plugin.cs` and made available via dependency injection.
