using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>
    /// Kullanıcı yönetimi. Kurallar:
    /// - Panel kullanıcısı yalnızca Admin ya da Librarian olabilir.
    /// - Kullanıcı adı benzersizdir; şifreler PasswordPolicy'ye uyar ve hash'lenerek saklanır.
    /// - Kimse kendi hesabını silemez, aktif değil yapamaz ya da kendi rolünü değiştiremez.
    /// - Sistemde her zaman en az bir aktif yönetici kalır.
    /// - Her işlem loglanır.
    /// </summary>
    public class UserService : IUserService
    {
        private const string Source = "UserManagement";

        private readonly IGenericRepository<USERS> _users;
        private readonly IPasswordHasher _hasher;
        private readonly ILogService _logService;

        public UserService(IGenericRepository<USERS> users, IPasswordHasher hasher, ILogService logService)
        {
            _users = users;
            _hasher = hasher;
            _logService = logService;
        }

        public async Task<List<USERS>> GetPanelUsersAsync() =>
            (await _users.GetWhere(u => u.ROLE == UserRole.Admin || u.ROLE == UserRole.Librarian))
                .OrderBy(u => u.USERNAME)
                .ToList();

        public async Task<OperationResult> CreateAsync(string username, string email, string password, UserRole role, string actor)
        {
            username = (username ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();

            if (username.Length < 3 || username.Length > 50)
                return OperationResult.Fail("Kullanıcı adı 3–50 karakter olmalı.");
            if (!IsPanelRole(role))
                return OperationResult.Fail("Rol yalnızca Yönetici ya da Kütüphaneci olabilir.");

            var passwordError = PasswordPolicy.Validate(password);
            if (passwordError != null)
                return OperationResult.Fail(passwordError);

            if ((await _users.GetWhere(u => u.USERNAME == username)).Any())
                return OperationResult.Fail($"\"{username}\" kullanıcı adı zaten kullanılıyor.");

            await _users.InsertAsync(new USERS
            {
                USERNAME = username,
                EMAIL = email,
                PHONE = string.Empty,
                PASSWORD = _hasher.Hash(password),
                ROLE = role,
                CREATEDAT = DateTime.Now
            });

            await LogAsync(EventType.Create, $"{actor}, \"{username}\" kullanıcısını {RoleName(role)} olarak ekledi.", actor);
            return OperationResult.Ok($"\"{username}\" eklendi.");
        }

        public async Task<OperationResult> ChangeRoleAsync(int userId, UserRole role, int actorId, string actor)
        {
            if (!IsPanelRole(role))
                return OperationResult.Fail("Rol yalnızca Yönetici ya da Kütüphaneci olabilir.");
            if (userId == actorId)
                return OperationResult.Fail("Kendi rolünüzü değiştiremezsiniz.");

            var user = await FindPanelUserAsync(userId);
            if (user == null)
                return OperationResult.Fail("Kullanıcı bulunamadı.");
            if (user.ROLE == role)
                return OperationResult.Ok("Rol zaten aynı.");

            if (user.ROLE == UserRole.Admin && !user.ISDISABLED && await ActiveAdminCountAsync() <= 1)
                return OperationResult.Fail("Sistemde en az bir aktif yönetici kalmalı.");

            user.ROLE = role;
            await _users.UpdateAsync(user);

            await LogAsync(EventType.Update, $"{actor}, \"{user.USERNAME}\" kullanıcısının rolünü {RoleName(role)} yaptı.", actor);
            return OperationResult.Ok($"\"{user.USERNAME}\" artık {RoleName(role)}.");
        }

        public async Task<OperationResult> SetDisabledAsync(int userId, bool disabled, int actorId, string actor)
        {
            if (userId == actorId && disabled)
                return OperationResult.Fail("Kendi hesabınızı aktif değil yapamazsınız.");

            var user = await FindPanelUserAsync(userId);
            if (user == null)
                return OperationResult.Fail("Kullanıcı bulunamadı.");
            if (user.ISDISABLED == disabled)
                return OperationResult.Ok("Durum zaten aynı.");

            if (disabled && user.ROLE == UserRole.Admin && await ActiveAdminCountAsync() <= 1)
                return OperationResult.Fail("Sistemde en az bir aktif yönetici kalmalı.");

            user.ISDISABLED = disabled;
            await _users.UpdateAsync(user);

            var state = disabled ? "aktif değil" : "aktif";
            await LogAsync(EventType.Update, $"{actor}, \"{user.USERNAME}\" hesabını {state} yaptı.", actor);
            return OperationResult.Ok($"\"{user.USERNAME}\" artık {state}.");
        }

        public async Task<OperationResult> ResetPasswordAsync(int userId, string newPassword, string actor)
        {
            var passwordError = PasswordPolicy.Validate(newPassword);
            if (passwordError != null)
                return OperationResult.Fail(passwordError);

            var user = await FindPanelUserAsync(userId);
            if (user == null)
                return OperationResult.Fail("Kullanıcı bulunamadı.");

            user.PASSWORD = _hasher.Hash(newPassword);
            await _users.UpdateAsync(user);

            await LogAsync(EventType.Update, $"{actor}, \"{user.USERNAME}\" kullanıcısının şifresini sıfırladı.", actor);
            return OperationResult.Ok($"\"{user.USERNAME}\" kullanıcısının şifresi değiştirildi.");
        }

        public async Task<OperationResult> DeleteAsync(int userId, int actorId, string actor)
        {
            if (userId == actorId)
                return OperationResult.Fail("Kendi hesabınızı silemezsiniz.");

            var user = await FindPanelUserAsync(userId);
            if (user == null)
                return OperationResult.Fail("Kullanıcı bulunamadı.");

            if (user.ROLE == UserRole.Admin && !user.ISDISABLED && await ActiveAdminCountAsync() <= 1)
                return OperationResult.Fail("Sistemde en az bir aktif yönetici kalmalı.");

            await _users.DeleteAsync(user.ID);

            await LogAsync(EventType.Delete, $"{actor}, \"{user.USERNAME}\" kullanıcısını sildi.", actor);
            return OperationResult.Ok($"\"{user.USERNAME}\" silindi.");
        }

        public async Task<OperationResult> ChangeOwnPasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user == null)
                return OperationResult.Fail("Kullanıcı bulunamadı.");

            if (!_hasher.Verify(currentPassword ?? string.Empty, user.PASSWORD))
                return OperationResult.Fail("Mevcut şifre hatalı.");

            var passwordError = PasswordPolicy.Validate(newPassword);
            if (passwordError != null)
                return OperationResult.Fail(passwordError);

            if (_hasher.Verify(newPassword, user.PASSWORD))
                return OperationResult.Fail("Yeni şifre eskisiyle aynı olamaz.");

            user.PASSWORD = _hasher.Hash(newPassword);
            await _users.UpdateAsync(user);

            await LogAsync(EventType.Update, $"{user.USERNAME} kendi şifresini değiştirdi.", user.USERNAME);
            return OperationResult.Ok("Şifreniz değiştirildi.");
        }

        private static bool IsPanelRole(UserRole role) => role == UserRole.Admin || role == UserRole.Librarian;

        private static string RoleName(UserRole role) => role == UserRole.Admin ? "Yönetici" : "Kütüphaneci";

        private async Task<USERS?> FindPanelUserAsync(int userId)
        {
            var user = await _users.GetByIdAsync(userId);
            return user != null && IsPanelRole(user.ROLE) ? user : null;
        }

        private async Task<int> ActiveAdminCountAsync() =>
            (await _users.GetWhere(u => u.ROLE == UserRole.Admin && !u.ISDISABLED)).Count();

        private Task LogAsync(EventType type, string message, string actor) =>
            _logService.WriteAsync(LogLevelType.Info, Source, type, message, actor);
    }
}
