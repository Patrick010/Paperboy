using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Scanner;
using Jellyfin.Plugin.Paperboy.Services;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.Database;
using MediaBrowser.Common.Configuration;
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
            serviceCollection.AddSingleton<IPaperboyService>(s => new PaperboyService(
                s.GetRequiredService<ILibraryManager>(),
                s.GetRequiredService<DataPersistenceService>(),
                s.GetRequiredService<ILogger<PaperboyService>>(),
                s.GetRequiredService<PosterImageHandler>(),
                s.GetRequiredService<IConfigurationManager>(),
                s.GetRequiredService<Scraper>()));

            serviceCollection.AddSingleton<IItemImageResolver, ItemImageResolver>();

            serviceCollection.AddSingleton(s => new SQLiteDatabase(
                s.GetRequiredService<IConfigurationManager>(),
                s.GetRequiredService<ILogger<SQLiteDatabase>>()));

            serviceCollection.AddSingleton<DataPersistenceService>();

            serviceCollection.AddSingleton(s => new HtmlService(
                s.GetRequiredService<IConfigurationManager>(),
                s.GetRequiredService<ILogger<HtmlService>>()));

            serviceCollection.AddSingleton(s => new Smtp(
                s.GetRequiredService<ILogger<Smtp>>(),
                s.GetRequiredService<IConfigurationManager>()));

            serviceCollection.AddSingleton(s => new PosterImageHandler(
                s.GetRequiredService<ILogger<PosterImageHandler>>(),
                s.GetRequiredService<IConfigurationManager>()));

            serviceCollection.AddSingleton(s => new Scraper(
                s.GetRequiredService<ILibraryManager>(),
                s.GetRequiredService<DataPersistenceService>(),
                s.GetRequiredService<PosterImageHandler>(),
                s.GetRequiredService<ILogger<Scraper>>(),
                s.GetRequiredService<IConfigurationManager>()));
        }
    }
}
