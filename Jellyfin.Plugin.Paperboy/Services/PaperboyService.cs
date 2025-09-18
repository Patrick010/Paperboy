using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Scanner;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.Dtos;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Querying;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Services
{
    /// <inheritdoc />
    public class PaperboyService : IPaperboyService
    {
        private readonly ILibraryManager _libraryManager;
        private readonly DataPersistenceService _persistenceService;
        private readonly ILogger<PaperboyService> _logger;
        private readonly Scraper _scraper;
        private readonly Plugin _plugin;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperboyService"/> class.
        /// </summary>
        /// <param name="libraryManager">The library manager.</param>
        /// <param name="persistenceService">The persistence service.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="scraper">The scraper.</param>
        /// <param name="plugin">The plugin instance.</param>
        public PaperboyService(
            ILibraryManager libraryManager,
            DataPersistenceService persistenceService,
            ILogger<PaperboyService> logger,
            Scraper scraper,
            Plugin plugin)
        {
            _libraryManager = libraryManager;
            _persistenceService = persistenceService;
            _logger = logger;
            _scraper = scraper;
            _plugin = plugin;
        }

        private PluginConfiguration GetConfig()
        {
            return _plugin.Configuration;
        }

        /// <inheritdoc />
        public IEnumerable<LibraryDto> GetLibraries()
        {
            return _libraryManager.GetVirtualFolders().Select(f => new LibraryDto
            {
                Name = f.Name,
                Id = f.ItemId.ToString()
            });
        }

        /// <inheritdoc />
        public Task<string> CatchUp()
        {
            var config = GetConfig();
            var selectedLibraries = config.MonitoredLibraryIds;

            if (selectedLibraries == null || !selectedLibraries.Any())
            {
                return Task.FromResult("No libraries are configured for monitoring.");
            }

            var validIds = selectedLibraries.Select(id =>
            {
                if (Guid.TryParse(id, out var guid))
                    return (Guid?)guid;

                _logger.LogWarning("Invalid library id (expected GUID, got '{Id}'). Skipping.", id);
                return null;
            })
            .Where(g => g.HasValue)
            .Select(g => g!.Value)
            .ToArray();

            if (!validIds.Any())
            {
                _logger.LogWarning("CatchUp called but no valid library IDs found.");
                return Task.FromResult("No valid libraries configured for monitoring.");
            }

            var query = new InternalItemsQuery
            {
                IncludeItemTypes = new[] { BaseItemKind.Movie, BaseItemKind.Episode },
                Recursive = true,
                AncestorIds = validIds
            };

            var items = _libraryManager.GetItemList(query);

            try
            {
                _persistenceService.OpenConnection();
                foreach (var item in items)
                {
                    if (item.Path != null)
                    {
                        _persistenceService.MarkItemInHistory(item.Id.ToString("N"), item.Path);
                    }
                }
            }
            finally
            {
                _persistenceService.CloseConnection();
            }

            return Task.FromResult($"{items.Count} items have been marked as 'seen'.");
        }

        /// <inheritdoc />
        public Task GenerateRandom10()
        {
            var config = GetConfig();

            var validIds = config.MonitoredLibraryIds
                .Select(id => Guid.TryParse(id, out var guid) ? (Guid?)guid : null)
                .Where(g => g.HasValue)
                .Select(g => g!.Value)
                .ToArray();

            if (!validIds.Any())
            {
                return Task.CompletedTask;
            }

            var query = new InternalItemsQuery
            {
                IncludeItemTypes = new[] { BaseItemKind.Movie, BaseItemKind.Episode },
                Recursive = true,
                AncestorIds = validIds
            };

            var allItems = _libraryManager.GetItemList(query);

            var random = new Random();
            var randomItems = allItems.OrderBy(x => random.Next()).Take(10).ToList();

            _logger.LogInformation("Adding {Count} random items to pending newsletter.", randomItems.Count);

            _persistenceService.OpenConnection();
            try
            {
                foreach (var item in randomItems)
                {
                    var fileObj = _scraper.ParseItem(item);
                    if(fileObj != null)
                    {
                        _persistenceService.SaveItemToPending(fileObj);
                    }
                }
            }
            finally
            {
                _persistenceService.CloseConnection();
            }

            return Task.CompletedTask;
        }
    }
}
