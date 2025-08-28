using System;
using Jellyfin.Plugin.Paperboy.Exceptions;
using Jellyfin.Plugin.Paperboy.LOGGER;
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

        public bool IsItemScanned(string itemPath)
        {
            try
            {
                var sanitizedPath = SanitizeDbItem(itemPath);
                var query = $"SELECT COUNT(*) FROM ScannedItems WHERE ItemPath = {sanitizedPath};";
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
                throw new DatabaseException($"Failed to query ScannedItems for path {itemPath}.", e);
            }
        }

        public void MarkItemAsScanned(string itemId, string itemPath)
        {
            try
            {
                var sanitizedId = SanitizeDbItem(itemId);
                var sanitizedPath = SanitizeDbItem(itemPath);

                var sql = $"INSERT OR IGNORE INTO ScannedItems (ItemId, ItemPath) VALUES ({sanitizedId}, {sanitizedPath});";

                _db.ExecuteSQL(sql);
            }
            catch (Exception e)
            {
                throw new DatabaseException($"Failed to save item {itemId} to database.", e);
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
