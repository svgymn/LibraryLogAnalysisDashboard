using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>
    /// Dosyadan log aktarımı (Z2). Kayıtlı bütün ILogParser'ları constructor'da liste olarak alır
    /// ve kullanıcının seçtiği biçime uyanı kullanır. Hangi parser olduğunu bilmez (LSP, OCP).
    /// Aynı dosya ikinci kez yüklenirse kayıt eklemez (İ4).
    /// </summary>
    public class ImportService : IImportService
    {
        private const int MaxReportedFailedLines = 20;

        private readonly IReadOnlyList<ILogParser> _parsers;
        private readonly IReadRepository<IMPORT_HISTORY> _importReader;
        private readonly IWriteRepository<IMPORT_HISTORY> _importWriter;
        private readonly IWriteRepository<LOG_ENTRY> _logWriter;
        private readonly ILogService _logService;

        public ImportService(
            IEnumerable<ILogParser> parsers,
            IReadRepository<IMPORT_HISTORY> importReader,
            IWriteRepository<IMPORT_HISTORY> importWriter,
            IWriteRepository<LOG_ENTRY> logWriter,
            ILogService logService)
        {
            _parsers = parsers.ToList();
            _importReader = importReader;
            _importWriter = importWriter;
            _logWriter = logWriter;
            _logService = logService;
        }

        public IReadOnlyList<ILogParser> GetParsers() => _parsers;

        public async Task<ImportResultDto> ImportAsync(Stream content, string fileName, LogFileFormat format, string username)
        {
            var parser = _parsers.FirstOrDefault(p => p.Format == format)
                         ?? throw new ArgumentException($"Bu biçim için bir okuyucu tanımlı değil: {format}");

            // 1) Dosyayı belleğe al: hem özetini (hash) hesaplamak hem de satırlarını okumak için.
            byte[] bytes;
            using (var buffer = new MemoryStream())
            {
                await content.CopyToAsync(buffer);
                bytes = buffer.ToArray();
            }

            var safeFileName = Path.GetFileName(fileName);
            var fileHash = ComputeHash(bytes);

            // 2) İ4: Aynı içerik daha önce aktarıldıysa hiçbir şey ekleme.
            var previous = (await _importReader.GetWhere(h => h.FILEHASH == fileHash))
                .OrderBy(h => h.CREATEDAT)
                .FirstOrDefault();

            if (previous != null)
            {
                await _logService.WriteAsync(LogLevelType.Warning, "ImportService", EventType.Imported,
                    $"{safeFileName} daha önce aktarıldığı için tekrar eklenmedi (ilk aktarım: {previous.CREATEDAT:dd.MM.yyyy HH:mm}, {previous.IMPORTEDBY}).",
                    username);

                return new ImportResultDto
                {
                    ImportId = previous.ID,
                    FileName = safeFileName,
                    IsDuplicate = true,
                    PreviousImportDate = previous.CREATEDAT,
                    PreviousImportedBy = previous.IMPORTEDBY
                };
            }

            // 3) Satırları oku.
            var lines = new List<string>();
            using (var reader = new StreamReader(new MemoryStream(bytes), Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
            {
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                    lines.Add(line);
            }

            // 4) Aktarım kaydını oluştur (log kayıtları bu kaydın ID'sine bağlanacak).
            var history = await _importWriter.InsertAsync(new IMPORT_HISTORY
            {
                FILENAME = safeFileName,
                FORMAT = format,
                FILEHASH = fileHash,
                IMPORTEDBY = username,
                CREATEDAT = DateTime.Now
            });

            // 5) Her satırı parser'a ver; okunamayanları say.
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

            // 6) Aktarım kaydını sonuçlarla güncelle.
            history.TOTALLINES = totalLines;
            history.IMPORTEDCOUNT = entries.Count;
            history.FAILEDCOUNT = failedLineNumbers.Count;
            await _importWriter.UpdateAsync(history);

            // 7) Aktarımın kendisini de logla.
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

        /// <summary>Dosya içeriğinin SHA-256 özeti (64 karakterlik onaltılık metin).</summary>
        public static string ComputeHash(byte[] content) => Convert.ToHexString(SHA256.HashData(content));
    }
}
