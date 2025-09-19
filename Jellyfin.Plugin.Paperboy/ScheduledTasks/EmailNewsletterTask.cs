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
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.ScheduledTasks
{
    /// <summary>
    /// Class RefreshMediaLibraryTask.
    /// </summary>
    public class EmailNewsletterTask : IScheduledTask
    {
        private readonly DataPersistenceService _persistenceService;
        private readonly IHtmlService _htmlService;
        private readonly ISmtp _smtp;
        private readonly ILogger<EmailNewsletterTask> _logger;

        public EmailNewsletterTask(DataPersistenceService persistenceService, IHtmlService htmlService, ISmtp smtp, ILogger<EmailNewsletterTask> logger)
        {
            _persistenceService = persistenceService;
            _htmlService = htmlService;
            _smtp = smtp;
            _logger = logger;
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

            try
            {
                _persistenceService.OpenConnection();
                var newItems = _persistenceService.GetPendingNewsletterItems();

                if (newItems.Any())
                {
                    _logger.LogInformation("Found {Count} new items to email.", newItems.Count);
                    var emailBody = _htmlService.BuildNewsletterHtml(newItems);

                    await _smtp.SendMail(emailBody);

                    _logger.LogInformation("Email sent successfully. Clearing pending items.");
                    _persistenceService.ClearPendingNewsletter();
                }
                else
                {
                    _logger.LogInformation("No new items found in pending newsletter. No email will be sent.");
                }
            }
            finally
            {
                _persistenceService.CloseConnection();
            }

            progress.Report(100);
        }
    }
}