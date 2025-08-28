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
        public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress.Report(0);

            var config = Plugin.Instance.Configuration;
            var logger = Plugin.Instance.Logger;
            var db = new Jellyfin.Plugin.Paperboy.Shared.DATA.SQLiteDatabase(config, logger);
            var persistenceService = new Jellyfin.Plugin.Paperboy.Services.Persistence.DataPersistenceService(db, logger);

            var scraper = new Scraper(_libraryManager, progress, cancellationToken, config, persistenceService, logger);

            var newItems = await scraper.ScanForNewItems();

            if (newItems.Count > 0)
            {
                logger.Info("Found new items, proceeding to generate and send email.");
                var htmlService = new HtmlService(config, logger);
                var emailBody = htmlService.BuildNewsletterHtml(newItems);

                var smtp = new Smtp(config, logger);
                await smtp.SendMail(emailBody);
                logger.Info("Email sent successfully.");
            }
            else
            {
                logger.Info("No new items found. No email will be sent.");
            }

            progress.Report(100);
        }
    }
}