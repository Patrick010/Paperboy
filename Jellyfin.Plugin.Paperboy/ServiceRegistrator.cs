using Jellyfin.Plugin.Paperboy.Emails;
using Jellyfin.Plugin.Paperboy.Services;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using Jellyfin.Plugin.Paperboy.Scanner.JNImageHandler;
using Jellyfin.Plugin.Paperboy.Shared.DATA;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.Paperboy
{
    public class ServiceRegistrator : IPluginServiceRegistrator
    {
        public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
        {
            serviceCollection.AddSingleton<IPaperboyService, PaperboyService>();
            serviceCollection.AddSingleton<IItemImageResolver, ItemImageResolver>();
            serviceCollection.AddSingleton<SQLiteDatabase>();
            serviceCollection.AddSingleton<DataPersistenceService>();
            serviceCollection.AddSingleton<HtmlService>();
            serviceCollection.AddSingleton<Smtp>();
            serviceCollection.AddSingleton<PosterImageHandler>();
        }
    }
}
