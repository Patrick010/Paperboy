using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Jellyfin.Plugin.Paperboy.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.Paperboy
{
    /// <summary>
    /// The main plugin.
    /// </summary>
    public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Plugin"/> class.
        /// </summary>
        /// <param name="applicationPaths">Instance of the <see cref="IApplicationPaths"/> interface.</param>
        /// <param name="xmlSerializer">Instance of the <see cref="IXmlSerializer"/> interface.</param>
        public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
            : base(applicationPaths, xmlSerializer)
        {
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
