using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Panel
{
    /// <summary>Log arama ekranı (Z3, İ5).</summary>
    [Authorize]
    public class LogController : Controller
    {
        private readonly ILogService _logService;

        public LogController(ILogService logService)
        {
            _logService = logService;
        }

        public async Task<IActionResult> Index([FromQuery] LogSearchFilter filter)
        {
            filter.PageSize = 25;
            var result = await _logService.SearchAsync(filter);
            return View(new LogSearchViewModel { Filter = filter, Result = result });
        }
    }
}
