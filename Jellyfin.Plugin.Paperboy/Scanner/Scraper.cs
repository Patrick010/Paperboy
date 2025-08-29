#pragma warning disable 1591, CA1002, SA1005
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Tasks;

namespace Jellyfin.Plugin.Paperboy.Scripts.SCRAPER
{
    public class Scraper
    {
        private readonly PluginConfiguration _config;
        private readonly ILibraryManager _libManager;
        private readonly DataPersistenceService _persistenceService;
        private readonly PosterImageHandler _imageHandler;
        private readonly Logger _logger;
        private readonly IProgress<double> _progress;
        private readonly CancellationToken _cancelToken;

        public Scraper(ILibraryManager libraryManager, IProgress<double> passedProgress, CancellationToken cancellationToken, PluginConfiguration config, DataPersistenceService persistenceService, Logger logger)
        {
            _logger = logger;
            _progress = passedProgress;
            _cancelToken = cancellationToken;
            _config = config;
            _libManager = libraryManager;
            _persistenceService = persistenceService;
            _imageHandler = new PosterImageHandler(config, logger);
        }

        public Task ScanForNewItems()
        {
            var newItemsCount = 0;
            _logger.Info("Starting scan for new items...");

            try
            {
                _persistenceService.OpenConnection();

                if (_config.MonitoredLibraryIds == null || !_config.MonitoredLibraryIds.Any())
                {
                    _logger.Info("No libraries are configured for monitoring.");
                    return Task.CompletedTask;
                }

                var validIds = _config.MonitoredLibraryIds.Select(id =>
                {
                    if (Guid.TryParse(id, out var guid))
                        return (Guid?)guid;

                    _logger.Warn($"Invalid library id (expected GUID, got '{id}'). Skipping.");
                    return null;
                })
                .Where(g => g.HasValue)
                .Select(g => g.Value)
                .ToArray();

                if (!validIds.Any())
                {
                    _logger.Warn("No valid library IDs found. Nothing to scan.");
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

                _logger.Info($"Found {totalItems} total items to check.");

                foreach (var item in allItems)
                {
                    _cancelToken.ThrowIfCancellationRequested();
                    processedCount++;
                    _progress.Report((double)processedCount / totalItems * 100);

                    if (item?.Path == null || item.LocationType == LocationType.Virtual)
                    {
                        _logger.Debug("Item has no physical path, skipping.");
                        continue;
                    }

                    if (_persistenceService.IsItemInHistory(item.Path))
                    {
                        _logger.Debug($"'{item.Path}' has already been processed, skipping.");
                        continue;
                    }

                    // This is a new item
                    _logger.Info($"Found new item: '{item.Path}'");
                    try
                    {
                        var fileObj = ParseItem(item);
                        if (fileObj != null)
                        {
                            _persistenceService.MarkItemInHistory(item.Id.ToString("N"), item.Path);
                            _persistenceService.SaveItemToPending(fileObj);
                            newItemsCount++;
                            _logger.Debug($"Successfully processed and marked '{item.Path}' as scanned.");
                        }
                    }
                    catch (ScraperException e)
                    {
                        _logger.Warn($"Skipping item due to scraping error: {e.Message}");
                    }
                    catch (Exception e)
                    {
                        _logger.Error($"An unexpected error occurred while processing new item '{item.Path}': {e}");
                    }
                }
            }
            catch (Exception e)
            {
                _logger.Error($"A critical error occurred during the scan: {e}");
            }
            finally
            {
                _persistenceService.CloseConnection();
                _logger.Info($"Scan complete. Found {newItemsCount} new items.");
            }

            return Task.CompletedTask;
        }

        public JsonFileObj ParseItem(BaseItem item)
        {
            BaseItem episode, season, series;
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
                _logger.Debug($"Item '{item.Name}' is not a Movie or Episode, skipping.");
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