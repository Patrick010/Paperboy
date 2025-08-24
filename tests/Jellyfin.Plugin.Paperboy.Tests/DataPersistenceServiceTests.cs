using Xunit;
using Moq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.LOGGER;
using System.IO;
using System;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class DataPersistenceServiceTests : IDisposable
    {
        static DataPersistenceServiceTests()
        {
            SQLitePCL.Batteries.Init();
        }

        private readonly DataPersistenceService _service;
        private readonly PluginConfiguration _config;
        private readonly Logger _logger;
        private readonly SQLiteDatabase _db;
        private readonly string _dbPath;

        public DataPersistenceServiceTests()
        {
            var dbFileName = $"{Path.GetRandomFileName()}.db";
            // Setup a temporary path for the test database
            _dbPath = Path.Combine(Path.GetTempPath(), dbFileName);

            _config = new PluginConfiguration { DataPath = Path.GetTempPath(), LogDirectoryPath = Path.Combine(Path.GetTempPath(), "logs"), DbFileName = dbFileName };
            _logger = new Logger(_config);

            // Use the real SQLiteDatabase, but point it to the temp file
            _db = new SQLiteDatabase(_config, _logger);

            _service = new DataPersistenceService(_db, _logger);

            // Ensure the database is created for the test
            _service.OpenConnection();
        }

        [Fact]
        public void SaveItem_And_IsInDatabase_SavesAndFindsItem()
        {
            // Arrange
            var item = new JsonFileObj
            {
                Filename = "test.mkv",
                Title = "Test Movie"
            };

            // Act
            _service.SaveItem(item);
            var exists = _service.IsInDatabase("CurrRunData", "test.mkv");
            var notExists = _service.IsInDatabase("CurrRunData", "notfound.mkv");

            // Assert
            Assert.True(exists);
            Assert.False(notExists);
        }

        [Fact]
        public void CopyCurrRunDataToPaperboyData_MovesDataAndClearsSource()
        {
            // Arrange
            var item = new JsonFileObj { Filename = "test.mkv", Title = "Test Movie" };
            _service.SaveItem(item);

            // Act
            _service.CopyCurrRunDataToPaperboyData();
            var existsInPaperboy = _service.IsInDatabase("CurrPaperboyData", "test.mkv");
            var existsInCurrRun = _service.IsInDatabase("CurrRunData", "test.mkv");

            // Assert
            Assert.True(existsInPaperboy);
            Assert.False(existsInCurrRun);
        }

        [Fact]
        public void FindImageURL_FindsUrl_WhenItExists()
        {
            // Arrange
            var item = new JsonFileObj { Filename = "test.mkv", Title = "Test Movie", ImageURL = "http://example.com/poster.jpg" };
            _service.SaveItem(item);

            // Act
            var url = _service.FindImageURL("Test Movie");

            // Assert
            Assert.Equal("http://example.com/poster.jpg", url);
        }

        public void Dispose()
        {
            _service.CloseConnection();
            // Clean up the test database file
            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
             if (File.Exists(_dbPath + ".lock"))
            {
                File.Delete(_dbPath + ".lock");
            }
        }
    }
}
