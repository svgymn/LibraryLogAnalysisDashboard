using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers.Panel
{
    /// <summary>Panelde beklenmeyen bir hata olduğunda gösterilen sayfa (/Error).</summary>
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        public IActionResult Index() => View();
    }
}
