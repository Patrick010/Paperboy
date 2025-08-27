using System;

namespace Jellyfin.Plugin.Paperboy.Services
{
    /// <summary>
    /// An interface for resolving an item's primary image path.
    /// </summary>
    public interface IItemImageResolver
    {
        /// <summary>
        /// Gets the primary image path for a given item ID.
        /// </summary>
        /// <param name="itemId">The item ID.</param>
        /// <returns>The image path, or null if not found.</returns>
        string? GetPrimaryImagePath(Guid itemId);
    }
}
