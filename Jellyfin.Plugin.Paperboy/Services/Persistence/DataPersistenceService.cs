using System;
using System.Collections.Generic;
using System.Globalization;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.Shared.Database;
using Jellyfin.Plugin.Paperboy.Shared.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Services.Persistence
{
    /// <summary>
    /// A service that handles data persistence.
    /// </summary>
    public class DataPersistenceService
    {
        private readonly SQLiteDatabase _db;
        private readonly ILogger<DataPersistenceService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPersistenceService"/> class.
        /// </summary>
        /// <param name="db">The database.</param>
        /// <param name="logger">The logger.</param>
        public DataPersistenceService(SQLiteDatabase db, ILogger<DataPersistenceService> logger)
        {
            _db = db;
            _logger = logger;
        }

        /// <summary>
        /// Opens the database connection.
        /// </summary>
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

        /// <summary>
        /// Closes the database connection.
        /// </summary>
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

        /// <summary>
        /// Resets the database.
        /// </summary>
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

        /// <summary>
        /// Checks if an item is in the history.
        /// </summary>
        /// <param name="itemPath">The item path.</param>
        /// <returns><c>true</c> if the item is in the history, <c>false</c> otherwise.</returns>
        public bool IsItemInHistory(string itemPath)
        {
            try
            {
                var query = "SELECT COUNT(*) FROM ScannedHistory WHERE ItemPath = $itemPath;";
                var parameters = new SqliteParameter[] { new SqliteParameter("$itemPath", itemPath) };
                foreach (var row in _db.Query(query, parameters))
                {
                    if (row != null && Convert.ToInt32(row[0], CultureInfo.InvariantCulture) > 0)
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

        /// <summary>
        /// Marks an item as seen in the history.
        /// </summary>
        /// <param name="itemId">The item id.</param>
        /// <param name="itemPath">The item path.</param>
        public void MarkItemInHistory(string itemId, string itemPath)
        {
            try
            {
                var sql = "INSERT OR IGNORE INTO ScannedHistory (ItemId, ItemPath) VALUES ($itemId, $itemPath);";
                var parameters = new SqliteParameter[]
                {
                    new SqliteParameter("$itemId", itemId),
                    new SqliteParameter("$itemPath", itemPath)
                };
                _db.ExecuteSQL(sql, parameters);
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to save item {itemId} to history.", e);
            }
        }

        /// <summary>
        /// Saves an item to the pending newsletter.
        /// </summary>
        /// <param name="item">The item to save.</param>
        public void SaveItemToPending(JsonFileObj item)
        {
            try
            {
                var sql = "INSERT OR IGNORE INTO PendingNewsletter (Filename, Title, Season, Episode, SeriesOverview, ImageURL, ItemID, PosterPath, Type, PremiereYear, RunTime, OfficialRating, CommunityRating) " +
                          "VALUES ($Filename, $Title, $Season, $Episode, $SeriesOverview, $ImageURL, $ItemID, $PosterPath, $Type, $PremiereYear, $RunTime, $OfficialRating, $CommunityRating);";
                var parameters = new SqliteParameter[]
                {
                    new SqliteParameter("$Filename", item.Filename),
                    new SqliteParameter("$Title", item.Title),
                    new SqliteParameter("$Season", item.Season),
                    new SqliteParameter("$Episode", item.Episode),
                    new SqliteParameter("$SeriesOverview", item.SeriesOverview),
                    new SqliteParameter("$ImageURL", item.ImageURL),
                    new SqliteParameter("$ItemID", item.ItemID),
                    new SqliteParameter("$PosterPath", item.PosterPath),
                    new SqliteParameter("$Type", item.Type),
                    new SqliteParameter("$PremiereYear", item.PremiereYear),
                    new SqliteParameter("$RunTime", item.RunTime),
                    new SqliteParameter("$OfficialRating", item.OfficialRating),
                    new SqliteParameter("$CommunityRating", item.CommunityRating ?? (object)DBNull.Value)
                };
                _db.ExecuteSQL(sql, parameters);
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to save item {item.Filename} to pending newsletter.", e);
            }
        }

        /// <summary>
        /// Gets the pending newsletter items.
        /// </summary>
        /// <returns>A list of pending newsletter items.</returns>
        public List<JsonFileObj> GetPendingNewsletterItems()
        {
            var items = new List<JsonFileObj>();
            var jsonHelper = new JsonFileObj();
            try
            {
                foreach (var row in _db.Query("SELECT * FROM PendingNewsletter;", new SqliteParameter[0]))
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

        /// <summary>
        /// Clears the pending newsletter.
        /// </summary>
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
    }
}
