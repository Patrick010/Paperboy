#pragma warning disable 1591
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Jellyfin.Plugin.Paperboy.Shared.Entities
{
    public class JsonFileObj
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JsonFileObj"/> class.
        /// </summary>
        public JsonFileObj()
        {
            Filename = string.Empty;
            Title = string.Empty;
            Season = 0;
            Episode = 0;
            SeriesOverview = string.Empty;
            ImageURL = string.Empty;
            ItemID = string.Empty;
            PosterPath = string.Empty;
            Type = string.Empty;
            PremiereYear = string.Empty;
            RunTime = 0;
            OfficialRating = string.Empty;
            CommunityRating = 0.0f;
        }

        public string Filename { get; set; }

        public string Title { get; set; }

        public int Season { get; set; }

        public int Episode { get; set; }

        public string SeriesOverview { get; set; }

        public string ImageURL { get; set; }

        public string ItemID { get; set; }

        public string PosterPath { get; set; }

        public string Type { get; set; }

        public string PremiereYear { get; set; }

        public int RunTime { get; set; }

        public string OfficialRating { get; set; }

        public float? CommunityRating { get; set; }

        public JsonFileObj ConvertToObj(object[] row)
        {
            JsonFileObj obj = new JsonFileObj()
            {
                Filename = row[0]?.ToString() ?? string.Empty,
                Title = row[1]?.ToString() ?? string.Empty,
                Season = Convert.ToInt32(row[2], CultureInfo.InvariantCulture),
                Episode = Convert.ToInt32(row[3], CultureInfo.InvariantCulture),
                SeriesOverview = row[4]?.ToString() ?? string.Empty,
                ImageURL = row[5]?.ToString() ?? string.Empty,
                ItemID = row[6]?.ToString() ?? string.Empty,
                PosterPath = row[7]?.ToString() ?? string.Empty,
                Type = row[8]?.ToString() ?? string.Empty,
                PremiereYear = row[9]?.ToString() ?? string.Empty,
                RunTime = row[10] == DBNull.Value ? 0 : Convert.ToInt32(row[10], CultureInfo.InvariantCulture),
                OfficialRating = row[11]?.ToString() ?? string.Empty,
                CommunityRating = row[12] == DBNull.Value ? 0.0f : Convert.ToSingle(row[12], CultureInfo.InvariantCulture)
            };

            return obj;
        }

        public Dictionary<string, object?> GetReplaceDict()
        {
            Dictionary<string, object?> item_dict = new Dictionary<string, object?>();
            item_dict.Add("{Filename}", this.Filename);
            item_dict.Add("{Title}", this.Title);
            item_dict.Add("{Season}", this.Season);
            item_dict.Add("{Episode}", this.Episode);
            item_dict.Add("{SeriesOverview}", this.SeriesOverview);
            item_dict.Add("{ImageURL}", this.ImageURL);
            item_dict.Add("{ItemID}", this.ItemID);
            item_dict.Add("{PosterPath}", this.PosterPath);
            item_dict.Add("{Type}", this.Type);
            item_dict.Add("{PremiereYear}", this.PremiereYear);
            item_dict.Add("{RunTime}", this.RunTime);
            item_dict.Add("{OfficialRating}", this.OfficialRating);
            item_dict!.Add("{CommunityRating}", this.CommunityRating);

            return item_dict;
        }
    }
}