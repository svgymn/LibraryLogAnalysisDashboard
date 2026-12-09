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
        private readonly IUserService _userService;

        public AccountController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        /// <summary>
        /// Giriş ekranı. Açık bir oturum varsa önce kapatılır; böylece uygulama her başladığında
        /// (launchUrl: Account/Login) giriş ekranı gelir ve bu sayfa "başka kullanıcıyla giriş" için de kullanılabilir.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                await _authService.LogoutAsync(User.Identity.Name ?? "bilinmiyor");
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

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

        /// <summary>Giriş yapmış her kullanıcı kendi şifresini değiştirebilir.</summary>
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
            var result = await _userService.ChangeOwnPasswordAsync(userId, model.CurrentPassword, model.NewPassword);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(new ChangePasswordViewModel());
            }

            TempData["Message"] = result.Message;
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
