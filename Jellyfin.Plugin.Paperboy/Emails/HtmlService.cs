#pragma warning disable 1591, CA1002, SA1005
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Shared.Entities;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Extensions;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    public class HtmlService
    {
        private readonly IConfigurationManager _configManager;
        private readonly ILogger<HtmlService> _logger;
        private PluginConfiguration? _config;

        public HtmlService(IConfigurationManager configManager, ILogger<HtmlService> logger)
        {
            _configManager = configManager;
            _logger = logger;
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

        public string BuildNewsletterHtml(List<JsonFileObj> newItems)
        {
            var config = GetConfig();
            var builtHTMLString = string.Empty;

            var groupedByTitle = newItems.GroupBy(item => item.Title);

            foreach (var group in groupedByTitle)
            {
                var firstItem = group.First(); // Use the first item for common details
                var seaEpsHtml = string.Empty;

                if (firstItem.Type == "Series")
                {
                    seaEpsHtml = GetSeriesSummary(group.ToList());
                }

                var tmp_entry = config.Entry;

                // Use the first item for replacements common to the series/movie
                foreach (KeyValuePair<string, object?> ele in firstItem.GetReplaceDict())
                {
                    if (ele.Value != null)
                    {
                        tmp_entry = TemplateReplace(tmp_entry, ele.Key, ele.Value);
                    }
                }

                // Add the specific episode summary
                var host = config.Hostname.TrimEnd('/');
                builtHTMLString += tmp_entry.Replace("{SeasonEpsInfo}", seaEpsHtml, StringComparison.Ordinal)
                                            .Replace("{ServerURL}", host, StringComparison.Ordinal);
            }

            var finalHtml = config.Body.Replace("{EntryData}", builtHTMLString, StringComparison.Ordinal);

            // Save the final HTML to a file for debugging/archiving
            var paperboyDir = config.PaperboyDir;
            Directory.CreateDirectory(paperboyDir);
            string currDate = DateTime.Today.ToString("yyyy-MM-dd_HH-mm-ss", System.Globalization.CultureInfo.InvariantCulture);
            var paperboyHTMLFile = Path.Combine(paperboyDir, $"{currDate}_Paperboy.html");
            File.WriteAllText(paperboyHTMLFile, finalHtml);
            _logger.LogInformation("Newsletter HTML saved to: {File}", paperboyHTMLFile);

            return finalHtml;
        }

        private string GetSeriesSummary(List<JsonFileObj> seriesItems)
        {
            var groupedSeasons = seriesItems.GroupBy(d => d.Season).OrderBy(g => g.Key);
            var seasonSummaries = new List<string>();

            foreach (var seasonGroup in groupedSeasons)
            {
                var episodes = seasonGroup.Select(e => e.Episode).OrderBy(e => e).Distinct().ToList();
                if (episodes.Count == 0)
                {
                    continue;
                }

                var episodeRanges = new List<string>();
                int startRange = episodes[0];
                int prevEp = episodes[0];

                for (int i = 1; i < episodes.Count; i++)
                {
                    if (episodes[i] != prevEp + 1)
                    {
                        episodeRanges.Add(startRange == prevEp ? $"{startRange}" : $"{startRange}-{prevEp}");
                        startRange = episodes[i];
                    }

                    prevEp = episodes[i];
                }

                episodeRanges.Add(startRange == prevEp ? $"{startRange}" : $"{startRange}-{prevEp}");

                seasonSummaries.Add($"Season {seasonGroup.Key} - Eps. {string.Join(", ", episodeRanges)}");
            }

            return string.Join("<br>", seasonSummaries);
        }

        private string TemplateReplace(string htmlObj, string replaceKey, object replaceValue)
        {
            if (replaceValue is null)
            {
                return htmlObj;
            }

            if (replaceKey == "{RunTime}" && (int)replaceValue == 0)
            {
                return htmlObj;
            }

            return htmlObj.Replace(replaceKey, replaceValue.ToString(), StringComparison.Ordinal);
        }
    }
}