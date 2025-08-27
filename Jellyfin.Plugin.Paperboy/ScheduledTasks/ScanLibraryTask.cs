#pragma warning disable CS1591

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Scripts.SCRAPER;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Globalization;
using MediaBrowser.Model.Tasks;

namespace Jellyfin.Plugin.Paperboy.ScheduledTasks
{
    /// <summary>
    /// Class RefreshMediaLibraryTask.
    /// </summary>
    public class ScanLibraryTask : IScheduledTask
    {
        private readonly ILibraryManager _libraryManager;

        public ScanLibraryTask(ILibraryManager libraryManager)
        {
            _libraryManager = libraryManager;
        }

        /// <inheritdoc />
        public string Name => "Filesystem Scraper";

        /// <inheritdoc />
        public string Description => "Gather info on recently added media and store it for Paperboy";

        /// <inheritdoc />
        public string Category => "Paperboy";

        /// <inheritdoc />
        public string Key => "EmailPaperboy";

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
        public Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress.Report(0);

            var plugin = Plugin.Instance;
            if (plugin == null)
            {
                // This should not happen, but we need to guard against it.
                // A logger isn't available here if the plugin instance is null.
                return Task.CompletedTask;
            }

            var config = plugin.Configuration;
            var logger = plugin.Logger;
            var db = new Jellyfin.Plugin.Paperboy.Shared.DATA.SQLiteDatabase(config, logger);
            var persistenceService = new Jellyfin.Plugin.Paperboy.Services.Persistence.DataPersistenceService(db, logger);

            Scraper myScraper = new Scraper(_libraryManager, progress, config, persistenceService, logger, cancellationToken);
            return myScraper.GetSeriesData();
        }
    }
}