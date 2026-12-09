using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Api
{
    /// <summary>Log arama ve genel bakış API'si. Giriş yapmış kullanıcı gerekir.</summary>
    [Route("api/logs")]
    [ApiController]
    [Authorize]
    public class LogApiController : ControllerBase
    {
        private readonly ILogService _logService;

        public LogApiController(ILogService logService)
        {
            _logService = logService;
        }

        /// <summary>Örnek: GET /api/logs?level=3&amp;text=kitap&amp;page=1</summary>
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] LogSearchFilter filter)
        {
            return Ok(await _logService.SearchAsync(filter));
        }

        [HttpGet("overview")]
        public async Task<IActionResult> Overview()
        {
            return Ok(await _logService.GetOverviewAsync());
        }
    }
}
