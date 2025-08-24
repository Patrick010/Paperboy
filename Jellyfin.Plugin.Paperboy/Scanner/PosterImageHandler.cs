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
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Scripts.SCRAPER;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
// using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;

public class PosterImageHandler
{
    private readonly PluginConfiguration _config;
    private readonly Logger _logger;

    public PosterImageHandler(PluginConfiguration config, Logger logger)
    {
        _logger = logger;
        _config = config;
    }

    public string FetchImagePoster(JsonFileObj item)
    {
        // Check which config option for posters are selected
        _logger.Debug($"HOSTING TYPE: {_config.PHType}");
        switch (_config.PHType)
        {
            case "JfHosting":
                return $"{_config.Hostname}/Items/{item.ItemID}/Images/Primary";
            case "PaperboyProxy":
                return $"/Paperboy/Image?id={item.ItemID}";
            default:
                return "Something Went Wrong";
        }
    }
}