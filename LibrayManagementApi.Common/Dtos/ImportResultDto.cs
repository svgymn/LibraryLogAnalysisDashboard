namespace LibrayManagementApi.Common.Dtos
{
    /// <summary>Dosya aktarımının sonucu (Z2).</summary>
    public class ImportResultDto
    {
        public int ImportId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int TotalLines { get; set; }
        public int ImportedCount { get; set; }
        public int FailedCount { get; set; }

        /// <summary>Okunamayan ilk satırların numaraları (en fazla 20).</summary>
        public List<int> FailedLineNumbers { get; set; } = new();
    }
}
