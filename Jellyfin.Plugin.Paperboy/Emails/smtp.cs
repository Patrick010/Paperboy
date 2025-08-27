#pragma warning disable 1591
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MailKit.Net.Smtp;
using MailKit.Security;
using MediaBrowser.Common.Api;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Querying;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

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
    private readonly ILibraryManager _libraryManager;
    private readonly PosterImageHandler _imageHandler;
    private readonly DataPersistenceService _persistenceService;

    public Smtp(ILibraryManager libraryManager)
    {
        _config = Plugin.Instance!.Configuration;
        _logger = new Logger(_config);
        var db = new Jellyfin.Plugin.Paperboy.Shared.DATA.SQLiteDatabase(_config, _logger);
        var jsonHelper = new Jellyfin.Plugin.Paperboy.Scripts.ENTITIES.JsonFileObj();
        _persistenceService = new DataPersistenceService(db, _logger);
        _newsletterDataService = new NewsletterDataService(db, _logger, jsonHelper);
        _htmlService = new HtmlService(_newsletterDataService, _config, _logger);
        _libraryManager = libraryManager;
        _imageHandler = new PosterImageHandler(_config, _logger);
    }

    [HttpPost("SendTestMail")]
    public void SendTestMail()
    {
        try
        {
            _logger.Debug("Sending out test mail!");
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(string.Empty, _config.FromAddr));

            foreach (string email in _config.ToAddr.Split(','))
            {
                message.Bcc.Add(new MailboxAddress(string.Empty, email.Trim()));
            }

            message.Subject = "Jellyfin Paperboy - Test";

            var mostRecentItem = _libraryManager.GetItemList(new InternalItemsQuery
            {
                OrderBy = new[] { (ItemSortBy.DateCreated, SortOrder.Descending) },
                Limit = 1,
                Recursive = true,
                IncludeItemTypes = new[] { BaseItemKind.Movie, BaseItemKind.Episode }
            }).FirstOrDefault();

            if (mostRecentItem != null && !string.IsNullOrEmpty(mostRecentItem.PrimaryImagePath))
            {
                var item = new JsonFileObj
                {
                    ItemID = mostRecentItem.Id.ToString("N"),
                    PosterPath = mostRecentItem.PrimaryImagePath
                };
                var imageUrl = _imageHandler.FetchImagePoster(item);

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
                client.Connect(_config.SMTPServer, _config.SMTPPort, SecureSocketOptions.StartTls);
                client.Authenticate(_config.SMTPUser, _config.SMTPPass);
                client.Send(message);
                client.Disconnect(true);
            }
        }
        catch (Exception e)
        {
            _logger.Error($"An unexpected error occurred while sending test email: {e}");
        }
    }

    [HttpPost("ResetDatabase")]
    public void ResetDatabase()
    {
        try
        {
            _logger.Info("Resetting database.");
            _persistenceService.ResetDatabase();
        }
        catch (Exception e)
        {
            _logger.Error($"An unexpected error occurred while resetting the database: {e}");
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

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(string.Empty, _config.FromAddr));

                foreach (string email in _config.ToAddr.Split(','))
                {
                    message.Bcc.Add(new MailboxAddress(string.Empty, email.Trim()));
                }

                message.Subject = _config.Subject;
                message.Body = new TextPart("html")
                {
                    Text = Regex.Replace(finalBody, "{[A-za-z]*}", " ") // Final cleanup
                };

                using (var client = new SmtpClient())
                {
                    client.Connect(_config.SMTPServer, _config.SMTPPort, SecureSocketOptions.StartTls);
                    client.Authenticate(_config.SMTPUser, _config.SMTPPass);
                    client.Send(message);
                    client.Disconnect(true);
                }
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
        catch (Exception e)
        {
            _logger.Error($"An unexpected error has occured: {e}");
        }
    }
}
