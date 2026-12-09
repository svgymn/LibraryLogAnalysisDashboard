using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Business.Services;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Tests.Fakes;

namespace LibrayManagementApi.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly InMemoryRepository<USERS> _users = new();
        private readonly Pbkdf2PasswordHasher _hasher = new();
        private readonly FakeLogService _log = new();
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _service = new AuthService(_users, _hasher, _log);
            _users.Insert(new USERS { USERNAME = "admin", ROLE = UserRole.Admin, PASSWORD = _hasher.Hash("Admin123!") });
            _users.Insert(new USERS { USERNAME = "kapali", ROLE = UserRole.Librarian, PASSWORD = _hasher.Hash("Kapali1234"), ISDISABLED = true });
            _users.Insert(new USERS { USERNAME = "uye", ROLE = UserRole.Member, PASSWORD = _hasher.Hash("Uye12345") });
        }

        [Fact]
        public async Task Dogru_bilgilerle_giris_yapilir_ve_loglanir()
        {
            var result = await _service.ValidateAsync("admin", "Admin123!");

            Assert.True(result.Success);
            Assert.Equal(EventType.Login, _log.Written.Last().EVENTTYPE);
        }

        [Theory]
        [InlineData("admin", "yanlis")]
        [InlineData("olmayan", "Admin123!")]
        [InlineData("kapali", "Kapali1234")]
        [InlineData("uye", "Uye12345")]
        public async Task Yanlis_sifre_aktif_olmayan_hesap_ve_uye_giris_yapamaz(string username, string password)
        {
            var result = await _service.ValidateAsync(username, password);

            Assert.False(result.Success);
            Assert.Equal(EventType.LoginFailed, _log.Written.Last().EVENTTYPE);
        }
    }
}
