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
using MediaBrowser.Common.Extensions;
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
        private readonly PosterImageHandler _imageHandler;
        private readonly ILogger<Scraper> _scraperLogger;
        private readonly IConfigurationManager _configManager;
        private PluginConfiguration? _config;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperboyService"/> class.
        /// </summary>
        /// <param name="libraryManager">The library manager.</param>
        /// <param name="persistenceService">The persistence service.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="imageHandler">The image handler.</param>
        /// <param name="scraperLogger">The scraper logger.</param>
        /// <param name="configManager">The configuration manager.</param>
        public PaperboyService(
            ILibraryManager libraryManager,
            DataPersistenceService persistenceService,
            ILogger<PaperboyService> logger,
            PosterImageHandler imageHandler,
            ILogger<Scraper> scraperLogger,
            IConfigurationManager configManager)
        {
            _libraryManager = libraryManager;
            _persistenceService = persistenceService;
            _logger = logger;
            _imageHandler = imageHandler;
            _scraperLogger = scraperLogger;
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
            var scraper = new Scraper(_libraryManager, _persistenceService, _imageHandler, _scraperLogger, _configManager);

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
                    var fileObj = scraper.ParseItem(item);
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
