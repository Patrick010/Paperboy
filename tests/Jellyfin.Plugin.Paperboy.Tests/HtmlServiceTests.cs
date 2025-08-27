using Xunit;
using Moq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using System.Collections.Generic;
using Jellyfin.Plugin.Paperboy.Shared.DATA;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class HtmlServiceTests
    {
        private readonly Mock<NewsletterDataService> _mockDataService;
        private readonly Mock<Jellyfin.Plugin.Paperboy.LOGGER.Logger> _mockLogger;
        private readonly PluginConfiguration _config;

        public HtmlServiceTests()
        {
            _config = new PluginConfiguration
            {
                Entry = "<div>{Title}</div>",
                Body = "<body>{EntryData}</body>",
                Hostname = "http://test.com",
                LogDirectoryPath = "logs", // Use a relative path for test environment
                PaperboyDir = "temp/paperboy"
            };
            _mockLogger = new Mock<Jellyfin.Plugin.Paperboy.LOGGER.Logger>(_config);
            var mockDb = new Mock<SQLiteDatabase>(_config, _mockLogger.Object);
            var mockJsonHelper = new Mock<JsonFileObj>();
            _mockDataService = new Mock<NewsletterDataService>(mockDb.Object, _mockLogger.Object, mockJsonHelper.Object);
        }

        [Fact]
        public void BuildNewsletterHtml_WithOneItem_CorrectlyReplacesToken()
        {
            // Arrange
            var testItems = new List<JsonFileObj>
            {
                new JsonFileObj { Title = "Test Movie", Type = "Movie" }
            };
            _mockDataService.Setup(s => s.GetNewsletterItems()).Returns(testItems);

            var htmlService = new HtmlService(_mockDataService.Object, _config, _mockLogger.Object);

            // Act
            var result = htmlService.BuildNewsletterHtml();

            // Assert
            Assert.Contains("<div>Test Movie</div>", result);
            Assert.StartsWith("<body>", result);
            Assert.EndsWith("</body>", result);
        }

        [Fact]
        public void BuildNewsletterHtml_WithSeriesItem_CallsGetSeriesSummary()
        {
            // Arrange
            var testItems = new List<JsonFileObj>
            {
                new JsonFileObj { Title = "Test Series", Type = "Series" }
            };
            var seriesSummary = "Season 1 - Eps. 1-2";

            _mockDataService.Setup(s => s.GetNewsletterItems()).Returns(testItems);
            _mockDataService.Setup(s => s.GetSeriesSummary(testItems[0])).Returns(seriesSummary);
            _config.Entry = "<div>{Title} {SeasonEpsInfo}</div>";

            var htmlService = new HtmlService(_mockDataService.Object, _config, _mockLogger.Object);

            // Act
            var result = htmlService.BuildNewsletterHtml();

            // Assert
            _mockDataService.Verify(s => s.GetSeriesSummary(testItems[0]), Times.Once);
            Assert.Contains("<div>Test Series Season 1 - Eps. 1-2</div>", result);
        }

        [Fact]
        public void BuildNewsletterHtml_WithMultipleItems_RendersAllItems()
        {
            // Arrange
            var testItems = new List<JsonFileObj>
            {
                new JsonFileObj { Title = "Movie 1", Type = "Movie" },
                new JsonFileObj { Title = "Movie 2", Type = "Movie" }
            };
            _mockDataService.Setup(s => s.GetNewsletterItems()).Returns(testItems);
            _config.Entry = "<div>{Title}</div>";

            var htmlService = new HtmlService(_mockDataService.Object, _config, _mockLogger.Object);

            // Act
            var result = htmlService.BuildNewsletterHtml();

            // Assert
            Assert.Contains("<div>Movie 1</div>", result);
            Assert.Contains("<div>Movie 2</div>", result);
        }
    }
}
