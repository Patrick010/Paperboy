using System.Collections.Generic;
using System.Threading.Tasks;
using Jellyfin.Plugin.Paperboy.Services;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Paperboy.Controllers
{
    [ApiController]
    [Route("Paperboy/Configuration")]
    public class ConfigController : ControllerBase
    {
        private readonly IPaperboyService _paperboyService;

        public ConfigController(IPaperboyService paperboyService)
        {
            _paperboyService = paperboyService;
        }

        [HttpGet("Libraries")]
        public ActionResult<IEnumerable<object>> GetLibraries()
        {
            return Ok(_paperboyService.GetLibraries());
        }

        [HttpPost("CatchUp")]
        public async Task<ActionResult> CatchUp()
        {
            var result = await _paperboyService.CatchUp();
            return Ok(result);
        }
    }
}
