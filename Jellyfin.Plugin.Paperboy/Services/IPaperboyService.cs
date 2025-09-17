using System.Collections.Generic;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Shared.Dtos;

namespace Jellyfin.Plugin.Paperboy.Services
{
    /// <summary>
    /// An interface for the Paperboy service.
    /// </summary>
    public interface IPaperboyService
    {
        /// <summary>
        /// Gets the libraries.
        /// </summary>
        /// <returns>A list of libraries.</returns>
        IEnumerable<LibraryDto> GetLibraries();

        /// <summary>
        /// Marks all items in the library as seen.
        /// </summary>
        /// <returns>A <see cref="Task{String}"/> representing the result of the asynchronous operation.</returns>
        Task<string> CatchUp();

        /// <summary>
        /// Generates 10 random items and adds them to the pending newsletter.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        Task GenerateRandom10();
    }
}
