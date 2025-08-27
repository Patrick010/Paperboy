using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Moq;
using Xunit;
using System.IO;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class PosterImageHandlerTests
    {
        private readonly Logger _logger;

        public PosterImageHandlerTests()
        {
            var config = new PluginConfiguration { LogDirectoryPath = Path.GetTempPath() };
            _logger = new Logger(config);
        }

        [Fact]
        public void FetchImagePoster_WithValidHostname_ReturnsAbsoluteUrl()
        {
            // Arrange
            var config = new PluginConfiguration { Hostname = "http://test.com" };
            var handler = new PosterImageHandler(config, _logger);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Equal("http://test.com/Paperboy/Image?id=12345", result);
        }

        [Fact]
        public void FetchImagePoster_WithTrailingSlashInHostname_ReturnsCorrectAbsoluteUrl()
        {
            // Arrange
            var config = new PluginConfiguration { Hostname = "http://test.com/" };
            var handler = new PosterImageHandler(config, _logger);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Equal("http://test.com/Paperboy/Image?id=12345", result);
        }

        [Fact]
        public void FetchImagePoster_WithNullHostname_ReturnsEmptyString()
        {
            // Arrange
            var config = new PluginConfiguration { Hostname = null };
            var handler = new PosterImageHandler(config, _logger);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void FetchImagePoster_WithEmptyHostname_ReturnsEmptyString()
        {
            // Arrange
            var config = new PluginConfiguration { Hostname = "" };
            var handler = new PosterImageHandler(config, _logger);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Empty(result);
        }
    }
}
