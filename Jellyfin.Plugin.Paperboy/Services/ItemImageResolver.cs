using System;
using MediaBrowser.Controller.Library;

namespace Jellyfin.Plugin.Paperboy.Services
{
    public class ItemImageResolver : IItemImageResolver
    {
        private readonly ILibraryManager _libraryManager;

        public ItemImageResolver(ILibraryManager libraryManager)
        {
            _libraryManager = libraryManager;
        }

        public string GetPrimaryImagePath(Guid itemId)
        {
            var item = _libraryManager.GetItemById(itemId);
            return item?.PrimaryImagePath;
        }
    }
}
