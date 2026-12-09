using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Models
{
    public class ImportViewModel
    {
        public IReadOnlyList<ILogParser> Parsers { get; set; } = Array.Empty<ILogParser>();
        public LogFileFormat SelectedFormat { get; set; } = LogFileFormat.Pipe;
        public ImportResultDto? Result { get; set; }
        public string? Error { get; set; }
    }
}
