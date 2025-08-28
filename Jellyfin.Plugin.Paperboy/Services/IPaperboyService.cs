using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Jellyfin.Plugin.Paperboy.Services
{
    public interface IPaperboyService
    {
        IEnumerable<object> GetLibraries();
        Task<string> CatchUp();
    }
}
