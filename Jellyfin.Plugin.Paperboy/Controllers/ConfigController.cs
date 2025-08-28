using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Services;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using MailKit.Net.Smtp;
using MailKit.Security;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Querying;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

namespace Jellyfin.Plugin.Paperboy.Controllers
{
    [ApiController]
    [Route("Paperboy/Configuration")]
    public class ConfigController : ControllerBase
    {
        private readonly IPaperboyService _paperboyService;
        private readonly ILibraryManager _libraryManager;
        private readonly PluginConfiguration _config;
        private readonly Logger _logger;

        public ConfigController(IPaperboyService paperboyService, ILibraryManager libraryManager)
        {
            _paperboyService = paperboyService;
            _libraryManager = libraryManager;
            _config = Plugin.Instance!.Configuration;
            _logger = new Logger(_config);
        }

        [HttpGet("Libraries")]
        public ActionResult<IEnumerable<object>> GetLibraries()
        {
            return Ok(_paperboyService.GetLibraries());
        }

        [HttpPost("CatchUp")]
        public async Task<ActionResult> CatchUp()
        {
            var result = await _paperboyService.CatchUp();
            return Ok(result);
        }

        [HttpPost("Test")]
        public IActionResult SendTestMail()
        {
            var imageHandler = new PosterImageHandler(_config, _logger);

            try
            {
                _logger.Debug("Sending out test mail!");
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("", _config.FromAddr));

                foreach (string email in _config.ToAddr.Split(','))
                {
                    message.Bcc.Add(new MailboxAddress("", email.Trim()));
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
                    var imageUrl = imageHandler.FetchImagePoster(item);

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
                 return Ok();
            }
            catch (System.Exception e)
            {
                _logger.Error($"An unexpected error occurred while sending test email: {e}");
                return StatusCode(500, "Failed to send test email.");
            }
        }

        [HttpPost("Reset")]
        public IActionResult ResetDatabase()
        {
            try
            {
                _logger.Info("Resetting database.");
                var db = new SQLiteDatabase(_config, _logger);
                var persistenceService = new DataPersistenceService(db, _logger);
                persistenceService.ResetDatabase();
                return Ok();
            }
            catch (System.Exception e)
            {
                _logger.Error($"An unexpected error occurred while resetting the database: {e}");
                return StatusCode(500, "Failed to reset database.");
            }
        }
    }
}
