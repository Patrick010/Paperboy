using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Moq;
using Xunit;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class PosterImageHandlerTests
    {
        private readonly Logger _logger;
        private readonly PluginConfiguration _config;

        public PosterImageHandlerTests()
        {
            _config = new PluginConfiguration { LogDirectoryPath = Path.GetTempPath() };
            _logger = new Logger(_config);
        }

        [Fact]
        public void FetchImagePoster_ReturnsProxyUrl()
        {
            // Arrange
            var handler = new PosterImageHandler(_config, _logger);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Equal("/Paperboy/Image?id=12345", result);
        }
    }
}
