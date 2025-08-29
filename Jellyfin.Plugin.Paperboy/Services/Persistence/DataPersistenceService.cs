using System;
using System.Collections.Generic;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Shared.DATA;

namespace Jellyfin.Plugin.Paperboy.Services.Persistence
{
    public class DataPersistenceService
    {
        private readonly SQLiteDatabase _db;
        private readonly Logger _logger;

        public DataPersistenceService(SQLiteDatabase db, Logger logger)
        {
            _db = db;
            _logger = logger;
        }

        public void OpenConnection()
        {
            try
            {
                _db.CreateConnection();
            }
            catch (Exception e)
            {
                throw new DatabaseException("Failed to open database connection.", e);
            }
        }

        public void CloseConnection()
        {
            try
            {
                _db.CloseConnection();
            }
            catch (Exception e)
            {
                throw new DatabaseException("Failed to close database connection.", e);
            }
        }

        public void ResetDatabase()
        {
            try
            {
                _db.DeleteDatabase();
            }
            catch (Exception e)
            {
                throw new DatabaseException("Failed to reset database.", e);
            }
        }

        public bool IsItemInHistory(string itemPath)
        {
            try
            {
                var sanitizedPath = SanitizeDbItem(itemPath);
                var query = $"SELECT COUNT(*) FROM ScannedHistory WHERE ItemPath = {sanitizedPath};";
                foreach (var row in _db.Query(query))
                {
                    if (row != null && row[0].ToInt() > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to query ScannedHistory for path {itemPath}.", e);
            }
        }

        public void MarkItemInHistory(string itemId, string itemPath)
        {
            try
            {
                var sanitizedId = SanitizeDbItem(itemId);
                var sanitizedPath = SanitizeDbItem(itemPath);
                var sql = $"INSERT OR IGNORE INTO ScannedHistory (ItemId, ItemPath) VALUES ({sanitizedId}, {sanitizedPath});";
                _db.ExecuteSQL(sql);
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to save item {itemId} to history.", e);
            }
        }

        public void SaveItemToPending(JsonFileObj item)
        {
            try
            {
                var sql = "INSERT OR IGNORE INTO PendingNewsletter (Filename, Title, Season, Episode, SeriesOverview, ImageURL, ItemID, PosterPath, Type, PremiereYear, RunTime, OfficialRating, CommunityRating) " +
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
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to save item {item.Filename} to pending newsletter.", e);
            }
        }

        public List<JsonFileObj> GetPendingNewsletterItems()
        {
            var items = new List<JsonFileObj>();
            var jsonHelper = new JsonFileObj();
            try
            {
                foreach (var row in _db.Query("SELECT * FROM PendingNewsletter;"))
                {
                    if (row != null)
                    {
                        items.Add(jsonHelper.ConvertToObj(row));
                    }
                }
            }
            catch (Exception e)
            {
                throw new DatabaseException("Failed to retrieve pending newsletter items.", e);
            }
            return items;
        }

        public void ClearPendingNewsletter()
        {
            try
            {
                _db.ExecuteSQL("DELETE FROM PendingNewsletter;");
            }
            catch (Exception e)
            {
                throw new DatabaseException("Failed to clear pending newsletter.", e);
            }
        }

        private string SanitizeDbItem(string unsanitizedString)
        {
            if (string.IsNullOrEmpty(unsanitizedString))
            {
                return "''";
            }
            return "'" + unsanitizedString.Replace("'", "''", StringComparison.Ordinal) + "'";
        }
    }
}
