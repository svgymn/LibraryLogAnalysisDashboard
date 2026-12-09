using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Common.Settings;

namespace LibrayManagementApi.Business.Rules
{
    /// <summary>
    /// Mesai dışı yoğunluk (E3): mesai saatleri dışında, aynı gün içinde en az eşik kadar
    /// API işlemi yapılırsa uyarı üretilir. Örneğin gece yarısı yüzlerce kayıt değiştirilmesi.
    /// </summary>
    public class OffHoursActivityRule : IAnomalyRule
    {
        private readonly OffHoursSettings _settings;

        public OffHoursActivityRule(AnomalyRuleSettings settings)
        {
            _settings = settings.OffHours;
        }

        public string Name => "OffHoursActivity";

        public string Description =>
            $"Mesai saatleri ({_settings.StartHour:00}:00–{_settings.EndHour:00}:00) dışında bir günde en az {_settings.Threshold} API işlemi";

        public IReadOnlyList<AnomalyResult> Evaluate(IReadOnlyList<LOG_ENTRY> logs)
        {
            var threshold = Math.Max(1, _settings.Threshold);
            var results = new List<AnomalyResult>();

            var offHoursByDay = logs
                .Where(l => l.ORIGIN == LogOrigin.Api && IsOffHours(l.LOGDATE))
                .GroupBy(l => l.LOGDATE.Date);

            foreach (var day in offHoursByDay)
            {
                var items = day.OrderBy(l => l.LOGDATE).ToList();
                if (items.Count < threshold)
                    continue;

                results.Add(new AnomalyResult
                {
                    RuleName = Name,
                    Severity = items.Count >= threshold * 3 ? AnomalySeverity.High : AnomalySeverity.Medium,
                    Description = $"{day.Key:dd.MM.yyyy} tarihinde mesai dışında {items.Count} API işlemi yapıldı " +
                                  $"({items[0].LOGDATE:HH:mm}–{items[^1].LOGDATE:HH:mm}).",
                    Logs = items
                });
            }

            return results;
        }

        private bool IsOffHours(DateTime time) => time.Hour < _settings.StartHour || time.Hour >= _settings.EndHour;
    }
}
