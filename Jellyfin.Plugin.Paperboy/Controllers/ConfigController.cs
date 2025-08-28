using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Querying;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MediaBrowser.Model.Entities;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;

namespace Jellyfin.Plugin.Paperboy.Controllers
{
    [ApiController]
    [Route("Paperboy/Configuration")]
    public class ConfigController : ControllerBase
    {
        private readonly ILibraryManager _libraryManager;
        private readonly Plugin _plugin;
        private readonly DataPersistenceService _persistenceService;

        public ConfigController(ILibraryManager libraryManager, Plugin plugin, DataPersistenceService persistenceService)
        {
            _libraryManager = libraryManager;
            _plugin = plugin;
            _persistenceService = persistenceService;
        }

        [HttpGet("Libraries")]
        public ActionResult<IEnumerable<object>> GetLibraries()
        {
            var libraries = _libraryManager.GetVirtualFolders().Select(f => new { Name = f.Name, Id = f.ItemId });
            return Ok(libraries);
        }

        [HttpPost("CatchUp")]
        public ActionResult CatchUp()
        {
            var config = _plugin.Configuration;
            var selectedLibraries = config.MonitoredLibraryIds;

            if (selectedLibraries == null || !selectedLibraries.Any())
            {
                return BadRequest("No libraries are configured for monitoring.");
            }

            var query = new InternalItemsQuery
            {
                IncludeItemTypes = new[] { BaseItemKind.Movie, BaseItemKind.Episode },
                Recursive = true,
                AncestorIds = selectedLibraries.Select(id => Guid.Parse(id)).ToArray()
            };

            var items = _libraryManager.GetItemList(query);

            foreach (var item in items)
            {
                var paperboyItem = new JsonFileObj
                {
                    ItemID = item.Id.ToString("N"),
                    Title = item.Name,
                    Filename = item.Path,
                    PremiereYear = item.ProductionYear?.ToString(CultureInfo.InvariantCulture),
                    Type = item.GetType().Name
                };
                _persistenceService.SaveItem(paperboyItem);
            }

            return Ok($"{items.Count()} items have been marked as 'seen'.");
        }
    }
}
