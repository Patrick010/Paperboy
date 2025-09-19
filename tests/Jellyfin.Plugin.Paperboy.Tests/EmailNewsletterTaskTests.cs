using Xunit;
using Moq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.ScheduledTasks;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Emails;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using Jellyfin.Plugin.Paperboy.Shared.Database;
using Jellyfin.Plugin.Paperboy.Shared.Entities;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class EmailNewsletterTaskTests : IDisposable
    {
        private readonly DataPersistenceService _persistenceService;
        private readonly Mock<IHtmlService> _mockHtmlService;
        private readonly Mock<ISmtp> _mockSmtp;
        private readonly Mock<ILogger<EmailNewsletterTask>> _mockLogger;
        private readonly string _dbPath;

        public EmailNewsletterTaskTests()
        {
            SQLitePCL.Batteries.Init();
            var dbFileName = $"{Path.GetRandomFileName()}.db";
            _dbPath = Path.Combine(Path.GetTempPath(), dbFileName);

            // Config
            var config = new PluginConfiguration { DataPath = Path.GetTempPath(), DbFileName = dbFileName };

            // Real persistence service with a temporary database
            var mockDbLogger = new Mock<ILogger<SQLiteDatabase>>();
            var db = new SQLiteDatabase(mockDbLogger.Object, config);
            var mockPersistenceLogger = new Mock<ILogger<DataPersistenceService>>();
            _persistenceService = new DataPersistenceService(db, mockPersistenceLogger.Object);

            // Mocks
            _mockHtmlService = new Mock<IHtmlService>();
            _mockSmtp = new Mock<ISmtp>();
            _mockLogger = new Mock<ILogger<EmailNewsletterTask>>();
        }

        [Fact]
        public async Task ExecuteAsync_WithPendingItems_SendsEmailAndClearsQueue()
        {
            // Arrange
            _persistenceService.OpenConnection();
            var testItems = new List<JsonFileObj> { new JsonFileObj { Title = "Test Movie", ItemID = "123" } };
            foreach (var item in testItems)
            {
                _persistenceService.SaveItemToPending(item);
            }
            _persistenceService.CloseConnection();

            var dummyHtml = "<html><body>Test</body></html>";
            _mockHtmlService.Setup(s => s.BuildNewsletterHtml(It.IsAny<List<JsonFileObj>>())).Returns(dummyHtml);

            var task = new EmailNewsletterTask(_persistenceService, _mockHtmlService.Object, _mockSmtp.Object, _mockLogger.Object);

            // Act
            await task.ExecuteAsync(new Progress<double>(), CancellationToken.None);

            // Assert
            _mockHtmlService.Verify(s => s.BuildNewsletterHtml(It.IsAny<List<JsonFileObj>>()), Times.Once);
            _mockSmtp.Verify(s => s.SendMail(dummyHtml), Times.Once);

            _persistenceService.OpenConnection();
            Assert.Empty(_persistenceService.GetPendingNewsletterItems());
            _persistenceService.CloseConnection();
        }

        [Fact]
        public async Task ExecuteAsync_WithNoPendingItems_DoesNotSendEmail()
        {
            // Arrange
            var task = new EmailNewsletterTask(_persistenceService, _mockHtmlService.Object, _mockSmtp.Object, _mockLogger.Object);

            // Act
            await task.ExecuteAsync(new Progress<double>(), CancellationToken.None);

            // Assert
            _mockHtmlService.Verify(s => s.BuildNewsletterHtml(It.IsAny<List<JsonFileObj>>()), Times.Never);
            _mockSmtp.Verify(s => s.SendMail(It.IsAny<string>()), Times.Never);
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
