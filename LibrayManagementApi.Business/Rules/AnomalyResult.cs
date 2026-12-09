using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Rules
{
    /// <summary>
    /// Bir kuralın bulduğu tek bir anomali. Bütün kurallar sonucu bu ortak biçimde döner,
    /// böylece AnomalyDetector hangi kural olduğuna bakmadan sonucu kaydedebilir (Liskov).
    /// </summary>
    public class AnomalyResult
    {
        public string RuleName { get; init; } = string.Empty;
        public AnomalySeverity Severity { get; init; }
        public string Description { get; init; } = string.Empty;
        public IReadOnlyList<LOG_ENTRY> Logs { get; init; } = Array.Empty<LOG_ENTRY>();
    }
}
