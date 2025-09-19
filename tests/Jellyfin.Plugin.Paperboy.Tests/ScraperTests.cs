using Xunit;
using Moq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Scanner;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Model.Entities;
using System.IO;
using Jellyfin.Plugin.Paperboy.Shared.Database;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class ScraperTests : IDisposable
    {
        private readonly Mock<ILibraryManager> _mockLibManager;
        private readonly DataPersistenceService _persistenceService;
        private readonly Mock<PosterImageHandler> _mockImageHandler;
        private readonly Mock<ILogger<Scraper>> _mockLogger;
        private readonly PluginConfiguration _config;
        private readonly Scraper _scraper;
        private readonly string _dbPath;

        public ScraperTests()
        {
            SQLitePCL.Batteries.Init();
            var dbFileName = $"{Path.GetRandomFileName()}.db";
            _dbPath = Path.Combine(Path.GetTempPath(), dbFileName);

            // Mocks
            _mockLibManager = new Mock<ILibraryManager>();
            _mockImageHandler = new Mock<PosterImageHandler>(Mock.Of<ILogger<PosterImageHandler>>(), Mock.Of<PluginConfiguration>());
            _mockLogger = new Mock<ILogger<Scraper>>();

            // Config
            _config = new PluginConfiguration { DataPath = Path.GetTempPath(), DbFileName = dbFileName };
            _config.MonitoredLibraryIds.Add(Guid.NewGuid().ToString());

            // Real persistence service with a temporary database
            var mockDbLogger = new Mock<ILogger<SQLiteDatabase>>();
            var db = new SQLiteDatabase(mockDbLogger.Object, _config);
            var mockPersistenceLogger = new Mock<ILogger<DataPersistenceService>>();
            _persistenceService = new DataPersistenceService(db, mockPersistenceLogger.Object);
            _persistenceService.OpenConnection();

            // Service under test
            _scraper = new Scraper(
                _mockLibManager.Object,
                _persistenceService,
                _mockImageHandler.Object,
                _mockLogger.Object,
                _config);
        }

        [Fact(Skip = "Cannot mock concrete Jellyfin types like Movie that have non-virtual properties.")]
        public async Task ScanForNewItems_WithNewItems_SavesToDatabase()
        {
            // Arrange
            var mockNewItem = new Mock<Movie>();
            mockNewItem.SetupGet(i => i.Id).Returns(Guid.NewGuid());
            mockNewItem.SetupGet(i => i.Path).Returns("/movies/new_movie.mkv");
            mockNewItem.SetupGet(i => i.LocationType).Returns(LocationType.FileSystem);

            var mockOldItem = new Mock<Movie>();
            mockOldItem.SetupGet(i => i.Id).Returns(Guid.NewGuid());
            mockOldItem.SetupGet(i => i.Path).Returns("/movies/old_movie.mkv");
            mockOldItem.SetupGet(i => i.LocationType).Returns(LocationType.FileSystem);

            var items = new List<BaseItem> { mockNewItem.Object, mockOldItem.Object };

            _mockLibManager.Setup(l => l.GetItemList(It.IsAny<InternalItemsQuery>())).Returns(items);

            // Pre-seed the database with the old item
            _persistenceService.MarkItemInHistory(mockOldItem.Object.Id.ToString("N"), mockOldItem.Object.Path);

            _mockImageHandler.Setup(i => i.FetchImagePoster(It.IsAny<Shared.Entities.JsonFileObj>())).Returns("http://example.com/image.jpg");

            // Act
            await _scraper.ScanForNewItems(new Progress<double>(), CancellationToken.None);

            // Assert
            Assert.True(_persistenceService.IsItemInHistory(mockNewItem.Object.Path));
            Assert.True(_persistenceService.IsItemInHistory(mockOldItem.Object.Path));

            var pendingItems = _persistenceService.GetPendingNewsletterItems();
            Assert.Single(pendingItems);
            Assert.Equal(mockNewItem.Object.Path, pendingItems[0].Filename);
        }

        public void Dispose()
        {
            _persistenceService.CloseConnection();
            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
        }
    }
}
