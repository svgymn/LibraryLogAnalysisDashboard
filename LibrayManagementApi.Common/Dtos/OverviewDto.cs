using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Common.Dtos
{
    /// <summary>Genel bakış ekranının verisi (Z4).</summary>
    public class OverviewDto
    {
        public int TotalLogs { get; set; }
        public Dictionary<LogLevelType, int> LevelCounts { get; set; } = new();
        public int AnomalyCount { get; set; }
        public int HighSeverityAnomalyCount { get; set; }
        public List<ANOMALY> LatestAnomalies { get; set; } = new();
    }
}
