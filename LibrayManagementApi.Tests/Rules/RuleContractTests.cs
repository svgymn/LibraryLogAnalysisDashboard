using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Tests.Fakes;
using static LibrayManagementApi.Tests.Fakes.LogFactory;

namespace LibrayManagementApi.Tests.Rules
{
    /// <summary>
    /// Liskov ilkesi testi: AnomalyDetector, IAnomalyRule'u uygulayan HER kuralı aynı şekilde çağırır.
    /// Bu yüzden her kural aynı sözleşmeye uymalı. Yeni bir kural eklendiğinde buraya bir satır eklemek yeterli.
    /// </summary>
    public class RuleContractTests
    {
        private static IAnomalyRule Create(string name) => name switch
        {
            nameof(RepeatedErrorRule) => new RepeatedErrorRule(Settings()),
            nameof(KeywordRule) => new KeywordRule(Settings()),
            nameof(FailedLoginRule) => new FailedLoginRule(Settings()),
            nameof(OffHoursActivityRule) => new OffHoursActivityRule(Settings()),
            _ => throw new ArgumentException(name)
        };

        /// <summary>Her kuralı tetikleyecek kadar çeşitli kayıt içeren karışık bir liste.</summary>
        private static List<LOG_ENTRY> MixedLogs()
        {
            var logs = new List<LOG_ENTRY>();
            for (var i = 0; i < 6; i++)
            {
                logs.Add(Log($"23:0{i}:00", LogLevelType.Error, "BookController", "timeout oldu"));
                logs.Add(Log($"23:0{i}:30", LogLevelType.Warning, "AccountController", "Başarısız giriş", EventType.LoginFailed, "admin"));
            }
            logs.Add(Log("10:00:00", message: "yetkisiz istek"));
            return logs.OrderBy(l => l.LOGDATE).ToList();
        }

        [Theory]
        [InlineData(nameof(RepeatedErrorRule))]
        [InlineData(nameof(KeywordRule))]
        [InlineData(nameof(FailedLoginRule))]
        [InlineData(nameof(OffHoursActivityRule))]
        public void Bos_listede_hata_firlatmaz_bos_sonuc_doner(string ruleName)
        {
            IAnomalyRule rule = Create(ruleName);

            Assert.Empty(rule.Evaluate(new List<LOG_ENTRY>()));
        }

        [Theory]
        [InlineData(nameof(RepeatedErrorRule))]
        [InlineData(nameof(KeywordRule))]
        [InlineData(nameof(FailedLoginRule))]
        [InlineData(nameof(OffHoursActivityRule))]
        public void Her_sonuc_ayni_bicimde_ve_kendi_adiyla_doner(string ruleName)
        {
            IAnomalyRule rule = Create(ruleName);
            var logs = MixedLogs();

            var results = rule.Evaluate(logs);

            Assert.NotEmpty(results);
            foreach (var r in results)
            {
                Assert.Equal(rule.Name, r.RuleName);
                Assert.NotEmpty(r.Logs);
                Assert.False(string.IsNullOrWhiteSpace(r.Description));
                Assert.True(r.Logs.All(l => logs.Contains(l)), "Sonuçtaki kayıtlar verilen listeden gelmeli");
            }
        }

        [Theory]
        [InlineData(nameof(RepeatedErrorRule))]
        [InlineData(nameof(KeywordRule))]
        [InlineData(nameof(FailedLoginRule))]
        [InlineData(nameof(OffHoursActivityRule))]
        public void Verilen_kayitlari_degistirmez(string ruleName)
        {
            IAnomalyRule rule = Create(ruleName);
            var logs = MixedLogs();
            var before = logs.Select(l => (l.ID, l.LOGDATE, l.LEVEL, l.MESSAGE)).ToList();

            rule.Evaluate(logs);

            Assert.Equal(before.Count, logs.Count);
            Assert.True(before.SequenceEqual(logs.Select(l => (l.ID, l.LOGDATE, l.LEVEL, l.MESSAGE))));
        }

        [Fact]
        public void Kural_adlari_benzersizdir()
        {
            var names = new[] { nameof(RepeatedErrorRule), nameof(KeywordRule), nameof(FailedLoginRule), nameof(OffHoursActivityRule) }
                .Select(n => Create(n).Name)
                .ToList();

            Assert.Equal(names.Count, names.Distinct().Count());
        }
    }
}
