using System.Collections.Generic;
using Jellyfin.Plugin.Paperboy.Shared.Entities;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    /// <summary>
    /// An interface for a service that builds HTML newsletters.
    /// </summary>
    public interface IHtmlService
    {
        /// <summary>
        /// Builds an HTML newsletter from a list of new items.
        /// </summary>
        /// <param name="newItems">A list of new items to include in the newsletter.</param>
        /// <returns>The HTML content of the newsletter.</returns>
        string BuildNewsletterHtml(List<JsonFileObj> newItems);
    }
}
