using LibrayManagementApi.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Panel
{
    /// <summary>Uyarı listesi ve uyarı detayı (Z6).</summary>
    [Authorize]
    public class AnomalyController : Controller
    {
        private readonly IAnomalyService _anomalyService;

        public AnomalyController(IAnomalyService anomalyService)
        {
            _anomalyService = anomalyService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            return View(await _anomalyService.ListAsync(page, 20));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var detail = await _anomalyService.GetDetailAsync(id);
            if (detail == null)
                return NotFound();

            return View(detail);
        }
    }
}
