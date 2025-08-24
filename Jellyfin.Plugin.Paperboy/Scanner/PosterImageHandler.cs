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
            case "Imgur":
                return UploadToImgur(item.PosterPath);
            case "JfHosting":
                return $"{_config.Hostname}/Items/{item.ItemID}/Images/Primary";
            case "PaperboyProxy":
                return $"/Paperboy/Image?id={item.ItemID}";
            default:
                return "Something Went Wrong";
        }
    }

    private string UploadToImgur(string posterFilePath)
    {
        using WebClient wc = new();

        var values = new NameValueCollection
        {
            { "image", Convert.ToBase64String(File.ReadAllBytes(posterFilePath)) }
        };

        wc.Headers.Add("Authorization", "Client-ID " + _config.ApiKey);

        try
        {
            byte[] response = wc.UploadValues("https://api.imgur.com/3/upload.xml", values);

            string res = System.Text.Encoding.Default.GetString(response);

            _logger.Debug("Imgur Response: " + res);

            _logger.Info("Imgur Uploaded! Link:");
            _logger.Info(res.Split(new[] { "<link>" }, StringSplitOptions.None)[1].Split(new[] { "</link>" }, StringSplitOptions.None)[0]);

            return res.Split(new[] { "<link>" }, StringSplitOptions.None)[1].Split(new[] { "</link>" }, StringSplitOptions.None)[0];
        }
        catch (WebException e)
        {
            _logger.Debug("WebClient Return STATUS: " + e.Status);
            _logger.Debug(e.ToString().Split('(')[1].Split(')')[0]);
            try
            {
                return e.ToString().Split('(')[1].Split(')')[0];
            }
            catch (Exception ex)
            {
                _logger.Error("Error caught while trying to parse webException error: " + ex);
                return "ERR";
            }
        }
    }
}