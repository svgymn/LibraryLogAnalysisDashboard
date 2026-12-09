using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Common.Enums;
using static LibrayManagementApi.Tests.Fakes.LogFactory;

namespace LibrayManagementApi.Tests.Rules
{
    public class FailedLoginRuleTests
    {
        private readonly FailedLoginRule _rule = new(Settings()); // 10 dakika, 5 deneme

        private static Common.Model.LOG_ENTRY Failed(string time, string user) =>
            Log(time, LogLevelType.Warning, "AccountController", "Başarısız giriş", EventType.LoginFailed, user);

        [Fact]
        public void On_dakikada_bes_basarisiz_giris_uyari_uretir()
        {
            var logs = Enumerable.Range(0, 5).Select(i => Failed($"22:0{i}:00", "admin")).ToList();

            var result = Assert.Single(_rule.Evaluate(logs));

            Assert.Equal("FailedLogin", result.RuleName);
            Assert.Equal(AnomalySeverity.High, result.Severity);
            Assert.Contains("\"admin\"", result.Description);
        }

        [Fact]
        public void Farkli_kullanici_adlarina_yapilan_denemeler_ayri_sayilir()
        {
            var logs = new[]
            {
                Failed("22:00:00", "admin"), Failed("22:01:00", "admin"), Failed("22:02:00", "admin"),
                Failed("22:03:00", "ayse"), Failed("22:04:00", "ayse")
            };

            Assert.Empty(_rule.Evaluate(logs));
        }

        [Fact]
        public void Basarili_girisler_sayilmaz()
        {
            var logs = Enumerable.Range(0, 6)
                .Select(i => Log($"22:0{i}:00", eventType: EventType.Login, user: "admin"))
                .ToList();

            Assert.Empty(_rule.Evaluate(logs));
        }
    }
}
