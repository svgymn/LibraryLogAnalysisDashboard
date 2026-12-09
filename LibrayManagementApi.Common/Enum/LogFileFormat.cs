namespace LibrayManagementApi.Common.Enums
{
    /// <summary>İçe aktarılabilen log dosyası biçimleri (Z2).</summary>
    public enum LogFileFormat
    {
        /// <summary>A biçimi: "2026-12-01 10:15:32 | ERROR | BookController | açıklama"</summary>
        Pipe = 1,

        /// <summary>B biçimi: "[01.12.2026 10:15:32] [HATA] (BookController) açıklama"</summary>
        Bracket = 2
    }
}
