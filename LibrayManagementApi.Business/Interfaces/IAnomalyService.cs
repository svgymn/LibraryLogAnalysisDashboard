using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Interfaces
{
    public interface IAnomalyService
    {
        Task<PagedResult<ANOMALY>> ListAsync(int page, int pageSize = 25);

        /// <summary>Uyarı detayı ve bağlı kayıtlar (Z6). Bulunamazsa null.</summary>
        Task<AnomalyDetailDto?> GetDetailAsync(int id);
    }
}
