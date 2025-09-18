#pragma warning disable 1591
using System;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Configuration;
using MailKit.Net.Smtp;
using MailKit.Security;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Extensions;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    public class Smtp
    {
        private readonly ILogger<Smtp> _logger;
        private readonly IConfigurationManager _configManager;
        private PluginConfiguration? _config;

        public Smtp(ILogger<Smtp> logger, IConfigurationManager configManager)
        {
            _logger = logger;
            _configManager = configManager;
        }

        private PluginConfiguration GetConfig()
        {
            if (_config != null)
            {
                return _config;
            }

            try
            {
                _config = _configManager.GetConfiguration<PluginConfiguration>("Paperboy");
            }
            catch (ResourceNotFoundException)
            {
                _logger.LogWarning("Paperboy configuration not found. Using default configuration.");
                _config = new PluginConfiguration();
            }

            return _config ??= new PluginConfiguration();
        }

        public async Task SendTestMail(string? imageUrl)
        {
            var config = GetConfig();
            _logger.LogDebug("Sending out test mail!");
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(string.Empty, config.FromAddr));

            foreach (string email in config.ToAddr.Split(','))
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
                await client.ConnectAsync(config.SMTPServer, config.SMTPPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(config.SMTPUser, config.SMTPPass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }

        public async Task SendMail(string htmlBody)
        {
            try
            {
                var config = GetConfig();
                _logger.LogDebug("Sending out mail!");

                string currDate = DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                var finalBody = htmlBody.Replace("{Date}", currDate, StringComparison.Ordinal);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(string.Empty, config.FromAddr));

                foreach (string email in config.ToAddr.Split(','))
                {
                    message.Bcc.Add(new MailboxAddress(string.Empty, email.Trim()));
                }

                message.Subject = config.Subject;
                message.Body = new TextPart("html")
                {
                    Text = finalBody
                };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(config.SMTPServer, config.SMTPPort, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(config.SMTPUser, config.SMTPPass);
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
