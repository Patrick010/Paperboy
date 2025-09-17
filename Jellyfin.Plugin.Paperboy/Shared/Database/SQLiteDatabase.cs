#pragma warning disable 1591, CA1304
using System;
using System.Collections.Generic;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Extensions;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy.Shared.Database;

public class SQLiteDatabase : IDisposable
{
    private readonly IConfigurationManager _configManager;
    private readonly ILogger<SQLiteDatabase> _logger;
    private PluginConfiguration? _config;
    private SqliteConnection? _db;

    public SQLiteDatabase(IConfigurationManager configManager, ILogger<SQLiteDatabase> logger)
    {
        _configManager = configManager;
        _logger = logger;
    }

    private PluginConfiguration GetConfig()
    {
        if (_config != null)
            return _config;

        try
        {
            _config = _configManager.GetConfiguration<PluginConfiguration>(Jellyfin.Plugin.Paperboy.Shared.Constants.ConfigurationKey);
        }
        catch (ResourceNotFoundException)
        {
            _logger.LogWarning("Paperboy configuration not found. Using default configuration.");
            _config = new PluginConfiguration();
        }

        return _config ?? new PluginConfiguration();
    }

    private string GetDbFilePath()
    {
        var config = GetConfig();
        return Path.Combine(config.DataPath, config.DbFileName);
    }

    public void CreateConnection()
    {
        var dbFilePath = GetDbFilePath();
        _logger.LogDebug("Opening Database: {Path}", dbFilePath);
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = dbFilePath,
            Mode = SqliteOpenMode.ReadWriteCreate
        }.ToString();
        _db = new SqliteConnection(connectionString);
        _db.Open();
        InitDatabase();
    }

    private void InitDatabase()
    {
        _logger.LogDebug("Initializing database schema...");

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

        _logger.LogDebug("Database schema initialized.");
    }

    public IEnumerable<object[]> Query(string query, params SqliteParameter[] parameters)
    {
        _logger.LogDebug("Running Query: {Query}", query);
        if (_db == null)
        {
            _logger.LogWarning("Query attempted on a null database connection.");
            yield break;
        }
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
        _logger.LogDebug("Executing SQL Statement: {Query}", query);
        if (_db == null)
        {
            _logger.LogWarning("ExecuteSQL attempted on a null database connection.");
            return;
        }
        using (var command = _db.CreateCommand())
        {
            command.CommandText = query;
            command.Parameters.AddRange(parameters);
            command.ExecuteNonQuery();
        }
    }

    public void CloseConnection()
    {
        _logger.LogDebug("Closing Database Connection");
        _db?.Close();
        _db?.Dispose();
    }

    public void DeleteDatabase()
    {
        var dbFilePath = GetDbFilePath();
        CloseConnection();
        if (File.Exists(dbFilePath))
        {
            _logger.LogInformation("Deleting database file: {Path}", dbFilePath);
            File.Delete(dbFilePath);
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