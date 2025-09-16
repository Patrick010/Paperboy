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
        private readonly IConfigurationManager _configManager;
        private readonly ILogger<PosterImageHandler> _logger;

        public PosterImageHandler(IConfigurationManager configManager, ILogger<PosterImageHandler> logger)
        {
            _logger = logger;
            _configManager = configManager;
        }

        public string FetchImagePoster(JsonFileObj item)
        {
            var config = (PluginConfiguration)_configManager.GetConfiguration("Jellyfin.Plugin.Paperboy");
            var host = config.Hostname.TrimEnd('/');
            return $"{host}/Paperboy/Image?id={item.ItemID}";
        }
    }
}