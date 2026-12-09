using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Common.Enums;
using static LibrayManagementApi.Tests.Fakes.LogFactory;

namespace LibrayManagementApi.Tests.Rules
{
    public class OffHoursActivityRuleTests
    {
        private readonly OffHoursActivityRule _rule = new(Settings()); // mesai 08–20, eşik 3

        [Fact]
        public void Gece_esik_kadar_islem_uyari_uretir()
        {
            var logs = new[] { Log("23:00:00"), Log("23:10:00"), Log("02:30:00") };

            var result = Assert.Single(_rule.Evaluate(logs));

            Assert.Equal("OffHoursActivity", result.RuleName);
            Assert.Equal(3, result.Logs.Count);
        }

        [Fact]
        public void Mesai_icindeki_islemler_sayilmaz()
        {
            var logs = new[] { Log("09:00:00"), Log("12:00:00"), Log("19:59:59"), Log("08:00:00") };

            Assert.Empty(_rule.Evaluate(logs));
        }

        [Fact]
        public void Dosyadan_aktarilan_kayitlar_sayilmaz()
        {
            var logs = new[]
            {
                Log("23:00:00", origin: LogOrigin.FileImport),
                Log("23:01:00", origin: LogOrigin.FileImport),
                Log("23:02:00", origin: LogOrigin.FileImport)
            };

            Assert.Empty(_rule.Evaluate(logs));
        }
    }
}
