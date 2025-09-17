#pragma warning disable 1591, CA1002, SA1005
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.Entities;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Extensions;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Scanner
{
    public class Scraper
    {
        private readonly ILibraryManager _libManager;
        private readonly DataPersistenceService _persistenceService;
        private readonly PosterImageHandler _imageHandler;
        private readonly ILogger<Scraper> _logger;
        private readonly IConfigurationManager _configManager;
        private PluginConfiguration? _config;

        public Scraper(
            ILibraryManager libraryManager,
            DataPersistenceService persistenceService,
            PosterImageHandler imageHandler,
            ILogger<Scraper> logger,
            IConfigurationManager configManager)
        {
            _logger = logger;
            _libManager = libraryManager;
            _persistenceService = persistenceService;
            _imageHandler = imageHandler;
            _configManager = configManager;
        }

        private PluginConfiguration GetConfig()
        {
            if (_config != null)
                return _config;

            try
            {
                _config = _configManager.GetConfiguration<PluginConfiguration>(Jellyfin.Plugin.Paperboy.Shared.Constants.ConfigurationKey);
            }
            catch (ResourceNotFoundException)
            {
                _logger.LogWarning("Paperboy configuration not found. Using default configuration.");
                _config = new PluginConfiguration();
            }

            return _config ?? new PluginConfiguration();
        }

        public Task ScanForNewItems(IProgress<double> progress, CancellationToken cancelToken)
        {
            var newItemsCount = 0;
            _logger.LogInformation("Starting scan for new items...");
            var config = GetConfig();

            try
            {
                _persistenceService.OpenConnection();

                if (config.MonitoredLibraryIds == null || !config.MonitoredLibraryIds.Any())
                {
                    _logger.LogInformation("No libraries are configured for monitoring.");
                    return Task.CompletedTask;
                }

                var validIds = config.MonitoredLibraryIds.Select(id =>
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
                    _logger.LogWarning("No valid library IDs found. Nothing to scan.");
                    return Task.CompletedTask;
                }

                var query = new InternalItemsQuery
                {
                    IncludeItemTypes = new[] { BaseItemKind.Movie, BaseItemKind.Episode },
                    Recursive = true,
                    AncestorIds = validIds
                };

                var allItems = _libManager.GetItemList(query);
                var totalItems = allItems.Count;
                var processedCount = 0;

                _logger.LogInformation("Found {TotalItems} total items to check.", totalItems);

                foreach (var item in allItems)
                {
                    cancelToken.ThrowIfCancellationRequested();
                    processedCount++;
                    progress.Report((double)processedCount / totalItems * 100);

                    if (item?.Path == null || item.LocationType == LocationType.Virtual)
                    {
                        _logger.LogDebug("Item has no physical path, skipping.");
                        continue;
                    }

                    if (_persistenceService.IsItemInHistory(item.Path))
                    {
                        _logger.LogDebug("'{Path}' has already been processed, skipping.", item.Path);
                        continue;
                    }

                    // This is a new item
                    _logger.LogInformation("Found new item: '{Path}'", item.Path);
                    try
                    {
                        var fileObj = ParseItem(item);
                        if (fileObj != null)
                        {
                            _persistenceService.MarkItemInHistory(item.Id.ToString("N"), item.Path);
                            _persistenceService.SaveItemToPending(fileObj);
                            newItemsCount++;
                            _logger.LogDebug("Successfully processed and marked '{Path}' as scanned.", item.Path);
                        }
                    }
                    catch (ScraperException e)
                    {
                        _logger.LogWarning("Skipping item due to scraping error: {Message}", e.Message);
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, "An unexpected error occurred while processing new item '{Path}'", item.Path);
                    }
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "A critical error occurred during the scan");
            }
            finally
            {
                _persistenceService.CloseConnection();
                _logger.LogInformation("Scan complete. Found {NewItemsCount} new items.", newItemsCount);
            }

            return Task.CompletedTask;
        }

        public JsonFileObj? ParseItem(BaseItem item)
        {
            BaseItem episode;
            BaseItem? season, series;
            string type;

            if (item is Episode)
            {
                type = "Series";
                episode = item;
                season = item.GetParent();
                series = season?.GetParent();
            }
            else if (item is Movie)
            {
                type = "Movie";
                episode = season = series = item;
            }
            else
            {
                _logger.LogDebug("Item '{Name}' is not a Movie or Episode, skipping.", item.Name);
                return null;
            }

            if (series == null)
            {
                throw new ScraperException($"Could not find parent series for episode '{item.Name}'.");
            }

            var currFileObj = new JsonFileObj
            {
                Filename = episode.Path,
                Title = series.Name,
                Type = type,
                RunTime = (int)((episode.RunTimeTicks ?? 0) / 600000000.0), // Ticks to minutes
                OfficialRating = series.OfficialRating,
                CommunityRating = series.CommunityRating,
                SeriesOverview = series.Overview,
                ItemID = series.Id.ToString("N"),
                PosterPath = series.PrimaryImagePath ?? string.Empty
            };

            if (series.PremiereDate.HasValue)
            {
                currFileObj.PremiereYear = series.PremiereDate.Value.Year.ToString(CultureInfo.InvariantCulture);
            }

            if (episode.IndexNumber.HasValue)
            {
                currFileObj.Episode = episode.IndexNumber.Value;
            }

            if (season?.IndexNumber != null)
            {
                currFileObj.Season = season.IndexNumber.Value;
            }
            else
            {
                currFileObj.Season = 0; // Default for movies or specials
            }

            if (!string.IsNullOrEmpty(currFileObj.PosterPath))
            {
                currFileObj.ImageURL = _imageHandler.FetchImagePoster(currFileObj);
            }
            else
            {
                // Provide a fallback image for items without a poster
                currFileObj.ImageURL = "https://raw.githubusercontent.com/jellyfin/jellyfin-web/master/src/assets/img/icon-transparent.png";
            }

            return NoNull(currFileObj);
        }

        private JsonFileObj NoNull(JsonFileObj currFileObj)
        {
            currFileObj.Filename ??= string.Empty;
            currFileObj.Title ??= string.Empty;
            currFileObj.SeriesOverview ??= string.Empty;
            // ImageURL is now guaranteed to be set in ParseItem
            currFileObj.ItemID ??= string.Empty;
            currFileObj.PosterPath ??= string.Empty;
            currFileObj.Type ??= string.Empty;
            currFileObj.PremiereYear ??= string.Empty;
            currFileObj.OfficialRating ??= string.Empty;
            return currFileObj;
        }
    }
}