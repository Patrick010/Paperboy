#pragma warning disable 1591, CA1304
using System;
using System.Collections.Generic;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using Jellyfin.Plugin.Paperboy.Scripts.ENTITIES;
using MediaBrowser.Common.Configuration;
using SQLitePCL;
using SQLitePCL.pretty;

namespace Jellyfin.Plugin.Paperboy.Shared.DATA;

public class SQLiteDatabase
    {
        private readonly PluginConfiguration _config;
        private readonly string _dbFilePath;
        private readonly string _dbLockPath;
        private readonly Logger _logger;
        private SQLiteDatabaseConnection? _db;

        public SQLiteDatabase(PluginConfiguration config, Logger logger)
        {
            _logger = logger;
            _config = config;

            // These are static and should only be configured once.
            raw.sqlite3_config(raw.SQLITE_CONFIG_MEMSTATUS, 0);
            raw.sqlite3_config(raw.SQLITE_CONFIG_MULTITHREAD, 1);
            raw.sqlite3_enable_shared_cache(1);

            ThreadSafeMode = raw.sqlite3_threadsafe();
            _dbFilePath = Path.Combine(config.DataPath, config.DbFileName);
            _dbLockPath = _dbFilePath + ".lock";
        }

        internal static int ThreadSafeMode { get; set; }

        public void CreateConnection()
        {
            if (!File.Exists(_dbLockPath)) // Database is not locked
            {
                _logger.Debug("Opening Database: " + _dbFilePath);
                _db = SQLite3.Open(_dbFilePath);
                File.WriteAllText(_dbLockPath, string.Empty);
                InitDatabaase();
            }
            else
            {
                _logger.Debug("Database lock file shows database is in use: " + _dbLockPath);
            }

            // Example of looping through query, creating
            // foreach (var row in Query("SELECT * FROM CurrRunData"))
            // {
            //     if (row is not null)
            //     {
            //         JsonFileObj helper = new JsonFileObj();
            //         JsonFileObj newObj = helper.ConvertToObj(row);
            //         logger.Debug("NewObj: " + newObj.Filename);
            //         logger.Debug("Title: " + newObj.Title);
            //         // logger.Debug(row[0]);
            //     }
            // }
        }

        private void InitDatabaase()
        {
            _logger.Debug("Initializing database schema...");

            // Efficient table to track all items ever scanned to prevent re-scanning.
            const string createHistorySql = "CREATE TABLE IF NOT EXISTS ScannedHistory (" +
                                            "ItemId TEXT PRIMARY KEY, " +
                                            "ItemPath TEXT NOT NULL);";
            const string createHistoryIndexSql = "CREATE UNIQUE INDEX IF NOT EXISTS idx_history_itempath ON ScannedHistory (ItemPath);";

            // Table to hold full details of new items waiting for the next newsletter.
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

        public IEnumerable<IReadOnlyList<ResultSetValue>> Query(string query)
        {
            _logger.Debug("Running Query: " + query);
            return _db.Query(query);
        }

        // private IStatement PrepareStatement(string query)
        // {
        //     return _db.PrepareStatement(query);
        // }

        public void ExecuteSQL(string query)
        {
            _logger.Debug("Executing SQL Statement: " + query);
            _db.Execute(query);
        }

        public void CloseConnection()
        {
            if (File.Exists(_dbLockPath)) // Database is locked
            {
                _logger.Debug("Closing Database: " + _dbFilePath);
                _db?.Dispose();
                File.Delete(_dbLockPath);
            }
            else
            {
                _logger.Debug("Database lock file does not exist. Database is not in use: " + _dbLockPath);
            }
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
    }