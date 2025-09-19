using Jellyfin.Plugin.Paperboy.Configuration;
using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Scanner;
using Jellyfin.Plugin.Paperboy.Services;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Shared.Database;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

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
            serviceCollection.AddScoped<PluginConfiguration>(s => Plugin.Instance.Configuration);

            serviceCollection.AddScoped<IPaperboyService, PaperboyService>();
            serviceCollection.AddScoped<IItemImageResolver, ItemImageResolver>();
            serviceCollection.AddScoped<SQLiteDatabase>();
            serviceCollection.AddScoped<DataPersistenceService>();
            serviceCollection.AddScoped<IHtmlService, HtmlService>();
            serviceCollection.AddScoped<ISmtp, Smtp>();
            serviceCollection.AddScoped<PosterImageHandler>();
            serviceCollection.AddScoped<Scraper>();
        }
    }
}
