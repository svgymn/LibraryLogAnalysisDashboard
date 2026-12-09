using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Common.Enums;
using static LibrayManagementApi.Tests.Fakes.LogFactory;

namespace LibrayManagementApi.Tests.Rules
{
    public class KeywordRuleTests
    {
        private readonly KeywordRule _rule = new(Settings()); // yetkisiz, unauthorized, timeout

        [Theory]
        [InlineData("Yetkisiz erişim denemesi")]
        [InlineData("YETKİSİZ ERİŞİM")]
        [InlineData("401 UNAUTHORIZED")]
        [InlineData("connection Timeout")]
        public void Buyuk_kucuk_harf_ve_Turkce_I_farki_onemsiz(string message)
        {
            var result = Assert.Single(_rule.Evaluate(new[] { Log("10:00:00", message: message) }));

            Assert.Equal(AnomalySeverity.High, result.Severity);
            Assert.Single(result.Logs);
        }

        [Fact]
        public void Ayni_ifade_gecen_kayitlar_tek_uyarida_toplanir()
        {
            var logs = new[]
            {
                Log("10:00:00", message: "yetkisiz istek 1"),
                Log("11:00:00", message: "normal işlem"),
                Log("12:00:00", message: "yetkisiz istek 2")
            };

            var result = Assert.Single(_rule.Evaluate(logs));

            Assert.Equal(2, result.Logs.Count);
            Assert.Contains("\"yetkisiz\"", result.Description);
        }

        [Fact]
        public void Ifade_gecmiyorsa_uyari_yok()
        {
            Assert.Empty(_rule.Evaluate(new[] { Log("10:00:00", message: "Kitap listelendi") }));
        }
    }
}
