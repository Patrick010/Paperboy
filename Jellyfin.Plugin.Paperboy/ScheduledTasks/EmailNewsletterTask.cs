#pragma warning disable CS1591

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Emails.EMAIL;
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
        public Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress.Report(0);

            Smtp mySmtp = new Smtp(_libraryManager);
            mySmtp.SendEmail();
            progress.Report(100);
            return Task.CompletedTask;
        }
    }
}