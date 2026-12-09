using LibrayManagementApi.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace LibrayManagementApi.Common.Model
{
    /// <summary>Her dosya aktarımının sonucu (Z2).</summary>
    public class IMPORT_HISTORY : BaseEntity
    {
        [MaxLength(260)]
        public string FILENAME { get; set; } = string.Empty;

        public LogFileFormat FORMAT { get; set; }

        public int TOTALLINES { get; set; }
        public int IMPORTEDCOUNT { get; set; }
        public int FAILEDCOUNT { get; set; }

        [MaxLength(100)]
        public string IMPORTEDBY { get; set; } = string.Empty;

        /// <summary>
        /// Dosya içeriğinin SHA-256 özeti (İ4). Aynı dosya ikinci kez yüklenirse bu değer aynı çıkar
        /// ve aktarım engellenir. Bu alan eklenmeden önce yapılan aktarımlarda boştur.
        /// </summary>
        [MaxLength(64)]
        public string? FILEHASH { get; set; }
    }
}
