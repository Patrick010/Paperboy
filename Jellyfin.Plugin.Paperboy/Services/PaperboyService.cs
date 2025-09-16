using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using Jellyfin.Plugin.Paperboy.Shared.Dtos;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Querying;
using Microsoft.Extensions.Logging;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Scripts.SCRAPER;

namespace Jellyfin.Plugin.Paperboy.Services
{
    public class PaperboyService : IPaperboyService
    {
        private readonly ILibraryManager _libraryManager;
        private readonly DataPersistenceService _persistenceService;
        private readonly ILogger<PaperboyService> _logger;
        private readonly PosterImageHandler _imageHandler;
        private readonly ILogger<Scraper> _scraperLogger;

        public PaperboyService(ILibraryManager libraryManager, DataPersistenceService persistenceService, ILogger<PaperboyService> logger, PosterImageHandler imageHandler, ILogger<Scraper> scraperLogger)
        {
            _libraryManager = libraryManager;
            _persistenceService = persistenceService;
            _logger = logger;
            _imageHandler = imageHandler;
            _scraperLogger = scraperLogger;
        }

        public IEnumerable<LibraryDto> GetLibraries()
        {
            return _libraryManager.GetVirtualFolders().Select(f => new LibraryDto
            {
                Name = f.Name,
                Id = f.ItemId.ToString()
            });
        }

        public Task<string> CatchUp()
        {
            var config = Plugin.Instance.Configuration;
            var logger = Plugin.Instance.Logger;
            var db = new SQLiteDatabase(config, logger);
            var persistenceService = new DataPersistenceService(db, logger);

            var selectedLibraries = config.MonitoredLibraryIds;

            if (selectedLibraries == null || !selectedLibraries.Any())
            {
                return Task.FromResult("No libraries are configured for monitoring.");
            }

            var validIds = selectedLibraries.Select(id =>
            {
                if (Guid.TryParse(id, out var guid))
                    return (Guid?)guid;

                logger.Warn($"Invalid library id (expected GUID, got '{id}'). Skipping.");
                return null;
            })
            .Where(g => g.HasValue)
            .Select(g => g.Value)
            .ToArray();

            if (!validIds.Any())
            {
                logger.Warn("CatchUp called but no valid library IDs found.");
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
                persistenceService.OpenConnection();
                foreach (var item in items)
                {
                    if (item.Path != null)
                    {
                        persistenceService.MarkItemInHistory(item.Id.ToString("N"), item.Path);
                    }
                }
            }
            finally
            {
                persistenceService.CloseConnection();
            }

            return Task.FromResult($"{items.Count} items have been marked as 'seen'.");
        }

        public Task GenerateRandom10()
        {
            var config = Plugin.Instance.Configuration;
            var scraper = new Scraper(_libraryManager, _persistenceService, _imageHandler, _scraperLogger);

            var validIds = config.MonitoredLibraryIds
                .Select(id => Guid.TryParse(id, out var guid) ? (Guid?)guid : null)
                .Where(g => g.HasValue)
                .Select(g => g.Value)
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
