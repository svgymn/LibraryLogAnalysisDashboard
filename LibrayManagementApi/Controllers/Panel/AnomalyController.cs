using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Models;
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

        /// <summary>
        /// Panelin "yeni uyarı" rozeti ve ekran bildirimleri bu adresi yarım dakikada bir çağırır.
        /// Bilerek /api altında değil: /api istekleri loglandığı için her yoklama bir log kaydı üretirdi.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Latest(int afterId = 0)
        {
            var result = await _anomalyService.GetSinceAsync(afterId);

            return Json(new
            {
                latestId = result.LatestId,
                newCount = result.NewCount,
                items = result.Items.Select(a => new
                {
                    id = a.ID,
                    rule = UiText.Rule(a.RULENAME),
                    severity = UiText.Severity(a.SEVERITY),
                    isHigh = a.SEVERITY == AnomalySeverity.High,
                    description = a.DESCRIPTION,
                    detectedAt = a.DETECTEDAT.ToString("dd.MM.yyyy HH:mm"),
                    url = Url.Action(nameof(Detail), new { id = a.ID })
                })
            });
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
