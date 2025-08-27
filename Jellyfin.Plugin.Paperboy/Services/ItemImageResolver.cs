using System;
using MediaBrowser.Controller.Library;

namespace Jellyfin.Plugin.Paperboy.Services
{
    /// <summary>
    /// Implements <see cref="IItemImageResolver"/>.
    /// </summary>
    public class ItemImageResolver : IItemImageResolver
    {
        private readonly ILibraryManager _libraryManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="ItemImageResolver"/> class.
        /// </summary>
        /// <param name="libraryManager">The library manager.</param>
        public ItemImageResolver(ILibraryManager libraryManager)
        {
            _libraryManager = libraryManager;
        }

        /// <inheritdoc />
        public string? GetPrimaryImagePath(Guid itemId)
        {
            var item = _libraryManager.GetItemById(itemId);
            return item?.PrimaryImagePath;
        }
    }
}
