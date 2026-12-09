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
            var results = new List<AnomalyResult>();
            var threshold = Math.Max(2, _settings.Threshold);
            var window = TimeSpan.FromMinutes(Math.Max(1, _settings.WindowMinutes));

            var errorsBySource = logs
                .Where(l => l.LEVEL >= LogLevelType.Error)
                .GroupBy(l => l.SOURCE);

            foreach (var group in errorsBySource)
            {
                var errors = group.OrderBy(l => l.LOGDATE).ToList();
                var i = 0;

                while (i < errors.Count)
                {
                    // i'den başlayıp pencere süresine sığan hataları topla.
                    var windowEnd = errors[i].LOGDATE + window;
                    var j = i;
                    while (j < errors.Count && errors[j].LOGDATE <= windowEnd)
                        j++;

                    var count = j - i;
                    if (count >= threshold)
                    {
                        var matched = errors.GetRange(i, count);
                        results.Add(new AnomalyResult
                        {
                            RuleName = Name,
                            Severity = count >= threshold * 2 ? AnomalySeverity.High : AnomalySeverity.Medium,
                            Description = $"{group.Key} kaynağında {matched[0].LOGDATE:dd.MM.yyyy HH:mm:ss} ile " +
                                          $"{matched[^1].LOGDATE:HH:mm:ss} arasında {count} hata oluştu.",
                            Logs = matched
                        });
                        i = j; // Bu hatalar artık bir uyarıya ait; sonrasından devam et.
                    }
                    else
                    {
                        i++;
                    }
                }
            }

            return results;
        }
    }
}
