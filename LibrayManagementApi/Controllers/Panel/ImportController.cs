using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Panel
{
    /// <summary>Dosyadan log aktarma ekranı (Z2). Yalnızca Admin.</summary>
    [Authorize(Roles = "Admin")]
    public class ImportController : Controller
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        private readonly IImportService _importService;

        public ImportController(IImportService importService)
        {
            _importService = importService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ImportViewModel { Parsers = _importService.GetParsers() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxFileSize + 64 * 1024)]
        public async Task<IActionResult> Index(IFormFile? file, LogFileFormat format)
        {
            var model = new ImportViewModel { Parsers = _importService.GetParsers(), SelectedFormat = format };

            if (file == null || file.Length == 0)
            {
                model.Error = "Lütfen bir dosya seçin.";
                return View(model);
            }

            if (file.Length > MaxFileSize)
            {
                model.Error = "Dosya en fazla 5 MB olabilir.";
                return View(model);
            }

            await using var stream = file.OpenReadStream();
            model.Result = await _importService.ImportAsync(stream, file.FileName, format, User.Identity?.Name ?? "bilinmiyor");
            return View(model);
        }
    }
}
