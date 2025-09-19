using System.Threading.Tasks;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    /// <summary>
    /// An interface for a service that sends emails.
    /// </summary>
    public interface ISmtp
    {
        /// <summary>
        /// Sends an email with the specified HTML body.
        /// </summary>
        /// <param name="htmlBody">The HTML body of the email.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task SendMail(string htmlBody);

        /// <summary>
        /// Sends a test email.
        /// </summary>
        /// <param name="imageUrl">An optional image URL to include in the test email body.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task SendTestMail(string? imageUrl);
    }
}
