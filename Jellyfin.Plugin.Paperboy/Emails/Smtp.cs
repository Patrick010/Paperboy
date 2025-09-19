#pragma warning disable 1591
using System;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    public class Smtp : ISmtp
    {
        private readonly ILogger<Smtp> _logger;
        private readonly PluginConfiguration _config;

        public Smtp(ILogger<Smtp> logger, PluginConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        public async Task SendTestMail(string? imageUrl)
        {
            _logger.LogDebug("Sending out test mail!");
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(string.Empty, _config.FromAddr));

            foreach (string email in _config.ToAddr.Split(','))
            {
                message.Bcc.Add(new MailboxAddress(string.Empty, email.Trim()));
            }

            message.Subject = "Jellyfin Paperboy - Test";

            if (!string.IsNullOrEmpty(imageUrl))
            {
                message.Body = new TextPart("html")
                {
                    Text = $"<h1>Success!</h1><p>You have properly configured your email notification settings.</p><p>Here is an image from your library to test the Image Proxy:</p><img src=\"{imageUrl}\" />"
                };
            }
            else
            {
                message.Body = new TextPart("plain")
                {
                    Text = "Success! You have properly configured your email notification settings. (No recent items found to test image proxy)."
                };
            }

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(_config.SMTPServer, _config.SMTPPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_config.SMTPUser, _config.SMTPPass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }

        public async Task SendMail(string htmlBody)
        {
            try
            {
                _logger.LogDebug("Sending out mail!");

                string currDate = DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                var finalBody = htmlBody.Replace("{Date}", currDate, StringComparison.Ordinal);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(string.Empty, _config.FromAddr));

                foreach (string email in _config.ToAddr.Split(','))
                {
                    message.Bcc.Add(new MailboxAddress(string.Empty, email.Trim()));
                }

                message.Subject = _config.Subject;
                message.Body = new TextPart("html")
                {
                    Text = finalBody
                };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_config.SMTPServer, _config.SMTPPort, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(_config.SMTPUser, _config.SMTPPass);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An unexpected error has occured while sending email");
                throw; // Re-throw to allow the caller (ScanLibraryTask) to know it failed.
            }
        }
    }
}
