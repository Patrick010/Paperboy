using System.Collections.Generic;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Shared.Dtos;

namespace Jellyfin.Plugin.Paperboy.Services
{
    public interface IPaperboyService
    {
        IEnumerable<LibraryDto> GetLibraries();
        Task<string> CatchUp();
        Task GenerateRandom10();
    }
}
