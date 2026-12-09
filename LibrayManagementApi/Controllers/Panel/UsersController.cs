using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibrayManagementApi.Controllers.Panel
{
    /// <summary>
    /// Kullanıcı yönetimi ekranı (rol yönetimi). Yalnızca Admin.
    /// Kuralların hepsi Business katmanındaki IUserService'te; controller sadece ekranla servis arasında aracı.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        private string CurrentUserName => User.Identity?.Name ?? "bilinmiyor";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await BuildPageAsync(new CreateUserViewModel()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "NewUser")] CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(nameof(Index), await BuildPageAsync(model));

            var result = await _userService.CreateAsync(model.Username, model.Email ?? string.Empty, model.Password, model.Role, CurrentUserName);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                model.Password = string.Empty;
                return View(nameof(Index), await BuildPageAsync(model));
            }

            return Done(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, UserRole role) =>
            Done(await _userService.ChangeRoleAsync(id, role, CurrentUserId, CurrentUserName));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDisabled(int id, bool disabled) =>
            Done(await _userService.SetDisabledAsync(id, disabled, CurrentUserId, CurrentUserName));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string newPassword) =>
            Done(await _userService.ResetPasswordAsync(id, newPassword, CurrentUserName));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) =>
            Done(await _userService.DeleteAsync(id, CurrentUserId, CurrentUserName));

        private async Task<UsersPageViewModel> BuildPageAsync(CreateUserViewModel newUser) => new()
        {
            Users = await _userService.GetPanelUsersAsync(),
            CurrentUserId = CurrentUserId,
            NewUser = newUser
        };

        /// <summary>İşlem sonucunu bir sonraki sayfada gösterip listeye döner (Post/Redirect/Get).</summary>
        private IActionResult Done(OperationResult result)
        {
            TempData[result.Success ? "Message" : "Error"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
