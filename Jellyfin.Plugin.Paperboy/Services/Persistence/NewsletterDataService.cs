using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using System.Globalization;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Newtonsoft.Json;

namespace Jellyfin.Plugin.Paperboy.Services.Persistence
{
    public class NewsletterDataService
    {
        private readonly SQLiteDatabase _db;
        private readonly Logger _logger;
        private readonly JsonFileObj _jsonHelper;

        public NewsletterDataService(SQLiteDatabase db, Logger logger, JsonFileObj jsonHelper)
        {
            _db = db;
            _logger = logger;
            _jsonHelper = jsonHelper;
        }

        public virtual List<JsonFileObj> GetNewsletterItems()
        {
            var items = new List<JsonFileObj>();
            _db.CreateConnection();
            try
            {
                foreach (var row in _db.Query("SELECT * FROM CurrPaperboyData;"))
                {
                    if (row != null)
                    {
                        items.Add(_jsonHelper.ConvertToObj(row));
                    }
                }
            }
            finally
            {
                _db.CloseConnection();
            }
            return items;
        }

        public virtual string GetSeriesSummary(JsonFileObj seriesItem)
        {
            var seriesDetails = new List<JnDetailsJson>();
            _db.CreateConnection();
            try
            {
                 foreach (var row in _db.Query($"SELECT * FROM CurrPaperboyData WHERE Title='{seriesItem.Title.Replace("'", "''")}';"))
                {
                    if (row != null)
                    {
                        var itemObj = _jsonHelper.ConvertToObj(row);
                        seriesDetails.Add(new JnDetailsJson { Title = itemObj.Title, Season = itemObj.Season, Episode = itemObj.Episode });
                    }
                }
            }
            finally
            {
                _db.CloseConnection();
            }

            var groupedSeasons = seriesDetails.GroupBy(d => d.Season).OrderBy(g => g.Key);
            var seasonSummaries = new List<string>();

            foreach (var seasonGroup in groupedSeasons)
            {
                var episodes = seasonGroup.Select(e => e.Episode).OrderBy(e => e).ToList();
                if (episodes.Count == 0) continue;

                var episodeRanges = new List<string>();
                if (episodes.Count > 0)
                {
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
                }
                seasonSummaries.Add($"Season {seasonGroup.Key} - Eps. {string.Join(", ", episodeRanges)}");
            }
            return string.Join("<br>", seasonSummaries);
        }

        public bool IsReadyToSend()
        {
            _db.CreateConnection();
            try
            {
                foreach (var row in _db.Query("SELECT COUNT(*) FROM CurrPaperboyData;"))
                {
                    if (row != null && int.Parse(row[0].ToString(), CultureInfo.CurrentCulture) > 0)
                    {
                        return true;
                    }
                }
            }
            finally
            {
                _db.CloseConnection();
            }
            return false;
        }
    }
}
