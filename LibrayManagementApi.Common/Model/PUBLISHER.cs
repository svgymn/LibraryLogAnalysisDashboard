namespace LibrayManagementApi.Common.Model
{
    /// <summary>
    /// Hocanın DbContext'inde yorum satırı olarak duran PUBLISHER tablosu.
    /// VW_BOOK view'ı yayınevi adını bu tablodan aldığı için eklendi.
    /// </summary>
    public class PUBLISHER : BaseEntity
    {
        public string NAME { get; set; } = string.Empty;
    }
}
