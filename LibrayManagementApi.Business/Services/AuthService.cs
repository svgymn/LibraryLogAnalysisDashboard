using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>Giriş doğrulama (G1, G2, G4). Başarılı ve başarısız girişleri loglar.</summary>
    public class AuthService : IAuthService
    {
        private const string Source = "AccountController";

        private readonly IReadRepository<USERS> _users;
        private readonly IPasswordHasher _hasher;
        private readonly ILogService _logService;

        public AuthService(IReadRepository<USERS> users, IPasswordHasher hasher, ILogService logService)
        {
            _users = users;
            _hasher = hasher;
            _logService = logService;
        }

        public async Task<AuthResult> ValidateAsync(string username, string password)
        {
            username = (username ?? string.Empty).Trim();

            var user = (await _users.GetWhere(u => u.USERNAME == username)).FirstOrDefault();

            if (user == null || !_hasher.Verify(password ?? string.Empty, user.PASSWORD))
            {
                await _logService.WriteAsync(LogLevelType.Warning, Source, EventType.LoginFailed,
                    $"Başarısız giriş denemesi: kullanıcı adı \"{username}\".", username);
                return new AuthResult { Success = false, Error = "Kullanıcı adı veya şifre hatalı." };
            }

            if (user.ISDISABLED)
            {
                await _logService.WriteAsync(LogLevelType.Warning, Source, EventType.LoginFailed,
                    $"Aktif olmayan hesapla giriş denemesi: {username}.", username);
                return new AuthResult { Success = false, Error = "Hesabınız aktif değil. Yöneticiyle görüşün." };
            }

            if (user.ROLE != UserRole.Admin && user.ROLE != UserRole.Librarian)
            {
                await _logService.WriteAsync(LogLevelType.Warning, Source, EventType.LoginFailed,
                    $"Yetkisiz panel girişi denemesi: {username} (rol: {user.ROLE}).", username);
                return new AuthResult { Success = false, Error = "Bu panele yalnızca yönetici ve kütüphaneciler girebilir." };
            }

            await _logService.WriteAsync(LogLevelType.Info, Source, EventType.Login,
                $"{username} panele giriş yaptı.", username);

            return new AuthResult { Success = true, User = user };
        }

        public Task LogoutAsync(string username) =>
            _logService.WriteAsync(LogLevelType.Info, Source, EventType.Logout, $"{username} panelden çıkış yaptı.", username);
    }
}
