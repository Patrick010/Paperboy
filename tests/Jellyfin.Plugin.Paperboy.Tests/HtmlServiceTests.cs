using Xunit;
using Moq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Shared.Entities;
using System.Collections.Generic;
using System.IO;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Model.Serialization;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class HtmlServiceTests
    {
        private readonly Mock<ILogger<HtmlService>> _mockLogger;
        private readonly Mock<Plugin> _mockPlugin;
        private readonly PluginConfiguration _config;

        public HtmlServiceTests()
        {
            _mockLogger = new Mock<ILogger<HtmlService>>();
            var mockApplicationPaths = new Mock<IApplicationPaths>();
            mockApplicationPaths.Setup(p => p.ProgramDataPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.DataPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.TempDirectory).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.PluginsPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.ProgramSystemPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.SystemConfigurationFilePath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.LogDirectoryPath).Returns(Path.GetTempPath());
            var mockXmlSerializer = new Mock<IXmlSerializer>();
            _mockPlugin = new Mock<Plugin>(MockBehavior.Strict, mockApplicationPaths.Object, mockXmlSerializer.Object);

            _config = new PluginConfiguration
            {
                Entry = "<div>{Title}</div>",
                Body = "<body>{EntryData}</body>",
                Hostname = "http://test.com",
                PaperboyDir = Path.Combine(Path.GetTempPath(), "paperboy")
            };

            _mockPlugin.Setup(p => p.Configuration).Returns(_config);
        }

        [Fact]
        public void BuildNewsletterHtml_WithOneItem_CorrectlyReplacesToken()
        {
            // Arrange
            var testItems = new List<JsonFileObj>
            {
                new JsonFileObj { Title = "Test Movie", Type = "Movie" }
            };

            var htmlService = new HtmlService(_mockLogger.Object, _mockPlugin.Object);

            // Act
            var result = htmlService.BuildNewsletterHtml(testItems);

            // Assert
            Assert.Contains("<div>Test Movie</div>", result);
            Assert.StartsWith("<body>", result);
            Assert.EndsWith("</body>", result);
        }

        [Fact]
        public void BuildNewsletterHtml_WithSeriesItem_GeneratesSeriesSummary()
        {
            // Arrange
            var testItems = new List<JsonFileObj>
            {
                new JsonFileObj { Title = "Test Series", Type = "Series", Season = 1, Episode = 1 },
                new JsonFileObj { Title = "Test Series", Type = "Series", Season = 1, Episode = 2 },
                new JsonFileObj { Title = "Test Series", Type = "Series", Season = 2, Episode = 5 }
            };

            _config.Entry = "<div>{Title} - {SeasonEpsInfo}</div>";

            var htmlService = new HtmlService(_mockLogger.Object, _mockPlugin.Object);

            // Act
            var result = htmlService.BuildNewsletterHtml(testItems);

            // Assert
            Assert.Contains("<div>Test Series - Season 1 - Eps. 1-2<br>Season 2 - Eps. 5</div>", result);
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

            _config.Entry = "<div>{Title}</div>";

            var htmlService = new HtmlService(_mockLogger.Object, _mockPlugin.Object);

            // Act
            var result = htmlService.BuildNewsletterHtml(testItems);

            // Assert
            Assert.Contains("<div>Movie 1</div>", result);
            Assert.Contains("<div>Movie 2</div>", result);
        }
    }
}
