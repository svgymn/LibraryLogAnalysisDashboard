using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Api
{
    [Route("api/import")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ImportApiController : ControllerBase
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        private readonly IImportService _importService;

        public ImportApiController(IImportService importService)
        {
            _importService = importService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Import(IFormFile file, [FromForm] LogFileFormat format)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Dosya seçilmedi.");

            if (file.Length > MaxFileSize)
                return BadRequest("Dosya en fazla 5 MB olabilir.");

            await using var stream = file.OpenReadStream();
            var result = await _importService.ImportAsync(stream, file.FileName, format, User.Identity?.Name ?? "bilinmiyor");
            return Ok(result);
        }
    }
}
