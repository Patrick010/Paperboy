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

Your task is to fix this crash by refactoring the plugin to use the correct pattern for accessing configuration. This involves removing all direct injections of PluginConfiguration and replacing them with a lazy-loading pattern via the IConfigurationManager.

Here are the detailed steps:

Step 1: Understand the Correct Pattern Instead of injecting the configuration, you must:

    Inject Jellyfin's standard IConfigurationManager into your service's constructor.
    When you need the configuration, resolve it from the manager using the plugin's unique ID.

Step 2: Refactor SQLiteDatabase.cs This is the first service that fails. It's a perfect place to start.

    File: Jellyfin.Plugin.Paperboy/Shared/Database/SQLiteDatabase.cs
    Current (Incorrect) Constructor:

    public SQLiteDatabase(PluginConfiguration config, Logger logger)
    {
        // ...
    }

    Required (Correct) Constructor: Change the constructor to inject IConfigurationManager and ILogger<SQLiteDatabase>.

    using MediaBrowser.Controller.Configuration;
    using Microsoft.Extensions.Logging;

    public class SQLiteDatabase(IConfigurationManager configManager, ILogger<SQLiteDatabase> logger)
    {
        private readonly IConfigurationManager _configManager = configManager;
        private readonly ILogger<SQLiteDatabase> _logger = logger;
        private PluginConfiguration? _config;
        // ...
    }

    Add a Lazy-Loading Method: Add a private method to get the configuration on demand.

    private PluginConfiguration GetConfig()
    {
        return _config ??= _configManager.GetConfiguration<PluginConfiguration>(Plugin.Instance.Id.ToString("N"))
                         ?? new PluginConfiguration(); // Fallback to default
    }

    Update Path Logic: Update methods like CreateConnection to use the new GetConfig() method to determine the database path.

Step 3: Refactor All Other Services Now, apply the same pattern to every other class that incorrectly injects PluginConfiguration. Search the codebase for constructors that take PluginConfiguration as a parameter. The key files you need to change are:

    Jellyfin.Plugin.Paperboy/ScheduledTasks/EmailNewsletterTask.cs
    Jellyfin.Plugin.Paperboy/ScheduledTasks/ScanLibraryTask.cs
    Jellyfin.Plugin.Paperboy/Emails/Smtp.cs
    Jellyfin.Plugin.Paperboy/Scanner/PosterImageHandler.cs
    Jellyfin.Plugin.Paperboy/Controllers/ConfigController.cs

Step 4: Update Unit Tests The DI changes will break existing tests. You must update them to provide a mock IConfigurationManager.

    Example for PosterImageHandlerTests.cs:

    // using Moq;
    // using MediaBrowser.Controller.Configuration;

    private readonly Mock<IConfigurationManager> _mockConfigManager;
    private readonly PluginConfiguration _testConfig;

    public PosterImageHandlerTests()
    {
        _mockConfigManager = new Mock<IConfigurationManager>();
        _testConfig = new PluginConfiguration(); // Your test configuration object

        // Set up the mock to return your test config when requested
        _mockConfigManager.Setup(c => c.GetConfiguration<PluginConfiguration>(It.IsAny<string>()))
                          .Returns(_testConfig);

        // Pass the mock's object to the service's constructor
        _posterImageHandler = new PosterImageHandler(..., _mockConfigManager.Object, ...);
    }

    You must apply this pattern to all tests for the services you refactored in Step 3.

Step 5: Verify Your Fix Once you have completed the refactoring:

    Run the build and test script: ./build_and_test.sh.
    Ensure it compiles successfully and all unit tests pass.
    Deploy the resulting plugin to a Jellyfin instance to confirm the runtime crash is resolved.

By following these steps, you will resolve the final regression from the major refactoring and produce a stable, functional, and secure version of the Paperboy plugin.
