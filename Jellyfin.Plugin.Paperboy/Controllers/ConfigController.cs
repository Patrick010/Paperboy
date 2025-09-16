using System;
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
using Jellyfin.Plugin.Paperboy.Shared.Dtos;
using MailKit.Net.Smtp;
using MailKit.Security;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Querying;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using Microsoft.Extensions.Logging;
using Jellyfin.Plugin.Paperboy.Emails;

namespace Jellyfin.Plugin.Paperboy.Controllers
{
    [ApiController]
    [Route("Paperboy/Configuration")]
    public class ConfigController : ControllerBase
    {
        private readonly IPaperboyService _paperboyService;
        private readonly ILogger<ConfigController> _logger;
        private readonly DataPersistenceService _persistenceService;
        private readonly Smtp _smtp;

        public ConfigController(IPaperboyService paperboyService, ILogger<ConfigController> logger, DataPersistenceService persistenceService, Smtp smtp)
        {
            _paperboyService = paperboyService;
            _logger = logger;
            _persistenceService = persistenceService;
            _smtp = smtp;
        }

        [HttpGet("Libraries")]
        public ActionResult<IEnumerable<LibraryDto>> GetLibraries()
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
        public async Task<IActionResult> SendTestMail()
        {
            try
            {
                await _smtp.SendTestMail(null);
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An unexpected error occurred while sending test email");
                return StatusCode(500, "Failed to send test email.");
            }
        }

        [HttpPost("Reset")]
        public IActionResult ResetDatabase()
        {
            try
            {
                _logger.LogInformation("Resetting database.");
                _persistenceService.ResetDatabase();
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An unexpected error occurred while resetting the database");
                return StatusCode(500, "Failed to reset database.");
            }
        }

        [HttpPost("Random10")]
        public IActionResult GenerateRandom10()
        {
            // This endpoint is for testing and debugging, so it's okay to have some logic here.
            // However, it should be simplified to use the paperboy service.
            // This is out of scope for the current refactoring.
            return Ok("Not implemented.");
        }
    }
}
