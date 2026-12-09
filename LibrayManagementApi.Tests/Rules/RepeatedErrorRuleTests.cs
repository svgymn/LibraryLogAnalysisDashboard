using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Common.Enums;
using static LibrayManagementApi.Tests.Fakes.LogFactory;

namespace LibrayManagementApi.Tests.Rules
{
    public class RepeatedErrorRuleTests
    {
        private readonly RepeatedErrorRule _rule = new(Settings()); // 5 dakika, 3 hata

        [Fact]
        public void Bes_dakikada_uc_hata_tek_uyari_uretir()
        {
            var logs = new[]
            {
                Log("10:15:32", LogLevelType.Error),
                Log("10:16:05", LogLevelType.Error),
                Log("10:17:40", LogLevelType.Error)
            };

            var result = Assert.Single(_rule.Evaluate(logs));

            Assert.Equal("RepeatedError", result.RuleName);
            Assert.Equal(AnomalySeverity.Medium, result.Severity);
            Assert.Equal(3, result.Logs.Count);
            Assert.Contains("BookController", result.Description);
        }

        [Fact]
        public void Hatalar_pencereden_genis_araliga_yayilirsa_uyari_yok()
        {
            var logs = new[]
            {
                Log("10:00:00", LogLevelType.Error),
                Log("10:06:00", LogLevelType.Error),
                Log("10:12:00", LogLevelType.Error)
            };

            Assert.Empty(_rule.Evaluate(logs));
        }

        [Fact]
        public void Farkli_kaynaklarin_hatalari_birlestirilmez()
        {
            var logs = new[]
            {
                Log("10:00:00", LogLevelType.Error, source: "BookController"),
                Log("10:01:00", LogLevelType.Error, source: "UserController"),
                Log("10:02:00", LogLevelType.Error, source: "AuthorController")
            };

            Assert.Empty(_rule.Evaluate(logs));
        }

        [Fact]
        public void Uyari_ve_bilgi_seviyesi_sayilmaz()
        {
            var logs = new[]
            {
                Log("10:00:00", LogLevelType.Warning),
                Log("10:01:00", LogLevelType.Warning),
                Log("10:02:00", LogLevelType.Info)
            };

            Assert.Empty(_rule.Evaluate(logs));
        }

        [Fact]
        public void Esigin_iki_kati_hata_yuksek_onem_alir()
        {
            var logs = Enumerable.Range(0, 6)
                .Select(i => Log($"10:0{i}:00", LogLevelType.Critical))
                .ToList();

            var result = Assert.Single(_rule.Evaluate(logs));

            Assert.Equal(AnomalySeverity.High, result.Severity);
            Assert.Equal(6, result.Logs.Count);
        }
    }
}
