using System;

namespace Jellyfin.Plugin.Paperboy.Services
{
    /// <summary>
    /// An interface for resolving item images.
    /// </summary>
    public interface IItemImageResolver
    {
        /// <summary>
        /// Gets the primary image path for an item.
        /// </summary>
        /// <param name="itemId">The item id.</param>
        /// <returns>The primary image path.</returns>
        string GetPrimaryImagePath(Guid itemId);
    }
}
