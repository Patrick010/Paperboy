#pragma warning disable 1591, SYSLIB0014, CA1002, CS0162
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Shared.Entities;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Extensions;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Scanner
{
    /// <inheritdoc />
    public class PosterImageHandler
    {
        private readonly ILogger<PosterImageHandler> _logger;
        private readonly IConfigurationManager _configManager;
        private PluginConfiguration? _config;

        public PosterImageHandler(ILogger<PosterImageHandler> logger, IConfigurationManager configManager)
        {
            _logger = logger;
            _configManager = configManager;
        }

        private PluginConfiguration GetConfig()
        {
            if (_config != null)
            {
                return _config;
            }

            try
            {
                _config = _configManager.GetConfiguration<PluginConfiguration>("Paperboy");
            }
            catch (ResourceNotFoundException)
            {
                _logger.LogWarning("Paperboy configuration not found. Using default configuration.");
                _config = new PluginConfiguration();
            }

            return _config ??= new PluginConfiguration();
        }

        public string FetchImagePoster(JsonFileObj item)
        {
            var config = GetConfig();
            var host = config.Hostname.TrimEnd('/');
            return $"{host}/Paperboy/Image?id={item.ItemID}";
        }
    }
}