using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Business.Services;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Tests.Fakes;

namespace LibrayManagementApi.Tests.Services
{
    /// <summary>Kullanıcı yönetimi kuralları; bellekteki sahte repository ile, veritabanısız.</summary>
    public class UserServiceTests
    {
        private readonly InMemoryRepository<USERS> _users = new();
        private readonly Pbkdf2PasswordHasher _hasher = new();
        private readonly FakeLogService _log = new();
        private readonly UserService _service;
        private readonly USERS _admin;
        private readonly USERS _librarian;

        public UserServiceTests()
        {
            _service = new UserService(_users, _hasher, _log);
            _admin = Add("admin", UserRole.Admin, "Admin123!");
            _librarian = Add("kutuphaneci", UserRole.Librarian, "Kutuphane123!");
            Add("uye1", UserRole.Member, "Uye12345");
        }

        private USERS Add(string name, UserRole role, string password)
        {
            var u = new USERS { USERNAME = name, ROLE = role, PASSWORD = _hasher.Hash(password) };
            _users.Insert(u);
            return u;
        }

        [Fact]
        public async Task Liste_yalnizca_yonetici_ve_kutuphanecileri_icerir()
        {
            var list = await _service.GetPanelUsersAsync();

            Assert.Equal(2, list.Count);
            Assert.False(list.Any(u => u.ROLE == UserRole.Member));
        }

        [Fact]
        public async Task Yeni_kullanici_hashlenmis_sifreyle_eklenir_ve_loglanir()
        {
            var result = await _service.CreateAsync("ayse", "ayse@x.com", "Sifre1234", UserRole.Librarian, "admin");

            Assert.True(result.Success);
            var ayse = Assert.Single(_users.Items.Where(u => u.USERNAME == "ayse"));
            Assert.True(_hasher.IsHashed(ayse.PASSWORD));
            Assert.True(_hasher.Verify("Sifre1234", ayse.PASSWORD));
            Assert.Equal(EventType.Create, _log.Written.Last().EVENTTYPE);
        }

        [Theory]
        [InlineData("admin", "Sifre1234", "zaten kullanılıyor")]
        [InlineData("ay", "Sifre1234", "3–50 karakter")]
        [InlineData("ayse", "kisa1", "en az 8")]
        [InlineData("ayse", "sadeceharf", "harf ve bir rakam")]
        public async Task Gecersiz_kullanici_eklenmez(string username, string password, string expectedMessagePart)
        {
            var result = await _service.CreateAsync(username, "", password, UserRole.Librarian, "admin");

            Assert.False(result.Success);
            Assert.Contains(expectedMessagePart, result.Message);
            Assert.Equal(3, _users.Items.Count);
        }

        [Fact]
        public async Task Uye_rolunde_panel_kullanicisi_eklenemez()
        {
            var result = await _service.CreateAsync("ayse", "", "Sifre1234", UserRole.Member, "admin");

            Assert.False(result.Success);
        }

        [Fact]
        public async Task Kendi_hesabini_silemez_aktif_degil_yapamaz_rolunu_degistiremez()
        {
            Assert.False((await _service.DeleteAsync(_admin.ID, _admin.ID, "admin")).Success);
            Assert.False((await _service.SetDisabledAsync(_admin.ID, true, _admin.ID, "admin")).Success);
            Assert.False((await _service.ChangeRoleAsync(_admin.ID, UserRole.Librarian, _admin.ID, "admin")).Success);
        }

        [Fact]
        public async Task Son_aktif_yonetici_korunur()
        {
            // Başka bir yönetici, tek aktif yönetici olan "admin"i aktif değil yapmaya ya da silmeye çalışırsa engellenir.
            var other = Add("yonetici2", UserRole.Admin, "Yonetici123");
            await _service.SetDisabledAsync(other.ID, true, _admin.ID, "admin"); // artık tek aktif yönetici admin

            Assert.False((await _service.SetDisabledAsync(_admin.ID, true, other.ID, "yonetici2")).Success);
            Assert.False((await _service.DeleteAsync(_admin.ID, other.ID, "yonetici2")).Success);
            Assert.False((await _service.ChangeRoleAsync(_admin.ID, UserRole.Librarian, other.ID, "yonetici2")).Success);
        }

        [Fact]
        public async Task Kutuphaneci_aktif_degil_yapilip_tekrar_aktif_yapilabilir()
        {
            Assert.True((await _service.SetDisabledAsync(_librarian.ID, true, _admin.ID, "admin")).Success);
            Assert.True(_librarian.ISDISABLED);

            Assert.True((await _service.SetDisabledAsync(_librarian.ID, false, _admin.ID, "admin")).Success);
            Assert.False(_librarian.ISDISABLED);
        }

        [Fact]
        public async Task Rol_degistirilebilir_ve_silinebilir()
        {
            Assert.True((await _service.ChangeRoleAsync(_librarian.ID, UserRole.Admin, _admin.ID, "admin")).Success);
            Assert.Equal(UserRole.Admin, _librarian.ROLE);

            Assert.True((await _service.DeleteAsync(_librarian.ID, _admin.ID, "admin")).Success);
            Assert.False(_users.Items.Any(u => u.ID == _librarian.ID));
        }

        [Fact]
        public async Task Uye_hesaplari_bu_ekrandan_degistirilemez()
        {
            var member = _users.Items.Single(u => u.ROLE == UserRole.Member);

            Assert.False((await _service.DeleteAsync(member.ID, _admin.ID, "admin")).Success);
            Assert.False((await _service.ResetPasswordAsync(member.ID, "Yeni12345", "admin")).Success);
        }

        [Fact]
        public async Task Sifre_sifirlama_kurala_uymali()
        {
            Assert.False((await _service.ResetPasswordAsync(_librarian.ID, "123", "admin")).Success);

            Assert.True((await _service.ResetPasswordAsync(_librarian.ID, "YeniSifre9", "admin")).Success);
            Assert.True(_hasher.Verify("YeniSifre9", _librarian.PASSWORD));
        }

        [Fact]
        public async Task Kendi_sifresini_degistirmek_icin_mevcut_sifre_dogru_olmali()
        {
            Assert.False((await _service.ChangeOwnPasswordAsync(_admin.ID, "yanlis", "YeniSifre9")).Success);
            Assert.False((await _service.ChangeOwnPasswordAsync(_admin.ID, "Admin123!", "Admin123!")).Success); // aynı şifre

            Assert.True((await _service.ChangeOwnPasswordAsync(_admin.ID, "Admin123!", "YeniSifre9")).Success);
            Assert.True(_hasher.Verify("YeniSifre9", _admin.PASSWORD));
        }
    }
}
