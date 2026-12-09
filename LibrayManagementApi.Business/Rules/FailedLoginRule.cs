using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Common.Settings;

namespace LibrayManagementApi.Business.Rules
{
    /// <summary>
    /// Çok sayıda başarısız giriş (E3): aynı kullanıcı adı için, ayarlanan pencere süresi içinde
    /// en az eşik kadar başarısız giriş denemesi olursa uyarı üretilir. Şifre tahmin saldırısının işareti olabilir.
    /// </summary>
    public class FailedLoginRule : IAnomalyRule
    {
        private readonly FailedLoginSettings _settings;

        public FailedLoginRule(AnomalyRuleSettings settings)
        {
            _settings = settings.FailedLogin;
        }

        public string Name => "FailedLogin";

        public string Description =>
            $"Aynı kullanıcı adıyla {_settings.WindowMinutes} dakika içinde en az {_settings.Threshold} başarısız giriş";

        public IReadOnlyList<AnomalyResult> Evaluate(IReadOnlyList<LOG_ENTRY> logs)
        {
            var threshold = Math.Max(2, _settings.Threshold);
            var window = TimeSpan.FromMinutes(Math.Max(1, _settings.WindowMinutes));
            var results = new List<AnomalyResult>();

            var failedByUser = logs
                .Where(l => l.EVENTTYPE == EventType.LoginFailed)
                .GroupBy(l => string.IsNullOrWhiteSpace(l.USERNAME) ? "(boş)" : l.USERNAME!);

            foreach (var group in failedByUser)
            {
                foreach (var burst in SlidingWindow.FindBursts(group, window, threshold))
                {
                    results.Add(new AnomalyResult
                    {
                        RuleName = Name,
                        Severity = AnomalySeverity.High,
                        Description = $"\"{group.Key}\" kullanıcı adıyla {burst[0].LOGDATE:dd.MM.yyyy HH:mm:ss} ile " +
                                      $"{burst[^1].LOGDATE:HH:mm:ss} arasında {burst.Count} başarısız giriş denemesi yapıldı.",
                        Logs = burst
                    });
                }
            }

            return results;
        }
    }
}
