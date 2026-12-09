using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Interfaces
{
    public interface ILogService
    {
        /// <summary>Log kaydını yazar (Z1).</summary>
        Task WriteAsync(LOG_ENTRY entry);

        /// <summary>Kısa yol: tek satırda log yazmak için.</summary>
        Task WriteAsync(LogLevelType level, string source, EventType eventType, string message, string? username = null);

        /// <summary>Filtreli ve sayfalı arama (Z3, İ5).</summary>
        Task<PagedResult<LOG_ENTRY>> SearchAsync(LogSearchFilter filter);

        /// <summary>Genel bakış ekranı verisi (Z4).</summary>
        Task<OverviewDto> GetOverviewAsync();
    }
}
