#pragma warning disable 1591
using System;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using System.Threading.Tasks;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    public class Smtp
    {
        private readonly PluginConfiguration _config;
        private readonly Logger _logger;

        public Smtp(PluginConfiguration config, Logger logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendMail(string htmlBody)
        {
            try
            {
                _logger.Debug("Sending out mail!");

                string currDate = DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                var finalBody = htmlBody.Replace("{Date}", currDate, StringComparison.Ordinal);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("", _config.FromAddr));

                foreach (string email in _config.ToAddr.Split(','))
                {
                    message.Bcc.Add(new MailboxAddress("", email.Trim()));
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
                _logger.Error($"An unexpected error has occured while sending email: {e}");
                throw; // Re-throw to allow the caller (ScanLibraryTask) to know it failed.
            }
        }
    }
}
