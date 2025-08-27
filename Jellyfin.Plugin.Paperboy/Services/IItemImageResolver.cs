using System;

namespace Jellyfin.Plugin.Paperboy.Services
{
    public interface IItemImageResolver
    {
        string GetPrimaryImagePath(Guid itemId);
    }
}
