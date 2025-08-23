#pragma warning disable 1591, CA1002, SA1005 // remove SA1005 to clean code
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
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

        private int _totalLibCount;
        private int _currCount;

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

        public Task GetSeriesData()
        {
            _logger.Info("Gathering Data...");
            try
            {
                _persistenceService.OpenConnection();
                BuildJsonObjsToCurrScanfile();
                _persistenceService.CopyCurrRunDataToPaperboyData();
            }
            catch (DatabaseException e)
            {
                _logger.Error($"A database error occurred: {e.Message}");
            }
            catch (Exception e)
            {
                _logger.Error($"An unexpected error has occured: {e}");
            }
            finally
            {
                _persistenceService.CloseConnection();
            }

            return Task.CompletedTask;
        }

        private void BuildJsonObjsToCurrScanfile()
        {
            if (!_config.SeriesEnabled && !_config.MoviesEnabled)
            {
                _logger.Info("No Libraries Enabled In Config!");
                return;
            }

            if (_config.SeriesEnabled)
            {
                var seriesQuery = new InternalItemsQuery { IncludeItemTypes = new[] { BaseItemKind.Episode } };
                BuildObjs(_libManager.GetItemList(seriesQuery), "Series");
            }

            if (_config.MoviesEnabled)
            {
                var movieQuery = new InternalItemsQuery { IncludeItemTypes = new[] { BaseItemKind.Movie } };
                BuildObjs(_libManager.GetItemList(movieQuery), "Movie");
            }
        }

        public void BuildObjs(List<BaseItem> items, string type)
        {
            _logger.Info($"Parsing {type}..");
            _totalLibCount = items.Count;
            _logger.Info($"Scan Size: {_totalLibCount}");

            foreach (BaseItem item in items)
            {
                _cancelToken.ThrowIfCancellationRequested();
                _currCount++;
                _progress.Report((double)_currCount / _totalLibCount * 100);

                if (item?.Path == null || item.LocationType == LocationType.Virtual)
                {
                    _logger.Debug($"Item has no physical path, skipping.");
                    continue;
                }

                if (_persistenceService.IsInDatabase("CurrRunData", item.Path) ||
                    _persistenceService.IsInDatabase("CurrPaperboyData", item.Path) ||
                    _persistenceService.IsInDatabase("ArchivePaperboyData", item.Path))
                {
                    _logger.Debug($"'{item.Path}' has already been processed.");
                    continue;
                }

                try
                {
                    var fileObj = ParseItem(item, type);
                    _persistenceService.SaveItem(fileObj);
                }
                catch (ScraperException e)
                {
                    _logger.Warn($"Skipping item due to scraping error: {e.Message}");
                }
                catch (DatabaseException e)
                {
                    _logger.Error($"Failed to save item '{item.Path}' to database: {e.Message}");
                }
                catch (Exception e)
                {
                    _logger.Error($"An unexpected error occurred while processing item '{item.Path}': {e}");
                }
            }
        }

        private JsonFileObj ParseItem(BaseItem item, string type)
        {
            BaseItem episode, season, series;

            if (type == "Series")
            {
                episode = item;
                season = item.GetParent();
                series = season?.GetParent();
            }
            else
            {
                episode = season = series = item;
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
                RunTime = (int)((float)(episode.RunTimeTicks ?? 0) / 10000 / 60000),
                OfficialRating = series.OfficialRating,
                CommunityRating = series.CommunityRating,
                SeriesOverview = series.Overview,
                ItemID = series.Id.ToString("N"),
                PosterPath = series.PrimaryImagePath ?? episode.PrimaryImagePath
            };

            if (series.PremiereDate.HasValue)
            {
                currFileObj.PremiereYear = series.PremiereDate.Value.Year.ToString(CultureInfo.InvariantCulture);
            }

            if (episode.IndexNumber.HasValue)
            {
                currFileObj.Episode = episode.IndexNumber.Value;
            }

            if (season != null && !string.IsNullOrEmpty(season.Name) && season.Name.Contains(' '))
            {
                try
                {
                    currFileObj.Season = int.Parse(season.Name.Split(' ')[1], CultureInfo.CurrentCulture);
                }
                catch (FormatException)
                {
                    _logger.Warn($"Could not parse season number from '{season.Name}'. Setting to 0.");
                    currFileObj.Season = 0;
                }
            }
            else
            {
                currFileObj.Season = 0; // Default for movies or un-seasoned series
            }

            if (!string.IsNullOrEmpty(currFileObj.PosterPath))
            {
                string url = GetImageURL(currFileObj);
                if (url == "429" || url == "ERR")
                {
                    _logger.Debug("URL is not attainable at this time. Stopping scan.. Will resume during next scan.");
                    return null; // Or handle error appropriately
                }
                currFileObj.ImageURL = url;
            }

            return NoNull(currFileObj);
        }

        private string GetImageURL(JsonFileObj currObj)
        {
            string existingUrl = _persistenceService.FindImageURL(currObj.Title);
            if (!string.IsNullOrEmpty(existingUrl))
            {
                return existingUrl;
            }

            _logger.Debug("Uploading poster...");
            return _imageHandler.FetchImagePoster(currObj);
        }

        private JsonFileObj NoNull(JsonFileObj currFileObj)
        {
            currFileObj.Filename ??= string.Empty;
            currFileObj.Title ??= string.Empty;
            currFileObj.SeriesOverview ??= string.Empty;
            currFileObj.ImageURL ??= string.Empty;
            currFileObj.ItemID ??= string.Empty;
            currFileObj.PosterPath ??= string.Empty;
            currFileObj.Type ??= string.Empty;
            currFileObj.PremiereYear ??= string.Empty;
            currFileObj.OfficialRating ??= string.Empty;
            return currFileObj;
        }
    }
}