using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Common.Dtos
{
    /// <summary>Log arama ekranının filtreleri (Z3) ve sayfa bilgisi (İ5).</summary>
    public class LogSearchFilter
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public LogLevelType? Level { get; set; }
        public string? Text { get; set; }

        /// <summary>true: eskiden yeniye, false (varsayılan): yeniden eskiye.</summary>
        public bool Ascending { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }
}
