# Handover Brief: Paperboy Plugin

**Date:** 2025-09-16
**From:** Jules
**Status:** The project is currently **unstable** and undergoing a major refactoring. The previous handover document was found to be inaccurate.

## Project Summary

The Paperboy plugin is a Jellyfin add-on that scans media libraries for new content, generates a customizable HTML newsletter of those new items, and emails it to a list of recipients. It provides a way for users to keep up-to-date with their media server.

Handover: Fixing DI Regression in Paperboy Plugin

1. Context: Where We Are

I have just committed a major refactoring ('Refactor plugin to improve stability and security') that addresses critical security and maintainability issues in the Paperboy plugin. This was a necessary but extensive change that included:

    Remediating a critical SQL injection vulnerability by replacing the database layer with one using parameterized queries (Microsoft.Data.Sqlite).
    Introducing Dependency Injection (DI) across the plugin to decouple components and improve testability.
    Fixing a scheduled task collision.
    Replacing the custom logger with the standard ILogger<T>.

The code now builds correctly, and all previous unit tests pass. However, this refactoring has introduced a new, critical runtime bug.

2. The Problem: Runtime Crash on Activation

Although the build is clean, the plugin now crashes when Jellyfin tries to activate it (e.g., when a scheduled task runs).

Error Log: You will see this exception in the Jellyfin logs:

System.InvalidOperationException: Unable to resolve service for type 'Jellyfin.Plugin.Paperboy.Configuration.PluginConfiguration' while attempting to activate 'Jellyfin.Plugin.Paperboy.Shared.Database.SQLiteDatabase'.

Root Cause: The error occurs because my DI refactoring incorrectly assumes that the plugin's PluginConfiguration object can be directly injected into service constructors. Jellyfin's DI framework does not automatically register your specific configuration class in the container. Therefore, when a service like SQLiteDatabase asks for PluginConfiguration in its constructor, the DI resolver fails, causing the crash.

3. Your Task: Implement the Correct Configuration Pattern

Here’s everything you need to properly build and maintain the Paperboy Jellyfin plugin without running into dependency chaos. This guide is self-contained: you don’t need the full Jellyfin source, just the preloaded DLLs.

    Project Layout

Paperboy/ ├── lib/ # Preloaded Jellyfin framework DLLs │ ├── MediaBrowser.Controller.dll │ ├── MediaBrowser.Model.dll │ ├── MediaBrowser.Common.dll │ └── Emby.Server.Implementations.dll (optional) ├── src/ # Plugin source │ ├── Paperboy.csproj │ ├── Configuration/ │ ├── Controllers/ │ ├── ScheduledTasks/ │ └── Services/ └── tests/ # Unit tests └── Paperboy.Tests.csproj

The lib/ folder is your SDK. You don’t need Jellyfin’s entire source or tarballs. 2. Project File (Paperboy.csproj)

In src/Paperboy.csproj, reference the DLLs directly:

    Dependency Injection (Official Pattern)

    Do not register PluginConfiguration in DI.

    Always inject IConfigurationManager and fetch config at runtime.

Example:

using MediaBrowser.Controller.Configuration; using Microsoft.Extensions.Logging; using Jellyfin.Plugin.Paperboy.Configuration;

public class SQLiteDatabase { private readonly IConfigurationManager _configManager; private readonly ILogger

public SQLiteDatabase(IConfigurationManager configManager, ILogger<SQLiteDatabase> logger)
{
    _configManager = configManager;
    _logger = logger;
}

private PluginConfiguration GetConfig()
{
    return _config ??= _configManager.GetConfiguration<PluginConfiguration>(Plugin.Instance.Id.ToString("N"));
}

}

This is the official Jellyfin way. 4. Building

From the plugin root:

dotnet build src/Paperboy.csproj -c Release dotnet build tests/Paperboy.Tests.csproj -c Release

Output DLL:

src/bin/Release/net8.0/Jellyfin.Plugin.Paperboy.dll

Step 5. Build and Verify Tests

Depending on your environment, you have two options for handling tests:

Option A: Sandbox / Limited Environment

If your environment does not allow test execution (e.g. runners fail, missing runtime support), just make sure the test project builds:

dotnet build tests/Paperboy.Tests.csproj -c Release

This confirms all test code compiles cleanly against the plugin and Jellyfin DLLs, but does not run the tests. Option B: Full Development Environment (Preferred)

If you’re working locally with no sandbox limitations, run the full test suite:

dotnet test tests/Paperboy.Tests.csproj

This compiles and executes all tests, giving you real pass/fail results.

👉 Recommendation: Jules should default to Option B on his dev machine. The dotnet build path is just a fallback for restricted CI/CD or sandbox setups.
