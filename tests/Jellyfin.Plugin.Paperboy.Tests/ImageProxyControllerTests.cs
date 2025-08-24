using System;
using System.IO;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Controllers;
using Jellyfin.Plugin.Paperboy.Services;
using MediaBrowser.Model.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Jellyfin.Plugin.Paperboy.Tests
{
    public class ImageProxyControllerTests
    {
        private readonly Mock<IItemImageResolver> _mockImageResolver;
        private readonly Mock<ILogger<ImageProxyController>> _mockLogger;
        private readonly ImageProxyController _controller;

        public ImageProxyControllerTests()
        {
            _mockImageResolver = new Mock<IItemImageResolver>();
            _mockLogger = new Mock<ILogger<ImageProxyController>>();
            _controller = new ImageProxyController(_mockImageResolver.Object, _mockLogger.Object);
        }

        [Fact]
        public void GetImage_WithNullOrEmptyId_ReturnsNotFound()
        {
            // Act
            var result = _controller.GetImage(null);
            var result2 = _controller.GetImage(string.Empty);

            // Assert
            Assert.IsType<NotFoundResult>(result);
            Assert.IsType<NotFoundResult>(result2);
        }

        [Fact]
        public void GetImage_WithNonExistentItem_ReturnsNotFound()
        {
            // Arrange
            var itemId = Guid.NewGuid();
            _mockImageResolver.Setup(x => x.GetPrimaryImagePath(itemId)).Returns((string)null);

            // Act
            var result = _controller.GetImage(itemId.ToString());

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void GetImage_WithImageFileThatDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var itemId = Guid.NewGuid();
            _mockImageResolver.Setup(x => x.GetPrimaryImagePath(itemId)).Returns("/path/to/nonexistent/image.jpg");

            // Act
            var result = _controller.GetImage(itemId.ToString());

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void GetImage_WithValidImage_ReturnsFileStreamResult()
        {
            // Arrange
            var itemId = Guid.NewGuid();

            // Create a temporary file to represent the image
            var tempImagePath = Path.ChangeExtension(Path.GetTempFileName(), ".jpg");
            File.WriteAllText(tempImagePath, "fake image data");

            _mockImageResolver.Setup(x => x.GetPrimaryImagePath(itemId)).Returns(tempImagePath);

            // Act
            var result = _controller.GetImage(itemId.ToString());

            // Assert
            var fileStreamResult = Assert.IsType<FileStreamResult>(result);
            Assert.Equal("image/jpeg", fileStreamResult.ContentType);

            // Clean up the temporary file
            File.Delete(tempImagePath);
        }
    }
}
