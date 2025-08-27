using Xunit;
using Moq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.LOGGER;
using System.IO;
using System;
using System.Collections.Generic;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class NewsletterDataServiceTests : IDisposable
    {
        private readonly NewsletterDataService _service;
        private readonly DataPersistenceService _persistenceService;
        private readonly PluginConfiguration _config;
        private readonly Logger _logger;
        private readonly SQLiteDatabase _db;
        private readonly string _dbPath;
        private readonly JsonFileObj _jsonHelper = new JsonFileObj();

        public NewsletterDataServiceTests()
        {
            SQLitePCL.Batteries.Init();

            var dbFileName = $"{Path.GetRandomFileName()}.db";
            _dbPath = Path.Combine(Path.GetTempPath(), dbFileName);

            _config = new PluginConfiguration { DataPath = Path.GetTempPath(), LogDirectoryPath = Path.Combine(Path.GetTempPath(), "logs"), DbFileName = dbFileName };
            _logger = new Logger(_config);
            _db = new SQLiteDatabase(_config, _logger);

            _persistenceService = new DataPersistenceService(_db, _logger);
            _service = new NewsletterDataService(_db, _logger, _jsonHelper);

            _persistenceService.OpenConnection();
        }

        public void Dispose()
        {
            _persistenceService.CloseConnection();
            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
             if (File.Exists(_dbPath + ".lock"))
            {
                File.Delete(_dbPath + ".lock");
            }
        }

        private void SeedDatabase(IEnumerable<JsonFileObj> items)
        {
            foreach (var item in items)
            {
                var query = "INSERT INTO CurrPaperboyData (Filename, Title, Season, Episode, SeriesOverview, ImageURL, ItemID, PosterPath, Type, PremiereYear, RunTime, OfficialRating, CommunityRating) " +
                            $"VALUES ('{item.Filename}', '{item.Title}', {item.Season}, {item.Episode}, '{item.SeriesOverview}', " +
                            $"'{item.ImageURL}', '{item.ItemID}', '{item.PosterPath}', '{item.Type}', '{item.PremiereYear}', " +
                            $"{item.RunTime}, '{item.OfficialRating}', {item.CommunityRating ?? 0.0f});";
                _db.ExecuteSQL(query);
            }
        }

        [Fact]
        public void IsReadyToSend_ReturnsFalse_WhenDbIsEmpty()
        {
            // Act
            var result = _service.IsReadyToSend();

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsReadyToSend_ReturnsTrue_WhenDbHasData()
        {
            // Arrange
            SeedDatabase(new[] { new JsonFileObj { Filename = "test.mkv", Title = "Test" } });

            // Act
            var result = _service.IsReadyToSend();

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void GetNewsletterItems_ReturnsAllItems_FromDb()
        {
            // Arrange
            var items = new[]
            {
                new JsonFileObj { Filename = "test1.mkv", Title = "Test 1" },
                new JsonFileObj { Filename = "test2.mkv", Title = "Test 2" }
            };
            SeedDatabase(items);

            // Act
            var result = _service.GetNewsletterItems().ToList();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal("Test 1", result[0].Title);
            Assert.Equal("Test 2", result[1].Title);
        }

        [Fact]
        public void GetSeriesSummary_GeneratesCorrectSummary_ForMultipleSeasonsAndEpisodes()
        {
            // Arrange
            var seriesItems = new[]
            {
                new JsonFileObj { Filename = "s01e01.mkv", Title = "My Series", Season = 1, Episode = 1 },
                new JsonFileObj { Filename = "s01e02.mkv", Title = "My Series", Season = 1, Episode = 2 },
                new JsonFileObj { Filename = "s01e04.mkv", Title = "My Series", Season = 1, Episode = 4 },
                new JsonFileObj { Filename = "s02e10.mkv", Title = "My Series", Season = 2, Episode = 10 },
                new JsonFileObj { Filename = "s02e11.mkv", Title = "My Series", Season = 2, Episode = 11 },
                new JsonFileObj { Filename = "s02e12.mkv", Title = "My Series", Season = 2, Episode = 12 },
            };
            SeedDatabase(seriesItems);
            var seriesItem = new JsonFileObj { Title = "My Series" };

            // Act
            var result = _service.GetSeriesSummary(seriesItem);

            // Assert
            var expected = "Season 1 - Eps. 1-2, 4<br>Season 2 - Eps. 10-12";
            Assert.Equal(expected, result);
        }
    }
}
