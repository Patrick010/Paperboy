using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Services;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.Dtos;
using MediaBrowser.Common.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Controllers
{
    /// <summary>
    /// The Paperboy plugin controller.
    /// </summary>
    [ApiController]
    [Route("Paperboy/Configuration")]
    public class ConfigController : ControllerBase
    {
        private readonly IPaperboyService _paperboyService;
        private readonly ILogger<ConfigController> _logger;
        private readonly DataPersistenceService _persistenceService;
        private readonly Smtp _smtp;
        private readonly IConfigurationManager _configManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigController"/> class.
        /// </summary>
        /// <param name="paperboyService">Instance of the <see cref="IPaperboyService"/> interface.</param>
        /// <param name="logger">Instance of the <see cref="ILogger"/> interface.</param>
        /// <param name="persistenceService">Instance of the <see cref="DataPersistenceService"/> interface.</param>
        /// <param name="smtp">Instance of the <see cref="Smtp"/> interface.</param>
        /// <param name="configManager">Instance of the <see cref="IConfigurationManager"/> interface.</param>
        public ConfigController(IPaperboyService paperboyService, ILogger<ConfigController> logger, DataPersistenceService persistenceService, Smtp smtp, IConfigurationManager configManager)
        {
            _paperboyService = paperboyService;
            _logger = logger;
            _persistenceService = persistenceService;
            _smtp = smtp;
            _configManager = configManager;
        }

        /// <summary>
        /// Saves the configuration.
        /// </summary>
        /// <param name="config">The configuration.</param>
        /// <returns>An <see cref="ActionResult"/>.</returns>
        [HttpPost("Save")]
        public ActionResult SaveConfig([FromBody] PluginConfiguration config)
        {
            _configManager.SaveConfiguration(Plugin.Instance.Id.ToString("N"), config);
            _logger.LogInformation("Paperboy saved configuration: {@Config}", config);
            return Ok();
        }

        /// <summary>
        /// Gets the libraries.
        /// </summary>
        /// <returns>An <see cref="ActionResult"/> containing the libraries.</returns>
        [HttpGet("Libraries")]
        public ActionResult<IEnumerable<LibraryDto>> GetLibraries()
        {
            return Ok(_paperboyService.GetLibraries());
        }

        /// <summary>
        /// Marks all items in the library as seen.
        /// </summary>
        /// <returns>A <see cref="Task{TResult}"/> representing the asynchronous operation.</returns>
        [HttpPost("CatchUp")]
        public async Task<ActionResult> CatchUp()
        {
            var result = await _paperboyService.CatchUp();
            return Ok(result);
        }

        /// <summary>
        /// Sends a test email.
        /// </summary>
        /// <returns>A <see cref="Task{TResult}"/> representing the asynchronous operation.</returns>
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

        /// <summary>
        /// Resets the database.
        /// </summary>
        /// <returns>A <see cref="OkResult"/>.</returns>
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

        /// <summary>
        /// Generates 10 random items and adds them to the pending newsletter.
        /// </summary>
        /// <returns>A <see cref="Task{TResult}"/> representing the asynchronous operation.</returns>
        [HttpPost("Random10")]
        public async Task<IActionResult> GenerateRandom10()
        {
            try
            {
                await _paperboyService.GenerateRandom10();
                return Ok("10 random items added to the pending newsletter.");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An unexpected error occurred while generating random items");
                return StatusCode(500, "Failed to generate random items.");
            }
        }
    }
}
