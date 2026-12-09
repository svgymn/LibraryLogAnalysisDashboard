using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;
using System.Text;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>
    /// Dosyadan log aktarımı (Z2). Kayıtlı bütün ILogParser'ları constructor'da liste olarak alır
    /// ve kullanıcının seçtiği biçime uyanı kullanır. Hangi parser olduğunu bilmez (LSP, OCP).
    /// </summary>
    public class ImportService : IImportService
    {
        private const int MaxReportedFailedLines = 20;

        private readonly IReadOnlyList<ILogParser> _parsers;
        private readonly IWriteRepository<IMPORT_HISTORY> _importWriter;
        private readonly IWriteRepository<LOG_ENTRY> _logWriter;
        private readonly ILogService _logService;

        public ImportService(
            IEnumerable<ILogParser> parsers,
            IWriteRepository<IMPORT_HISTORY> importWriter,
            IWriteRepository<LOG_ENTRY> logWriter,
            ILogService logService)
        {
            _parsers = parsers.ToList();
            _importWriter = importWriter;
            _logWriter = logWriter;
            _logService = logService;
        }

        public IReadOnlyList<ILogParser> GetParsers() => _parsers;

        public async Task<ImportResultDto> ImportAsync(Stream content, string fileName, LogFileFormat format, string username)
        {
            var parser = _parsers.FirstOrDefault(p => p.Format == format)
                         ?? throw new ArgumentException($"Bu biçim için bir okuyucu tanımlı değil: {format}");

            // 1) Satırları oku.
            var lines = new List<string>();
            using (var reader = new StreamReader(content, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
            {
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                    lines.Add(line);
            }

            // 2) Aktarım kaydını oluştur (log kayıtları bu kaydın ID'sine bağlanacak).
            var history = await _importWriter.InsertAsync(new IMPORT_HISTORY
            {
                FILENAME = Path.GetFileName(fileName),
                FORMAT = format,
                IMPORTEDBY = username,
                CREATEDAT = DateTime.Now
            });

            // 3) Her satırı parser'a ver; okunamayanları say.
            var entries = new List<LOG_ENTRY>();
            var failedLineNumbers = new List<int>();
            var totalLines = 0;

            for (var i = 0; i < lines.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue; // Boş satırlar sayılmaz.

                totalLines++;

                if (parser.TryParse(lines[i], out var entry) && entry != null)
                {
                    entry.IMPORTID = history.ID;
                    entry.ORIGIN = LogOrigin.FileImport;
                    entry.USERNAME ??= username;
                    entry.CREATEDAT = DateTime.Now;
                    entries.Add(entry);
                }
                else
                {
                    failedLineNumbers.Add(i + 1); // Kullanıcıya 1'den başlayan satır numarası gösterilir.
                }
            }

            if (entries.Count > 0)
                await _logWriter.AddRangeAsync(entries);

            // 4) Aktarım kaydını sonuçlarla güncelle.
            history.TOTALLINES = totalLines;
            history.IMPORTEDCOUNT = entries.Count;
            history.FAILEDCOUNT = failedLineNumbers.Count;
            await _importWriter.UpdateAsync(history);

            // 5) Aktarımın kendisini de logla.
            await _logService.WriteAsync(
                failedLineNumbers.Count > 0 ? LogLevelType.Warning : LogLevelType.Info,
                "ImportService",
                EventType.Imported,
                $"{history.FILENAME} aktarıldı: {entries.Count} kayıt eklendi, {failedLineNumbers.Count} satır okunamadı.",
                username);

            return new ImportResultDto
            {
                ImportId = history.ID,
                FileName = history.FILENAME,
                TotalLines = totalLines,
                ImportedCount = entries.Count,
                FailedCount = failedLineNumbers.Count,
                FailedLineNumbers = failedLineNumbers.Take(MaxReportedFailedLines).ToList()
            };
        }
    }
}
