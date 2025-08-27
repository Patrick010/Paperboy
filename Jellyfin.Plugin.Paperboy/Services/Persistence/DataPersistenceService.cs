using System;
using System.Globalization;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using SQLitePCL;

namespace Jellyfin.Plugin.Paperboy.Services.Persistence
{
    /// <summary>
    /// A service for persisting and retrieving data from the database.
    /// </summary>
    public class DataPersistenceService
    {
        private readonly SQLiteDatabase _db;
        private readonly Logger _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPersistenceService"/> class.
        /// </summary>
        /// <param name="db">The SQLite database.</param>
        /// <param name="logger">The logger.</param>
        public DataPersistenceService(SQLiteDatabase db, Logger logger)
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
        /// Resets the database by deleting and recreating it.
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
        /// Checks if a file is already in the specified database table.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="fileName">The name of the file.</param>
        /// <returns><c>true</c> if the file is in the database; otherwise, <c>false</c>.</returns>
        public bool IsInDatabase(string tableName, string fileName)
        {
            try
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
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to query table {tableName} for file {fileName}.", e);
            }
        }

        /// <summary>
        /// Saves a media item to the database.
        /// </summary>
        /// <param name="item">The item to save.</param>
        public void SaveItem(JsonFileObj item)
        {
            try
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
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to save item {item.Filename} to database.", e);
            }
        }

        /// <summary>
        /// Copies data from the current run table to the main data table.
        /// </summary>
        public void CopyCurrRunDataToPaperboyData()
        {
            try
            {
                _db.ExecuteSQL("INSERT INTO CurrPaperboyData SELECT * FROM CurrRunData;");
                _db.ExecuteSQL("DELETE FROM CurrRunData;");
            }
            catch (Exception e)
            {
                throw new DatabaseException("Failed to archive newsletter data.", e);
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

        /// <summary>
        /// Finds an existing image URL for a given title to avoid re-uploading.
        /// </summary>
        /// <param name="title">The title to search for.</param>
        /// <returns>The existing image URL, or null if not found.</returns>
        public string? FindImageURL(string title)
        {
            try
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
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to find image URL for title {title}.", e);
            }
        }
    }
}
