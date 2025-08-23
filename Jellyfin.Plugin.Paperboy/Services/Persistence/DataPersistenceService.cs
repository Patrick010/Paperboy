using Jellyfin.Plugin.Paperboy.Shared.DATA;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using System.Globalization;
using Jellyfin.Plugin.Paperboy.LOGGER;

namespace Jellyfin.Plugin.Paperboy.Services.Persistence
{
    public class DataPersistenceService
    {
        private readonly SQLiteDatabase _db;
        private readonly Logger _logger;

        public DataPersistenceService()
        {
            _db = new SQLiteDatabase();
            _logger = new Logger();
        }

        public void OpenConnection()
        {
            _db.CreateConnection();
        }

        public void CloseConnection()
        {
            _db.CloseConnection();
        }

        public bool IsInDatabase(string tableName, string fileName)
        {
            var sanitizedFileName = SanitizeDbItem(fileName);
            foreach (var row in _db.Query($"SELECT COUNT(*) FROM {tableName} WHERE Filename={sanitizedFileName};"))
            {
                if (row != null && int.Parse(row[0].ToString(), CultureInfo.CurrentCulture) > 0)
                {
                    _logger.Debug($"{tableName} has {row[0]} entries for {fileName}");
                    return true;
                }
            }
            return false;
        }

        public void SaveItem(JsonFileObj item)
        {
            _logger.Debug("Adding to CurrRunData DB...");
            var sql = "INSERT INTO CurrRunData (Filename, Title, Season, Episode, SeriesOverview, ImageURL, ItemID, PosterPath, Type, PremiereYear, RunTime, OfficialRating, CommunityRating) " +
                      "VALUES (" +
                          $"{SanitizeDbItem(item.Filename)}," +
                          $"{SanitizeDbItem(item.Title)}," +
                          $"{item.Season}," +
                          $"{item.Episode}," +
                          $"{SanitizeDbItem(item.SeriesOverview)}," +
                          $"{SanitizeDbItem(item.ImageURL)}," +
                          $"{SanitizeDbItem(item.ItemID)}," +
                          $"{SanitizeDbItem(item.PosterPath)}," +
                          $"{SanitizeDbItem(item.Type)}," +
                          $"{SanitizeDbItem(item.PremiereYear)}," +
                          $"{item.RunTime}," +
                          $"{SanitizeDbItem(item.OfficialRating)}," +
                          $"{item.CommunityRating ?? 0.0f}" +
                      ");";
            _db.ExecuteSQL(sql);
            _logger.Debug("Complete!");
        }

        public void CopyCurrRunDataToPaperboyData()
        {
            _db.ExecuteSQL("INSERT INTO CurrPaperboyData SELECT * FROM CurrRunData;");
            _db.ExecuteSQL("DELETE FROM CurrRunData;");
        }

        private string SanitizeDbItem(string unsanitizedString)
        {
            if (string.IsNullOrEmpty(unsanitizedString))
            {
                return "''";
            }
            return "'" + unsanitizedString.Replace("'", "''", System.StringComparison.Ordinal) + "'";
        }

        public string FindImageURL(string title)
        {
            var sanitizedTitle = SanitizeDbItem(title);
            var tables = new[] { "CurrRunData", "CurrPaperboyData", "ArchivePaperboyData" };

            foreach (var table in tables)
            {
                var query = $"SELECT ImageURL FROM {table} WHERE Title = {sanitizedTitle} AND ImageURL IS NOT NULL AND ImageURL != '' LIMIT 1";
                foreach (var row in _db.Query(query))
                {
                    if (row != null && row.Count > 0 && row[0].SQLiteType != SQLitePCL.pretty.SQLiteType.Null && !string.IsNullOrEmpty(row[0].ToString()))
                    {
                        var imageUrl = row[0].ToString();
                        _logger.Debug($"Found existing ImageURL in {table} for {title}: {imageUrl}");
                        return imageUrl;
                    }
                }
            }

            return null;
        }
    }
}
