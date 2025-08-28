using Jellyfin.Plugin.Paperboy.Controllers;
using Jellyfin.Plugin.Paperboy.Services;
using Jellyfin.Plugin.Paperboy.Services.Persistence;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.Paperboy
{
    public class ServiceRegistrator : IPluginServiceRegistrator
    {
        public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
        {
            serviceCollection.AddSingleton<IItemImageResolver, ItemImageResolver>();
            serviceCollection.AddSingleton<DataPersistenceService>();

            serviceCollection.AddScoped<ConfigController>();
        }
    }
}
