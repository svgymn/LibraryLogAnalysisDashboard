using LibrayManagementApi.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Panel
{
    /// <summary>Genel bakış ekranı (Z4) ve analizi başlatma (Z5).</summary>
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ILogService _logService;
        private readonly IAnomalyDetector _detector;

        public DashboardController(ILogService logService, IAnomalyDetector detector)
        {
            _logService = logService;
            _detector = detector;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Rules = _detector.Rules;
            return View(await _logService.GetOverviewAsync());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RunAnalysis()
        {
            var result = await _detector.RunAsync();
            TempData["Message"] = result.CreatedAnomalyCount == 0
                ? $"Analiz tamamlandı: {result.AnalyzedLogCount} kayıt incelendi, yeni uyarı yok."
                : $"Analiz tamamlandı: {result.AnalyzedLogCount} kayıt incelendi, {result.CreatedAnomalyCount} yeni uyarı oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }
}
