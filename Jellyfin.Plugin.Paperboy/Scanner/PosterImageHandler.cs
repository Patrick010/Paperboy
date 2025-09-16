#pragma warning disable 1591, SYSLIB0014, CA1002, CS0162
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler
{

    public class PosterImageHandler
    {
        private readonly ILogger<PosterImageHandler> _logger;
        private readonly IConfigurationManager _configManager;

        public PosterImageHandler(ILogger<PosterImageHandler> logger, IConfigurationManager configManager)
        {
            _logger = logger;
            _configManager = configManager;
        }

        public string FetchImagePoster(JsonFileObj item)
        {
            var config = _configManager.GetConfiguration<PluginConfiguration>("Jellyfin.Plugin.Paperboy");
            var host = config.Hostname.TrimEnd('/');
            return $"{host}/Paperboy/Image?id={item.ItemID}";
        }
    }
}