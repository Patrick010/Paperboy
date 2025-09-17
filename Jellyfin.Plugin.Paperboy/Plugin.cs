using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy
{
    /// <summary>
    /// The main plugin.
    /// </summary>
    public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
    {
        /// <summary>
        /// Gets the current plugin instance.
        /// </summary>
        public static Plugin? Instance { get; private set; }

        private readonly ILogger<Plugin> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="Plugin"/> class.
        /// </summary>
        /// <param name="applicationPaths">Instance of the <see cref="IApplicationPaths"/> interface.</param>
        /// <param name="xmlSerializer">Instance of the <see cref="IXmlSerializer"/> interface.</param>
        /// <param name="logger">Instance of the <see cref="ILogger"/> interface.</param>
        public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer, ILogger<Plugin> logger)
            : base(applicationPaths, xmlSerializer)
        {
            Instance = this;
            _logger = logger;

            var configPath = Path.Combine(applicationPaths.PluginConfigurationsPath, $"{Id.ToString("N")}.xml");
            _logger.LogInformation("Paperboy Plugin initialized. Config directory={ConfigDir}, Config file={ConfigFile}, PluginId={PluginId}",
                applicationPaths.PluginConfigurationsPath,
                configPath,
                Id.ToString("N"));

            SetConfigPaths(applicationPaths);
        }

        private void SetConfigPaths(IApplicationPaths dataPaths)
        {
            Configuration.DataPath = dataPaths.DataPath;
            Configuration.TempDirectory = dataPaths.TempDirectory;
            Configuration.PluginsPath = dataPaths.PluginsPath;
            Configuration.ProgramDataPath = dataPaths.ProgramDataPath;
            Configuration.ProgramSystemPath = dataPaths.ProgramSystemPath;
            Configuration.SystemConfigurationFilePath = dataPaths.SystemConfigurationFilePath;
            Configuration.LogDirectoryPath = dataPaths.LogDirectoryPath;
            Configuration.PaperboyDir = Path.Combine(dataPaths.ProgramDataPath, "Paperboy");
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
                    Name = Name,
                    EmbeddedResourcePath = string.Format(CultureInfo.InvariantCulture, "{0}.Configuration.configPage.html", GetType().Namespace)
                }
            };
        }
    }
}
