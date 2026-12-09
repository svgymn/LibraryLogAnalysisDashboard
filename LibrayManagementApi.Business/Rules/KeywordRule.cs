using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Common.Settings;
using System.Globalization;

namespace LibrayManagementApi.Business.Rules
{
    /// <summary>
    /// Anahtar ifade kuralı (Z5): açıklamasında ayarlardaki ifadelerden biri geçen kayıtlar,
    /// ifade başına tek bir uyarıda toplanır.
    /// </summary>
    public class KeywordRule : IAnomalyRule
    {
        private static readonly CompareInfo TurkishCompare = new CultureInfo("tr-TR").CompareInfo;
        private static readonly CompareInfo InvariantCompare = CultureInfo.InvariantCulture.CompareInfo;

        private readonly List<string> _keywords;

        public KeywordRule(AnomalyRuleSettings settings)
        {
            _keywords = settings.Keyword.Keywords
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Select(k => k.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public string Name => "Keyword";

        public string Description => _keywords.Count == 0
            ? "Anahtar ifade tanımlı değil"
            : "Açıklamada şu ifadelerden biri geçerse: " + string.Join(", ", _keywords);

        public IReadOnlyList<AnomalyResult> Evaluate(IReadOnlyList<LOG_ENTRY> logs)
        {
            var results = new List<AnomalyResult>();

            foreach (var keyword in _keywords)
            {
                var matched = logs.Where(l => Contains(l.MESSAGE, keyword)).ToList();
                if (matched.Count == 0)
                    continue;

                results.Add(new AnomalyResult
                {
                    RuleName = Name,
                    Severity = AnomalySeverity.High,
                    Description = $"\"{keyword}\" ifadesi {matched.Count} kayıtta geçti.",
                    Logs = matched
                });
            }

            return results;
        }

        /// <summary>
        /// Büyük/küçük harf duyarsız arama. Türkçe (İ/ı) ve İngilizce (I/i) kurallarının ikisi de denenir,
        /// böylece hem "YETKİSİZ" hem "UNAUTHORIZED" yakalanır.
        /// </summary>
        private static bool Contains(string text, string keyword) =>
            TurkishCompare.IndexOf(text, keyword, CompareOptions.IgnoreCase) >= 0 ||
            InvariantCompare.IndexOf(text, keyword, CompareOptions.IgnoreCase) >= 0;
    }
}
