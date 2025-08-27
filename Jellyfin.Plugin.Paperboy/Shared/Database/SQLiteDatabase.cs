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
            if (_db == null && !File.Exists(_dbLockPath)) // Database is not locked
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
            // Filename = string.Empty;
            // Title = string.Empty;
            // Season = 0;
            // Episode = 0;
            // SeriesOverview = string.Empty;
            // ImageURL = string.Empty;
            // ItemID = string.Empty;
            // PosterPath = string.Empty;

            _logger.Debug("Creating Tables...");
            string[] tableNames = { "CurrRunData", "CurrPaperboyData", "ArchivePaperboyData" };
            CreateTables(tableNames);
            _logger.Debug("Done Init of tables");
        }

        private void CreateTables(string[] tables)
        {
            foreach (string table in tables)
            {
                ExecuteSQL("create table if not exists " + table + " (" +
                                "Filename TEXT NOT NULL," +
                                "Title TEXT," +
                                "Season INT," +
                                "Episode INT," +
                                "SeriesOverview TEXT," +
                                "ImageURL TEXT," +
                                "ItemID TEXT," +
                                "PosterPath TEXT," +
                                "Type TEXT," +
                                // "PremiereYear TEXT" +
                                // "RunTime INT" +
                                // "OfficialRating TEXT" +
                                // "CommunityRating REAL" +
                                "PRIMARY KEY (Filename)" +
                            ");");

                // ExecuteSQL("ALTER TABLE " + table + " ADD COLUMN Type TEXT;");
                // _logger.Debug("Altering Table not needed since V0.6.2.0");
                // continue;
                _logger.Info($"Altering DB table: {table}");
                // <TABLE_NAME, DATA_TYPE>
                Dictionary<string, string> new_cols = new Dictionary<string, string>();
                new_cols.Add("PremiereYear", "TEXT");
                new_cols.Add("RunTime", "INT");
                new_cols.Add("OfficialRating", "TEXT");
                new_cols.Add("CommunityRating", "REAL");

                var existingColumns = new HashSet<string>();
                foreach (var row in Query($"PRAGMA table_info({table});"))
                {
                    existingColumns.Add(row[1].ToString());
                }

                foreach (KeyValuePair<string, string> col in new_cols)
                {
                    if (!existingColumns.Contains(col.Key))
                    {
                        try
                        {
                            _logger.Info($"Adding column {col.Key} to table {table}.");
                            ExecuteSQL($"ALTER TABLE {table} ADD COLUMN {col.Key} {col.Value};");
                        }
                        catch (SQLiteException sle)
                        {
                            _logger.Warn(sle);
                        }
                    }
                }
            }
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
                _db = null;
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
            try
            {
                if (File.Exists(_dbFilePath))
                {
                    _logger.Info("Deleting database file.");
                    File.Delete(_dbFilePath);
                }
            }
            catch (IOException e)
            {
                _logger.Error($"Error deleting database file: {e.Message}");
            }
        }
    }