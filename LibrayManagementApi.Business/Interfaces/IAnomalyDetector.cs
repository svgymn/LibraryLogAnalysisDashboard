using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Common.Dtos;

namespace LibrayManagementApi.Business.Interfaces
{
    public interface IAnomalyDetector
    {
        IReadOnlyList<IAnomalyRule> Rules { get; }

        /// <summary>Tüm kuralları çalıştırır ve yeni uyarıları kaydeder (Z5).</summary>
        Task<AnalysisRunResultDto> RunAsync();
    }
}
