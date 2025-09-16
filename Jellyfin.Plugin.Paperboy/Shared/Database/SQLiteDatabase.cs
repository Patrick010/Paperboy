#pragma warning disable 1591, CA1304
using System;
using System.Collections.Generic;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using Microsoft.Data.Sqlite;

namespace Jellyfin.Plugin.Paperboy.Shared.DATA;

    public class SQLiteDatabase : IDisposable
    {
        private readonly PluginConfiguration _config;
        private readonly string _dbFilePath;
        private readonly Logger _logger;
        private SqliteConnection? _db;

        public SQLiteDatabase(PluginConfiguration config, Logger logger)
        {
            _logger = logger;
            _config = config;
            _dbFilePath = Path.Combine(config.DataPath, config.DbFileName);
        }

        public void CreateConnection()
        {
            _logger.Debug("Opening Database: " + _dbFilePath);
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = _dbFilePath,
                Mode = SqliteOpenMode.ReadWriteCreate
            }.ToString();
            _db = new SqliteConnection(connectionString);
            _db.Open();
            InitDatabase();
        }

        private void InitDatabase()
        {
            _logger.Debug("Initializing database schema...");

            const string createHistorySql = "CREATE TABLE IF NOT EXISTS ScannedHistory (" +
                                            "ItemId TEXT PRIMARY KEY, " +
                                            "ItemPath TEXT NOT NULL);";
            const string createHistoryIndexSql = "CREATE UNIQUE INDEX IF NOT EXISTS idx_history_itempath ON ScannedHistory (ItemPath);";

            const string createPendingSql = "CREATE TABLE IF NOT EXISTS PendingNewsletter (" +
                                            "Filename TEXT NOT NULL," +
                                            "Title TEXT," +
                                            "Season INT," +
                                            "Episode INT," +
                                            "SeriesOverview TEXT," +
                                            "ImageURL TEXT," +
                                            "ItemID TEXT PRIMARY KEY," +
                                            "PosterPath TEXT," +
                                            "Type TEXT," +
                                            "PremiereYear TEXT," +
                                            "RunTime INT," +
                                            "OfficialRating TEXT," +
                                            "CommunityRating REAL);";

            ExecuteSQL(createHistorySql);
            ExecuteSQL(createHistoryIndexSql);
            ExecuteSQL(createPendingSql);

            _logger.Debug("Database schema initialized.");
        }

        public IEnumerable<object[]> Query(string query, params SqliteParameter[] parameters)
        {
            _logger.Debug("Running Query: " + query);
            using (var command = _db.CreateCommand())
            {
                command.CommandText = query;
                command.Parameters.AddRange(parameters);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var values = new object[reader.FieldCount];
                        reader.GetValues(values);
                        yield return values;
                    }
                }
            }
        }

        public void ExecuteSQL(string query, params SqliteParameter[] parameters)
        {
            _logger.Debug("Executing SQL Statement: " + query);
            using (var command = _db.CreateCommand())
            {
                command.CommandText = query;
                command.Parameters.AddRange(parameters);
                command.ExecuteNonQuery();
            }
        }

        public void CloseConnection()
        {
            _logger.Debug("Closing Database: " + _dbFilePath);
            _db?.Close();
            _db?.Dispose();
        }

        public void DeleteDatabase()
        {
            CloseConnection();
            if (File.Exists(_dbFilePath))
            {
                _logger.Info("Deleting database file.");
                File.Delete(_dbFilePath);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                CloseConnection();
            }
        }
    }