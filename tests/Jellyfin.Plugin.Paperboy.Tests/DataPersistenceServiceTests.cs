using Xunit;
using Moq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.Database;
using Microsoft.Extensions.Logging;
using System.IO;
using System;
using MediaBrowser.Common.Configuration;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class DataPersistenceServiceTests : IDisposable
    {
        private readonly DataPersistenceService _service;
        private readonly string _dbPath;

        public DataPersistenceServiceTests()
        {
            SQLitePCL.Batteries.Init();
            var dbFileName = $"{Path.GetRandomFileName()}.db";
            _dbPath = Path.Combine(Path.GetTempPath(), dbFileName);

            // Mocks
            var mockConfigManager = new Mock<IConfigurationManager>();
            var mockDbLogger = new Mock<ILogger<SQLiteDatabase>>();
            var mockServiceLogger = new Mock<ILogger<DataPersistenceService>>();

            // Setup
            var config = new PluginConfiguration { DataPath = Path.GetTempPath(), DbFileName = dbFileName };
            mockConfigManager.Setup(c => c.GetConfiguration(Jellyfin.Plugin.Paperboy.Shared.Constants.ConfigurationKey))
                             .Returns(config);

            // Instantiation
            var db = new SQLiteDatabase(mockConfigManager.Object, mockDbLogger.Object);
            _service = new DataPersistenceService(db, mockServiceLogger.Object);
            _service.OpenConnection();
        }

        [Fact]
        public void MarkItemInHistory_And_IsItemInHistory_SavesAndFindsItem()
        {
            // Arrange
            var itemId = Guid.NewGuid().ToString("N");
            var itemPath = "/movies/Test Movie.mkv";

            // Act
            _service.MarkItemInHistory(itemId, itemPath);
            var exists = _service.IsItemInHistory(itemPath);
            var notExists = _service.IsItemInHistory("/movies/NotFound.mkv");

            // Assert
            Assert.True(exists);
            Assert.False(notExists);
        }

        [Fact]
        public void MarkItemInHistory_Twice_DoesNotThrow()
        {
            // Arrange
            var itemId = Guid.NewGuid().ToString("N");
            var itemPath = "/movies/Test Movie.mkv";

            // Act
            _service.MarkItemInHistory(itemId, itemPath);
            var exception = Record.Exception(() => _service.MarkItemInHistory(itemId, itemPath));

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void IsItemInHistory_OnEmptyDb_ReturnsFalse()
        {
            // Arrange
            var itemPath = "/movies/NotFound.mkv";

            // Act
            var exists = _service.IsItemInHistory(itemPath);

            // Assert
            Assert.False(exists);
        }

        public void Dispose()
        {
            _service.CloseConnection();
            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
        }
    }
}
