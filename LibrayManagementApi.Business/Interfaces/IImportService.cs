using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Business.Interfaces
{
    public interface IImportService
    {
        /// <summary>Kayıtlı tüm parser'lar (ekrandaki biçim listesi için).</summary>
        IReadOnlyList<ILogParser> GetParsers();

        /// <summary>Dosyayı seçilen biçimde okur ve kayıtları ekler (Z2).</summary>
        Task<ImportResultDto> ImportAsync(Stream content, string fileName, LogFileFormat format, string username);
    }
}
