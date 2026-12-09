using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Common.Settings;

namespace LibrayManagementApi.Business.Rules
{
    /// <summary>
    /// Kısa sürede tekrarlanan hatalar (Z5): aynı kaynaktan, ayarlanan pencere süresi içinde
    /// en az eşik sayısı kadar Error/Critical kayıt gelirse bunlar tek bir uyarıda toplanır.
    /// </summary>
    public class RepeatedErrorRule : IAnomalyRule
    {
        private readonly RepeatedErrorSettings _settings;

        public RepeatedErrorRule(AnomalyRuleSettings settings)
        {
            _settings = settings.RepeatedError;
        }

        public string Name => "RepeatedError";

        public string Description =>
            $"Aynı kaynakta {_settings.WindowMinutes} dakika içinde en az {_settings.Threshold} hata";

        public IReadOnlyList<AnomalyResult> Evaluate(IReadOnlyList<LOG_ENTRY> logs)
        {
            var threshold = Math.Max(2, _settings.Threshold);
            var window = TimeSpan.FromMinutes(Math.Max(1, _settings.WindowMinutes));
            var results = new List<AnomalyResult>();

            var errorsBySource = logs
                .Where(l => l.LEVEL >= LogLevelType.Error)
                .GroupBy(l => l.SOURCE);

            foreach (var group in errorsBySource)
            {
                foreach (var burst in SlidingWindow.FindBursts(group, window, threshold))
                {
                    results.Add(new AnomalyResult
                    {
                        RuleName = Name,
                        Severity = burst.Count >= threshold * 2 ? AnomalySeverity.High : AnomalySeverity.Medium,
                        Description = $"{group.Key} kaynağında {burst[0].LOGDATE:dd.MM.yyyy HH:mm:ss} ile " +
                                      $"{burst[^1].LOGDATE:HH:mm:ss} arasında {burst.Count} hata oluştu.",
                        Logs = burst
                    });
                }
            }

            return results;
        }
    }
}
