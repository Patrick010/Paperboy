using System.Collections.Generic;
using Jellyfin.Plugin.Paperboy.Shared.Entities;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    public interface IHtmlService
    {
        string BuildNewsletterHtml(List<JsonFileObj> newItems);
    }
}
