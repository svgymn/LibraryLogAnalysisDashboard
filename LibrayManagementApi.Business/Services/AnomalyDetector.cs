using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>
    /// Analiz servisi. Kayıtlı bütün kuralları IEnumerable&lt;IAnomalyRule&gt; olarak alır
    /// ve hepsini aynı şekilde çağırır (Liskov). Yeni bir kural eklemek için bu sınıf değişmez;
    /// sadece yeni kural sınıfı yazılıp Program.cs'e kaydedilir (OCP).
    /// </summary>
    public class AnomalyDetector : IAnomalyDetector
    {
        private readonly IReadOnlyList<IAnomalyRule> _rules;
        private readonly ILogRepository _logs;
        private readonly IAnomalyRepository _anomalies;

        public AnomalyDetector(IEnumerable<IAnomalyRule> rules, ILogRepository logs, IAnomalyRepository anomalies)
        {
            _rules = rules.ToList();
            _logs = logs;
            _anomalies = anomalies;
        }

        public IReadOnlyList<IAnomalyRule> Rules => _rules;

        public async Task<AnalysisRunResultDto> RunAsync()
        {
            var allLogs = await _logs.GetAllOrderedAsync();
            var result = new AnalysisRunResultDto { AnalyzedLogCount = allLogs.Count };

            foreach (var rule in _rules)
            {
                // Bu kurala daha önce bağlanmış kayıtlar tekrar uyarı üretmesin.
                var alreadyLinked = await _anomalies.GetLinkedLogIdsAsync(rule.Name);
                var candidates = allLogs.Where(l => !alreadyLinked.Contains(l.ID)).ToList();

                var found = rule.Evaluate(candidates);

                foreach (var item in found.Where(f => f.Logs.Count > 0))
                {
                    var anomaly = new ANOMALY
                    {
                        DETECTEDAT = DateTime.Now,
                        CREATEDAT = DateTime.Now,
                        RULENAME = rule.Name,
                        SEVERITY = item.Severity,
                        DESCRIPTION = item.Description.Length <= 1000 ? item.Description : item.Description[..1000],
                        LOGCOUNT = item.Logs.Count,
                        FIRSTLOGDATE = item.Logs.Min(l => l.LOGDATE),
                        LASTLOGDATE = item.Logs.Max(l => l.LOGDATE)
                    };

                    await _anomalies.AddWithLogsAsync(anomaly, item.Logs.Select(l => l.ID));
                }

                result.CreatedByRule[rule.Name] = found.Count;
                result.CreatedAnomalyCount += found.Count;
            }

            return result;
        }
    }
}
