using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.LOGGER;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.Paperboy;

/// <summary>
/// The main plugin.
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    /// <summary>
    /// Gets the current plugin instance.
    /// </summary>
    public static Plugin? Instance { get; private set; }

    /// <summary>
    /// Gets the logger.
    /// </summary>
    public Logger Logger { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Plugin"/> class.
    /// </summary>
    /// <param name="applicationPaths">Instance of the <see cref="IApplicationPaths"/> interface.</param>
    /// <param name="xmlSerializer">Instance of the <see cref="IXmlSerializer"/> interface.</param>
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;

        void SetConfigPaths(IApplicationPaths dataPaths)
        {
            // custom code
            // IApplication Paths
            PluginConfiguration config = Plugin.Instance!.Configuration;
            config.DataPath = dataPaths.DataPath;
            config.TempDirectory = dataPaths.TempDirectory;
            config.PluginsPath = dataPaths.PluginsPath;
            config.ProgramDataPath = dataPaths.ProgramDataPath;
            config.ProgramSystemPath = dataPaths.ProgramSystemPath;
            config.SystemConfigurationFilePath = dataPaths.SystemConfigurationFilePath;
            config.LogDirectoryPath = dataPaths.LogDirectoryPath;

            // Custom Paths
            config.PaperboyDir = $"{config.TempDirectory}/Paperboy/";
        }

        SetConfigPaths(applicationPaths);
        Logger = new Logger(this.Configuration);
    }

    /// <inheritdoc />
    public override string Name => "Paperboy";

    /// <inheritdoc />
    public override Guid Id => Guid.Parse("60f478ab-2dd6-4ea0-af10-04d033f75979");

    /// <inheritdoc />
    public IEnumerable<PluginPageInfo> GetPages()
    {
        return new[]
        {
            new PluginPageInfo
            {
                Name = this.Name,
                EmbeddedResourcePath = string.Format(CultureInfo.InvariantCulture, "{0}.Configuration.configPage.html", GetType().Namespace)
            }
        };
    }
}
