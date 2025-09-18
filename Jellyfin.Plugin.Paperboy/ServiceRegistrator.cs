using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Scanner;
using Jellyfin.Plugin.Paperboy.Services;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.Database;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Extensions;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Paperboy
{
    /// <summary>
    /// Registers the services used by the plugin.
    /// </summary>
    public class ServiceRegistrator : IPluginServiceRegistrator
    {
        /// <inheritdoc />
        public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
        {
            serviceCollection.AddSingleton(s =>
                s.GetRequiredService<IConfigurationManager>().GetConfiguration<PluginConfiguration>("Paperboy")
                ?? new PluginConfiguration());

            serviceCollection.AddSingleton<IPaperboyService, PaperboyService>();
            serviceCollection.AddSingleton<IItemImageResolver, ItemImageResolver>();
            serviceCollection.AddSingleton<SQLiteDatabase>();
            serviceCollection.AddSingleton<DataPersistenceService>();
            serviceCollection.AddSingleton<HtmlService>();
            serviceCollection.AddSingleton<Smtp>();
            serviceCollection.AddSingleton<PosterImageHandler>();
            serviceCollection.AddSingleton<Scraper>();
        }
    }
}
