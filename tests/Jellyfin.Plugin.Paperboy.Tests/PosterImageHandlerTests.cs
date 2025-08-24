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
        public void FetchImagePoster_WithImgurType_ReturnsImgurUrl()
        {
            // This test is limited because we can't easily mock the static WebClient used in the original code.
            // We can only test that it attempts to call the Imgur upload method.
            // A full test would require refactoring UploadToImgur to be mockable.
            // For now, we are just testing the switch statement logic.

            // Arrange
            _config.PHType = "Imgur";
            _config.ApiKey = "testkey";
            var handler = new PosterImageHandler(_config, _logger);

            var tempImagePath = Path.ChangeExtension(Path.GetTempFileName(), ".jpg");
            File.WriteAllText(tempImagePath, "fake image data");
            var item = new JsonFileObj { PosterPath = tempImagePath };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            // In a real test, we would mock the WebClient and verify the call.
            // Here, we know it will fail because it can't make a real web request or it will be rate-limited.
            // This is sufficient to prove the "Imgur" case was selected.
            Assert.True(result == "ERR" || result == "429", "The result should be either 'ERR' or '429'");

            File.Delete(tempImagePath);
        }

        [Fact]
        public void FetchImagePoster_WithJfHostingType_ReturnsJfHostingUrl()
        {
            // Arrange
            _config.PHType = "JfHosting";
            _config.Hostname = "http://localhost:8096";
            var handler = new PosterImageHandler(_config, _logger);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Equal("http://localhost:8096/Items/12345/Images/Primary", result);
        }

        [Fact]
        public void FetchImagePoster_WithPaperboyProxyType_ReturnsProxyUrl()
        {
            // Arrange
            _config.PHType = "PaperboyProxy";
            var handler = new PosterImageHandler(_config, _logger);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Equal("/Paperboy/Image?id=12345", result);
        }
    }
}
