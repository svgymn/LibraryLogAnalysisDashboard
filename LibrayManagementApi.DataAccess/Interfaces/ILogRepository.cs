using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.DataAccess.Interfaces
{
    /// <summary>
    /// Log kayıtlarına özel sorgular. Okuma interface'ini genişletir; yazma için IWriteRepository&lt;LOG_ENTRY&gt; kullanılır.
    /// </summary>
    public interface ILogRepository : IReadRepository<LOG_ENTRY>
    {
        /// <summary>Tarih, seviye ve metin filtresiyle sayfalı arama (Z3, İ5).</summary>
        Task<PagedResult<LOG_ENTRY>> SearchAsync(LogSearchFilter filter);

        Task<int> CountAsync();

        Task<Dictionary<LogLevelType, int>> CountByLevelAsync();

        /// <summary>Analiz için tüm kayıtlar, tarihe göre sıralı.</summary>
        Task<List<LOG_ENTRY>> GetAllOrderedAsync();
    }
}
