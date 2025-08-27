#pragma warning disable 1591, CA1002, SA1005
using System;
using System.Collections.Generic;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Services.Persistence;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    public class HtmlService
    {
        private readonly PluginConfiguration _config;
        private readonly NewsletterDataService _newsletterDataService;
        private readonly Logger _logger;
        private readonly string _paperboyHTMLFile;

        public HtmlService(NewsletterDataService newsletterDataService, PluginConfiguration config, Logger logger)
        {
            _logger = logger;
            _config = config;
            _newsletterDataService = newsletterDataService;

            var paperboyDir = _config.PaperboyDir;
            Directory.CreateDirectory(paperboyDir);

            if (string.IsNullOrEmpty(_config.PaperboyFileName) || !File.Exists(Path.Combine(paperboyDir, _config.PaperboyFileName)))
            {
                string currDate = DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                _paperboyHTMLFile = Path.Combine(paperboyDir, $"{currDate}_Paperboy.html");
            }
            else
            {
                _paperboyHTMLFile = Path.Combine(paperboyDir, _config.PaperboyFileName);
            }
            _logger.Info($"Paperboy HTML will be saved to: {_paperboyHTMLFile}");
        }

        public string BuildNewsletterHtml()
        {
            var newsletterItems = _newsletterDataService.GetNewsletterItems();
            var builtHTMLString = string.Empty;
            var completedTitles = new HashSet<string>();

            foreach (var item in newsletterItems)
            {
                if (completedTitles.Contains(item.Title))
                {
                    continue;
                }

                // START DEBUGGING HACK
                var imageHandler = new Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler.PosterImageHandler(_config, _logger);
                item.ImageURL = imageHandler.FetchImagePoster(item);
                // END DEBUGGING HACK

                var seaEpsHtml = item.Type == "Series" ? _newsletterDataService.GetSeriesSummary(item) : string.Empty;
                var tmp_entry = _config.Entry;

                foreach (KeyValuePair<string, object?> ele in item.GetReplaceDict())
                {
                    if (ele.Value != null)
                    {
                        tmp_entry = TemplateReplace(tmp_entry, ele.Key, ele.Value);
                    }
                }

                builtHTMLString += tmp_entry.Replace("{SeasonEpsInfo}", seaEpsHtml, StringComparison.Ordinal)
                                            .Replace("{ServerURL}", _config.Hostname, StringComparison.Ordinal);
                completedTitles.Add(item.Title);
            }

            var finalHtml = _config.Body.Replace("{EntryData}", builtHTMLString, StringComparison.Ordinal);

            // Final cleanup and save
            File.WriteAllText(_paperboyHTMLFile, finalHtml);
            _logger.Info("Saving HTML file");

            // This seems like it should belong to the data service or a higher-level orchestrator
            // CopyPaperboyDataToArchive();

            return finalHtml;
        }

        private string TemplateReplace(string htmlObj, string replaceKey, object? replaceValue)
        {
            if (replaceValue is null)
            {
                return htmlObj;
            }

            if (replaceKey == "{RunTime}" && (int)replaceValue == 0)
            {
                return htmlObj;
            }

            return htmlObj.Replace(replaceKey, replaceValue.ToString() ?? string.Empty, StringComparison.Ordinal);
        }
    }
}