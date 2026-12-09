using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Common.Dtos
{
    /// <summary>
    /// Belirli bir uyarıdan sonra oluşan uyarılar. Paneldeki "yeni uyarı" rozeti ve ekran bildirimleri bunu kullanır.
    /// </summary>
    public class AnomalySinceDto
    {
        /// <summary>Şu ana kadarki en büyük uyarı ID'si (hiç uyarı yoksa 0).</summary>
        public int LatestId { get; set; }

        /// <summary>Verilen ID'den sonra oluşan uyarı sayısı.</summary>
        public int NewCount { get; set; }

        /// <summary>Verilen ID'den sonra oluşan en yeni uyarılar (en fazla birkaç tane).</summary>
        public List<ANOMALY> Items { get; set; } = new();
    }
}
