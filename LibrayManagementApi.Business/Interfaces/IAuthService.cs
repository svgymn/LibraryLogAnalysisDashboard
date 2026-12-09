using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Interfaces
{
    public class AuthResult
    {
        public bool Success { get; init; }
        public USERS? User { get; init; }
        public string? Error { get; init; }
    }

    public interface IAuthService
    {
        /// <summary>Kullanıcı adı ve şifreyi doğrular; yalnızca Admin ve Librarian panele girebilir (G1, G4).</summary>
        Task<AuthResult> ValidateAsync(string username, string password);

        /// <summary>Çıkışı loglar.</summary>
        Task LogoutAsync(string username);
    }
}
