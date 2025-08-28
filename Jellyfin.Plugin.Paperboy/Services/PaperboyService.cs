using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Paperboy.Controllers;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Querying;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using Jellyfin.Plugin.Paperboy.Shared.DATA;

namespace Jellyfin.Plugin.Paperboy.Services
{
    public class PaperboyService : IPaperboyService
    {
        private readonly ILibraryManager _libraryManager;

        public PaperboyService(ILibraryManager libraryManager)
        {
            _libraryManager = libraryManager;
        }

        public IEnumerable<object> GetLibraries()
        {
            var libraries = _libraryManager.GetVirtualFolders().Select(f => new { Name = f.Name, Id = f.ItemId });
            return libraries;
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
                persistenceService.SaveItem(paperboyItem, "ArchivePaperboyData");
            }

            return Task.FromResult($"{items.Count()} items have been marked as 'seen'.");
        }
    }
}
