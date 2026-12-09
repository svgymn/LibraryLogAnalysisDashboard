using System.ComponentModel.DataAnnotations;

namespace LibrayManagementApi.Common.Model
{
    /// <summary>
    /// SQL Server'daki VW_BOOK view'ına karşılık gelir. Tablo olmadığı için BaseEntity'den türemez.
    /// View, uygulama ilk açıldığında DbInitializer tarafından oluşturulur.
    /// </summary>
    public class VW_BOOK
    {
        [Key]
        public int ID { get; set; }
        public string NAME { get; set; } = string.Empty;
        public int NUMBEROFPAGES { get; set; }
        public string PUBLISHERNAME { get; set; } = string.Empty;
        public string CATEGORYNAME { get; set; } = string.Empty;
        public string AUTHORNAME { get; set; } = string.Empty;
        public DateTime DATEOFPUBLICATIONS { get; set; }
    }
}
