#pragma warning disable 1591
using System;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MediaBrowser.Common.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Paperboy.Emails.EMAIL;

/// <summary>
/// API controller for sending emails.
/// </summary>
[Authorize(Policy = Policies.RequiresElevation)]
[ApiController]
[Route("Smtp")]
public class Smtp : ControllerBase
{
    private readonly PluginConfiguration _config;
    private readonly Logger _logger;
    private readonly NewsletterDataService _newsletterDataService;
    private readonly HtmlService _htmlService;


    public Smtp()
    {
        _config = Plugin.Instance!.Configuration;
        _logger = new Logger(_config);
        var db = new Jellyfin.Plugin.Paperboy.Shared.DATA.SQLiteDatabase(_config, _logger);
        var jsonHelper = new Jellyfin.Plugin.Paperboy.Scripts.ENTITIES.JsonFileObj();
        _newsletterDataService = new NewsletterDataService(db, _logger, jsonHelper);
        _htmlService = new HtmlService(_newsletterDataService, _config, _logger);
    }

    [HttpPost("SendTestMail")]
    public void SendTestMail()
    {
        try
        {
            _logger.Debug("Sending out test mail!");
            var mail = new MailMessage
            {
                From = new MailAddress(_config.FromAddr),
                Subject = "Jellyfin Paperboy - Test",
                Body = "Success! You have properly configured your email notification settings",
                IsBodyHtml = false
            };

            foreach (string email in _config.ToAddr.Split(','))
            {
                mail.Bcc.Add(email.Trim());
            }

            using var smtp = new SmtpClient(_config.SMTPServer, _config.SMTPPort)
            {
                Credentials = new NetworkCredential(_config.SMTPUser, _config.SMTPPass),
                EnableSsl = true
            };
            smtp.Send(mail);
        }
        catch (SmtpException e)
        {
            _logger.Error($"Failed to send test SMTP email: {e.Message}");
        }
        catch (Exception e)
        {
            _logger.Error($"An unexpected error occurred while sending test email: {e}");
        }
    }

    [HttpPost("SendSmtp")]
    public void SendEmail()
    {
        try
        {
            if (_newsletterDataService.IsReadyToSend())
            {
                _logger.Debug("Sending out mail!");

                string finalBody = _htmlService.BuildNewsletterHtml();

                string currDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                finalBody = finalBody.Replace("{Date}", currDate, StringComparison.Ordinal);

                var mail = new MailMessage
                {
                    From = new MailAddress(_config.FromAddr, _config.FromAddr),
                    Subject = _config.Subject,
                    Body = Regex.Replace(finalBody, "{[A-za-z]*}", " "), // Final cleanup
                    IsBodyHtml = true
                };

                foreach (string email in _config.ToAddr.Split(','))
                {
                    mail.Bcc.Add(email.Trim());
                }

                using var smtp = new SmtpClient(_config.SMTPServer, _config.SMTPPort)
                {
                    Credentials = new NetworkCredential(_config.SMTPUser, _config.SMTPPass),
                    EnableSsl = true
                };
                smtp.Send(mail);
            }
            else
            {
                _logger.Info("There is no Paperboy data.. Have I scanned or sent out a new Paperboy recently?");
            }
        }
        catch (DatabaseException e)
        {
            _logger.Error($"A database error occurred while preparing the newsletter: {e.Message}");
        }
        catch (SmtpException e)
        {
            _logger.Error($"Failed to send SMTP email: {e.Message}");
        }
        catch (Exception e)
        {
            _logger.Error($"An unexpected error has occured: {e}");
        }
    }
}
