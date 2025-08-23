#pragma warning disable SA1611, CS0162
using System;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;

namespace Jellyfin.Plugin.Paperboy.LOGGER;

/// <summary>
/// Initializes a new instance of the <see cref="Logger"/> class.
/// </summary>
public class Logger
{
    private readonly PluginConfiguration _config;
    private readonly string _logFile;

    /// <summary>
    /// Initializes a new instance of the <see cref="Logger"/> class.
    /// </summary>
    public Logger(PluginConfiguration configuration)
    {
        _config = configuration;
        _logFile = Path.Combine(_config.LogDirectoryPath, $"{GetDate()}_Paperboy.log");

        if (!Directory.Exists(_config.LogDirectoryPath))
        {
            Directory.CreateDirectory(_config.LogDirectoryPath);
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Debug"/> class.
    /// </summary>
    public void Debug(object msg)
    {
        if (_config.DebugMode)
        {
            Info(msg);
        }
    }

    /// <summary>
    /// Inform info into the logs.
    /// </summary>
    public void Info(object msg)
    {
        Inform(msg, "INFO");
    }

    /// <summary>
    /// Inform warn into the logs.
    /// </summary>
    public void Warn(object msg)
    {
        Inform(msg, "WARN");
    }

    /// <summary>
    /// Inform error into the logs.
    /// </summary>
    public void Error(object msg)
    {
        Inform(msg, "ERR");
    }

    /// <summary>
    /// Inform specific type of warning into the logs.
    /// </summary>
    /// <param name="msg">The message to infrom into the logs.</param>
    /// <param name="type">Type of warning ("ERR", "WARN", "INFO").</param>
    private void Inform(object msg, string type)
    {
        string logMsgPrefix = $"[JNP]: {GetDateTime()} - [{type}] ";
        Console.WriteLine($"{logMsgPrefix}{msg}");
        File.AppendAllText(_logFile, $"{logMsgPrefix}{msg}\n");
    }

    private string GetDateTime()
    {
        return DateTime.Now.ToString("[yyyy-MM-dd] :: [HH:mm:ss]", System.Globalization.CultureInfo.CurrentCulture);
    }

    private string GetDate()
    {
        return DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CurrentCulture);
    }
}