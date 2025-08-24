using System;
using System.IO;
using System.Threading.Tasks;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MediaBrowser.Model.Entities;
using Microsoft.AspNetCore.StaticFiles;
using Jellyfin.Plugin.Paperboy.Services;

namespace Jellyfin.Plugin.Paperboy.Controllers
{
    [ApiController]
    [Route("Paperboy/Image")]
    public class ImageProxyController : ControllerBase
    {
        private readonly IItemImageResolver _imageResolver;
        private readonly ILogger<ImageProxyController> _logger;
        private readonly FileExtensionContentTypeProvider _contentTypeProvider;

        public ImageProxyController(IItemImageResolver imageResolver, ILogger<ImageProxyController> logger)
        {
            _imageResolver = imageResolver;
            _logger = logger;
            _contentTypeProvider = new FileExtensionContentTypeProvider();
        }

        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public ActionResult GetImage([FromQuery] string id)
        {
            if (string.IsNullOrEmpty(id))
            {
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
