using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Scanner;
using Jellyfin.Plugin.Paperboy.Shared.Entities;
using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class PosterImageHandlerTests
    {
        [Fact]
        public void FetchImagePoster_ReturnsProxyUrl()
        {
            // Arrange
            var config = new PluginConfiguration { Hostname = "http://localhost:8096" };
            var mockConfigManager = new Mock<IConfigurationManager>();
            mockConfigManager.Setup(c => c.GetConfiguration(Jellyfin.Plugin.Paperboy.Shared.Constants.ConfigurationKey))
                          .Returns(config);

            var mockLogger = new Mock<ILogger<PosterImageHandler>>();

            var handler = new PosterImageHandler(mockLogger.Object, mockConfigManager.Object);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Equal("http://localhost:8096/Paperboy/Image?id=12345", result);
        }
    }
}
