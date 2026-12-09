using LibrayManagementApi.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Api
{
    [Route("api/anomalies")]
    [ApiController]
    [Authorize]
    public class AnomalyApiController : ControllerBase
    {
        private readonly IAnomalyService _anomalyService;
        private readonly IAnomalyDetector _detector;

        public AnomalyApiController(IAnomalyService anomalyService, IAnomalyDetector detector)
        {
            _anomalyService = anomalyService;
            _detector = detector;
        }

        [HttpGet]
        public async Task<IActionResult> List(int page = 1, int pageSize = 25)
        {
            return Ok(await _anomalyService.ListAsync(page, pageSize));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Detail(int id)
        {
            var detail = await _anomalyService.GetDetailAsync(id);
            return detail == null ? NotFound() : Ok(detail);
        }

        /// <summary>Tüm kuralları çalıştırır. Yalnızca Admin.</summary>
        [HttpPost("analyze")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Analyze()
        {
            return Ok(await _detector.RunAsync());
        }
    }
}
