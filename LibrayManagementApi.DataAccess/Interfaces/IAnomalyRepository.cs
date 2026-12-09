using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.DataAccess.Interfaces
{
    public interface IAnomalyRepository : IReadRepository<ANOMALY>
    {
        Task<PagedResult<ANOMALY>> ListAsync(int page, int pageSize);

        Task<List<ANOMALY>> GetLatestAsync(int count);

        Task<int> CountAsync();

        Task<int> CountHighSeverityAsync();

        /// <summary>En büyük uyarı ID'si; hiç uyarı yoksa 0.</summary>
        Task<int> GetLatestIdAsync();

        /// <summary>Verilen ID'den büyük (yani sonra oluşan) uyarı sayısı.</summary>
        Task<int> CountAfterIdAsync(int afterId);

        /// <summary>Verilen ID'den sonra oluşan en yeni uyarılar, yeniden eskiye.</summary>
        Task<List<ANOMALY>> GetAfterIdAsync(int afterId, int max);

        /// <summary>Uyarıyı ve bağlı log kayıtlarını getirir (Z6).</summary>
        Task<ANOMALY?> GetWithLogsAsync(int id);

        /// <summary>Verilen kurala daha önce bağlanmış log ID'leri (aynı kayıt aynı kurala iki kez bağlanmasın diye).</summary>
        Task<HashSet<int>> GetLinkedLogIdsAsync(string ruleName);

        /// <summary>Uyarıyı ve bağlantı satırlarını tek seferde kaydeder.</summary>
        Task<ANOMALY> AddWithLogsAsync(ANOMALY anomaly, IEnumerable<int> logIds);
    }
}
