using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Common.Dtos
{
    /// <summary>Uyarı detayı (Z6): uyarının kendisi ve bağlı log kayıtları.</summary>
    public class AnomalyDetailDto
    {
        public ANOMALY Anomaly { get; set; } = new();
        public List<LOG_ENTRY> Logs { get; set; } = new();
    }
}
