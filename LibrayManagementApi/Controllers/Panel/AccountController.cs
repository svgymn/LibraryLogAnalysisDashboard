using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibrayManagementApi.Controllers.Panel
{
    /// <summary>Giriş ve çıkış (G1). Doğrulama işini Business katmanındaki IAuthService yapar.</summary>
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.ValidateAsync(model.Username, model.Password);
            if (!result.Success || result.User == null)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Giriş yapılamadı.");
                model.Password = string.Empty;
                return View(model);
            }

            // Cookie'ye yazılacak bilgiler: kullanıcı adı ve rol. [Authorize(Roles = "Admin")] rolü buradan okur.
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, result.User.ID.ToString()),
                new(ClaimTypes.Name, result.User.USERNAME),
                new(ClaimTypes.Role, result.User.ROLE.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync(User.Identity?.Name ?? "bilinmiyor");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied() => View();
    }
}
