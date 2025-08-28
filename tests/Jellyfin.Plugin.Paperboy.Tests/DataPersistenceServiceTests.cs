using Xunit;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using Jellyfin.Plugin.Paperboy.LOGGER;
using System.IO;
using System;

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

            var config = new PluginConfiguration { DataPath = Path.GetTempPath(), DbFileName = dbFileName, LogDirectoryPath = Path.GetTempPath() };
            var logger = new Logger(config);
            var db = new SQLiteDatabase(config, logger);

            _service = new DataPersistenceService(db, logger);
            _service.OpenConnection();
        }

        [Fact]
        public void MarkItemAsScanned_And_IsItemScanned_SavesAndFindsItem()
        {
            // Arrange
            var itemId = Guid.NewGuid().ToString("N");
            var itemPath = "/movies/Test Movie.mkv";

            // Act
            _service.MarkItemAsScanned(itemId, itemPath);
            var exists = _service.IsItemScanned(itemPath);
            var notExists = _service.IsItemScanned("/movies/NotFound.mkv");

            // Assert
            Assert.True(exists);
            Assert.False(notExists);
        }

        [Fact]
        public void MarkItemAsScanned_Twice_DoesNotThrow()
        {
            // Arrange
            var itemId = Guid.NewGuid().ToString("N");
            var itemPath = "/movies/Test Movie.mkv";

            // Act
            _service.MarkItemAsScanned(itemId, itemPath);
            var exception = Record.Exception(() => _service.MarkItemAsScanned(itemId, itemPath));

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void IsItemScanned_OnEmptyDb_ReturnsFalse()
        {
            // Arrange
            var itemPath = "/movies/NotFound.mkv";

            // Act
            var exists = _service.IsItemScanned(itemPath);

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
             if (File.Exists(_dbPath + ".lock"))
            {
                File.Delete(_dbPath + ".lock");
            }
        }
    }
}
