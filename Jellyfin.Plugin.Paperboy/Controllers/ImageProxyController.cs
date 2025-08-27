using System;
using System.IO;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Services;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Controllers
{
    /// <summary>
    /// Controller for the image proxy.
    /// </summary>
    [ApiController]
    [Route("Paperboy/Image")]
    public class ImageProxyController : ControllerBase
    {
        private readonly IItemImageResolver _imageResolver;
        private readonly ILogger<ImageProxyController> _logger;
        private readonly FileExtensionContentTypeProvider _contentTypeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageProxyController"/> class.
        /// </summary>
        /// <param name="imageResolver">Instance of the <see cref="IItemImageResolver"/> interface.</param>
        /// <param name="logger">Instance of the <see cref="ILogger"/> interface.</param>
        public ImageProxyController(IItemImageResolver imageResolver, ILogger<ImageProxyController> logger)
        {
            _imageResolver = imageResolver;
            _logger = logger;
            _contentTypeProvider = new FileExtensionContentTypeProvider();
        }

        /// <summary>
        /// Gets an image from the library.
        /// </summary>
        /// <param name="id">The id of the item to get the image for.</param>
        /// <returns>An <see cref="ActionResult"/> with the image stream.</returns>
        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA3003:Review code for file path injection vulnerabilities", Justification = "Input 'id' is parsed as a Guid, which prevents path traversal attacks.")]
        public ActionResult GetImage([FromQuery] string? id)
        {
            _logger.LogInformation("Image proxy request received. Full query string: {QueryString}", HttpContext.Request.QueryString.Value);
            _logger.LogInformation("Attempting to bind id parameter. Received value: {Id}", id);

            if (string.IsNullOrEmpty(id))
            {
                _logger.LogWarning("id parameter was null or empty after model binding.");
                return NotFound();
            }

            var imagePath = _imageResolver.GetPrimaryImagePath(Guid.Parse(id));

            if (string.IsNullOrEmpty(imagePath) || !System.IO.File.Exists(imagePath))
            {
                _logger.LogWarning("Image proxy request failed: Image path not found for item {Id}", id);
                return NotFound();
            }

            if (!_contentTypeProvider.TryGetContentType(imagePath, out var mimeType))
            {
                mimeType = "application/octet-stream";
            }

            var fileStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return new FileStreamResult(fileStream, mimeType);
        }
    }
}
