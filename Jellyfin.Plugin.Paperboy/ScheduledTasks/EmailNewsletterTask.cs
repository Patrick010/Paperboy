#pragma warning disable CS1591

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Globalization;
using MediaBrowser.Model.Tasks;

namespace Jellyfin.Plugin.Paperboy.ScheduledTasks
{
    /// <summary>
    /// Class RefreshMediaLibraryTask.
    /// </summary>
    public class EmailNewsletterTask : IScheduledTask
    {
        private readonly ILibraryManager _libraryManager;

        public EmailNewsletterTask(ILibraryManager libraryManager)
        {
            _libraryManager = libraryManager;
        }

        /// <inheritdoc />
        public string Name => "Email Paperboy";

        /// <inheritdoc />
        public string Description => "Email Paperboy";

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
                IntervalTicks = TimeSpan.FromHours(168).Ticks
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
            var persistenceService = new DataPersistenceService(db, logger);

            try
            {
                persistenceService.OpenConnection();
                var newItems = persistenceService.GetPendingNewsletterItems();

                if (newItems.Any())
                {
                    logger.Info($"Found {newItems.Count} new items to email.");
                    var htmlService = new HtmlService(config, logger);
                    var emailBody = htmlService.BuildNewsletterHtml(newItems);

                    var smtp = new Smtp(config, logger);
                    await smtp.SendMail(emailBody);

                    logger.Info("Email sent successfully. Clearing pending items.");
                    persistenceService.ClearPendingNewsletter();
                }
                else
                {
                    logger.Info("No new items found in pending newsletter. No email will be sent.");
                }
            }
            finally
            {
                persistenceService.CloseConnection();
            }

            progress.Report(100);
        }
    }
}