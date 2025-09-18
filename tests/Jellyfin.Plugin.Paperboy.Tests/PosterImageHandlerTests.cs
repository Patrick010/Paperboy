using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Scanner;
using Jellyfin.Plugin.Paperboy.Shared.Entities;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Model.Serialization;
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
            var mockApplicationPaths = new Mock<IApplicationPaths>();
            mockApplicationPaths.Setup(p => p.ProgramDataPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.DataPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.TempDirectory).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.PluginsPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.ProgramSystemPath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.SystemConfigurationFilePath).Returns(Path.GetTempPath());
            mockApplicationPaths.Setup(p => p.LogDirectoryPath).Returns(Path.GetTempPath());
            var mockXmlSerializer = new Mock<IXmlSerializer>();
            var mockPlugin = new Mock<Plugin>(MockBehavior.Strict, mockApplicationPaths.Object, mockXmlSerializer.Object);
            mockPlugin.Setup(p => p.Configuration).Returns(config);

            var mockLogger = new Mock<ILogger<PosterImageHandler>>();

            var handler = new PosterImageHandler(mockLogger.Object, mockPlugin.Object);
            var item = new JsonFileObj { ItemID = "12345" };

            // Act
            var result = handler.FetchImagePoster(item);

            // Assert
            Assert.Equal("http://localhost:8096/Paperboy/Image?id=12345", result);
        }
    }
}
