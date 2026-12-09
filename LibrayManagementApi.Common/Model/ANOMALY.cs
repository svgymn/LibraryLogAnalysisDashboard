using LibrayManagementApi.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace LibrayManagementApi.Common.Model
{
    /// <summary>
    /// Bir analiz kuralının ürettiği uyarı (Z5, Z6). Bağlı kayıtlar ANOMALY_LOG üzerinden tutulur.
    /// </summary>
    public class ANOMALY : BaseEntity
    {
        public DateTime DETECTEDAT { get; set; }

        [MaxLength(100)]
        public string RULENAME { get; set; } = string.Empty;

        public AnomalySeverity SEVERITY { get; set; }

        [MaxLength(1000)]
        public string DESCRIPTION { get; set; } = string.Empty;

        public int LOGCOUNT { get; set; }
        public DateTime FIRSTLOGDATE { get; set; }
        public DateTime LASTLOGDATE { get; set; }

        public ICollection<ANOMALY_LOG> ANOMALYLOGS { get; set; } = new List<ANOMALY_LOG>();
    }
}
