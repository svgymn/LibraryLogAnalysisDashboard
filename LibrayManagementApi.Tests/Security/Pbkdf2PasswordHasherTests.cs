using LibrayManagementApi.Business.Security;

namespace LibrayManagementApi.Tests.Security
{
    public class Pbkdf2PasswordHasherTests
    {
        private readonly Pbkdf2PasswordHasher _hasher = new();

        [Fact]
        public void Dogru_sifre_dogrulanir_yanlis_sifre_reddedilir()
        {
            var hash = _hasher.Hash("Admin123!");

            Assert.True(_hasher.Verify("Admin123!", hash));
            Assert.False(_hasher.Verify("admin123!", hash));
            Assert.False(_hasher.Verify("", hash));
        }

        [Fact]
        public void Ayni_sifre_her_seferinde_farkli_hash_uretir()
        {
            // Rastgele tuz (salt) sayesinde aynı şifrenin hash'i her seferinde farklıdır.
            Assert.NotEqual(_hasher.Hash("Admin123!"), _hasher.Hash("Admin123!"));
        }

        [Fact]
        public void Hash_duz_sifreyi_icermez_ve_taninabilir()
        {
            var hash = _hasher.Hash("Admin123!");

            Assert.False(hash.Contains("Admin123!"));
            Assert.True(_hasher.IsHashed(hash));
            Assert.False(_hasher.IsHashed("Admin123!"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("duz-metin-sifre")]
        [InlineData("PBKDF2$abc$xyz")]
        [InlineData("PBKDF2$100000$bozuk-base64$bozuk")]
        public void Bozuk_hash_hata_firlatmaz_false_doner(string stored)
        {
            Assert.False(_hasher.Verify("Admin123!", stored));
        }
    }
}
