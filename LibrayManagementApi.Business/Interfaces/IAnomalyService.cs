using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Interfaces
{
    public interface IAnomalyService
    {
        Task<PagedResult<ANOMALY>> ListAsync(int page, int pageSize = 25);

        /// <summary>Verilen uyarıdan sonra oluşan uyarılar (rozet ve bildirimler için).</summary>
        Task<AnomalySinceDto> GetSinceAsync(int afterId, int max = 5);

        /// <summary>Uyarı detayı ve bağlı kayıtlar (Z6). Bulunamazsa null.</summary>
        Task<AnomalyDetailDto?> GetDetailAsync(int id);
    }
}
