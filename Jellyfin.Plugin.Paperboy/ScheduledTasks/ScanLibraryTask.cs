#pragma warning disable CS1591

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Scripts.SCRAPER;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Globalization;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;
using MediaBrowser.Common.Configuration;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Scripts.SCRAPER;

namespace Jellyfin.Plugin.Paperboy.ScheduledTasks
{
    /// <summary>
    /// Class RefreshMediaLibraryTask.
    /// </summary>
    public class ScanLibraryTask : IScheduledTask
    {
        private readonly ILibraryManager _libraryManager;
        private readonly DataPersistenceService _persistenceService;
        private readonly PosterImageHandler _imageHandler;
        private readonly ILogger<Scraper> _scraperLogger;
        private readonly IConfigurationManager _configManager;
        private readonly ILogger<ScanLibraryTask> _logger;

        public ScanLibraryTask(ILibraryManager libraryManager, DataPersistenceService persistenceService, PosterImageHandler imageHandler, ILogger<Scraper> scraperLogger, IConfigurationManager configManager, ILogger<ScanLibraryTask> logger)
        {
            _libraryManager = libraryManager;
            _persistenceService = persistenceService;
            _imageHandler = imageHandler;
            _scraperLogger = scraperLogger;
            _configManager = configManager;
            _logger = logger;
        }

        /// <inheritdoc />
        public string Name => "Filesystem Scraper";

        /// <inheritdoc />
        public string Description => "Gather info on recently added media and store it for Paperboy";

        /// <inheritdoc />
        public string Category => "Paperboy";

        /// <inheritdoc />
        public string Key => "ScanPaperboyLibrary";

        /// <summary>
        /// Creates the triggers that define when the task will run.
        /// </summary>
        /// <returns>IEnumerable{BaseTaskTrigger}.</returns>
        public IEnumerable<TaskTriggerInfo> GetDefaultTriggers()
        {
            yield return new TaskTriggerInfo
            {
                Type = TaskTriggerInfo.TriggerInterval,
                IntervalTicks = TimeSpan.FromHours(1).Ticks
            };
        }

        /// <inheritdoc />
        public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress.Report(0);

            var scraper = new Scraper(_libraryManager, _persistenceService, _imageHandler, _scraperLogger, _configManager);

            await scraper.ScanForNewItems(progress, cancellationToken);

            _logger.LogInformation("Filesystem scan complete.");
            progress.Report(100);
        }
    }
}