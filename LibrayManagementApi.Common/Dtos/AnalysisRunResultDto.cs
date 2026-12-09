namespace LibrayManagementApi.Common.Dtos
{
    /// <summary>Analiz çalıştırmasının sonucu: hangi kural kaç uyarı üretti.</summary>
    public class AnalysisRunResultDto
    {
        public int AnalyzedLogCount { get; set; }
        public int CreatedAnomalyCount { get; set; }
        public Dictionary<string, int> CreatedByRule { get; set; } = new();
    }
}
