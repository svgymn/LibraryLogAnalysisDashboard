using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>Uyarı listesi ve uyarı detayı (Z6).</summary>
    public class AnomalyService : IAnomalyService
    {
        private readonly IAnomalyRepository _anomalies;

        public AnomalyService(IAnomalyRepository anomalies)
        {
            _anomalies = anomalies;
        }

        public Task<PagedResult<ANOMALY>> ListAsync(int page, int pageSize = 25) => _anomalies.ListAsync(page, pageSize);

        public async Task<AnomalySinceDto> GetSinceAsync(int afterId, int max = 5)
        {
            // Aynı DbContext üzerinde sorgular sırayla çalışmalı.
            var latestId = await _anomalies.GetLatestIdAsync();
            var count = await _anomalies.CountAfterIdAsync(afterId);
            var items = count == 0 ? new List<ANOMALY>() : await _anomalies.GetAfterIdAsync(afterId, Math.Clamp(max, 1, 20));

            return new AnomalySinceDto { LatestId = latestId, NewCount = count, Items = items };
        }

        public async Task<AnomalyDetailDto?> GetDetailAsync(int id)
        {
            var anomaly = await _anomalies.GetWithLogsAsync(id);
            if (anomaly == null)
                return null;

            var logs = anomaly.ANOMALYLOGS
                .Where(al => al.LOGENTRY != null)
                .Select(al => al.LOGENTRY!)
                .OrderBy(l => l.LOGDATE)
                .ToList();

            // Döngüsel referansları kır (JSON'a çevrilirken sorun çıkmasın).
            anomaly.ANOMALYLOGS = new List<ANOMALY_LOG>();

            return new AnomalyDetailDto { Anomaly = anomaly, Logs = logs };
        }
    }
}
