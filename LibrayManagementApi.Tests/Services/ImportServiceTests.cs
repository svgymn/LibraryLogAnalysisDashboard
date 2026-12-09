using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Business.Services;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Tests.Fakes;
using System.Text;

namespace LibrayManagementApi.Tests.Services
{
    /// <summary>
    /// ImportService veritabanına değil interface'lere bağımlı olduğu için (DIP),
    /// bellekteki sahte repository'lerle veritabanısız test edilebiliyor.
    /// </summary>
    public class ImportServiceTests
    {
        private readonly InMemoryRepository<IMPORT_HISTORY> _imports = new();
        private readonly InMemoryRepository<LOG_ENTRY> _logs = new();
        private readonly FakeLogService _logService = new();
        private readonly ImportService _service;

        private const string SampleA =
            "2026-12-01 10:15:32 | ERROR | BookController | Kitap güncellenemedi: ID=42\n" +
            "2026-12-01 10:16:05 | INFO | UserController | Kullanıcı listelendi\n" +
            "\n" +
            "bu satır biçime uymuyor\n";

        public ImportServiceTests()
        {
            _service = new ImportService(
                new ILogParser[] { new PipeLogParser(), new BracketLogParser() },
                _imports, _imports, _logs, _logService);
        }

        private static Stream AsStream(string text) => new MemoryStream(Encoding.UTF8.GetBytes(text));

        [Fact]
        public async Task Gecerli_satirlar_eklenir_okunamayanlar_sayilir()
        {
            var result = await _service.ImportAsync(AsStream(SampleA), "ornek.log", LogFileFormat.Pipe, "admin");

            Assert.False(result.IsDuplicate);
            Assert.Equal(3, result.TotalLines);      // Boş satır sayılmaz.
            Assert.Equal(2, result.ImportedCount);
            Assert.Equal(1, result.FailedCount);
            Assert.Equal(4, Assert.Single(result.FailedLineNumbers));

            Assert.Equal(2, _logs.Items.Count);
            Assert.True(_logs.Items.All(l => l.IMPORTID == result.ImportId && l.ORIGIN == LogOrigin.FileImport));

            var history = Assert.Single(_imports.Items);
            Assert.Equal(2, history.IMPORTEDCOUNT);
            Assert.Equal(64, history.FILEHASH!.Length);
        }

        [Fact]
        public async Task Ayni_dosya_ikinci_kez_aktarilmaz()
        {
            await _service.ImportAsync(AsStream(SampleA), "ornek.log", LogFileFormat.Pipe, "admin");
            var second = await _service.ImportAsync(AsStream(SampleA), "baska-ad.log", LogFileFormat.Pipe, "kutuphaneci");

            Assert.True(second.IsDuplicate);
            Assert.Equal("admin", second.PreviousImportedBy);
            Assert.Equal(0, second.ImportedCount);

            Assert.Single(_imports.Items);   // Yeni aktarım kaydı açılmadı.
            Assert.Equal(2, _logs.Items.Count); // Kayıtlar iki kez eklenmedi.
            Assert.Contains("daha önce aktarıldığı", _logService.Written.Last().MESSAGE);
        }

        [Fact]
        public async Task Icerigi_farkli_dosya_aktarilir()
        {
            await _service.ImportAsync(AsStream(SampleA), "ornek.log", LogFileFormat.Pipe, "admin");
            var other = await _service.ImportAsync(AsStream(SampleA + "2026-12-01 11:00:00 | INFO | X | yeni satır\n"),
                "ornek.log", LogFileFormat.Pipe, "admin");

            Assert.False(other.IsDuplicate);
            Assert.Equal(2, _imports.Items.Count);
        }

        [Fact]
        public async Task Secilen_bicime_gore_dogru_parser_kullanilir()
        {
            var bracket = "[01.12.2026 10:15:32] [HATA] (BookController) Kitap güncellenemedi\n";

            var asBracket = await _service.ImportAsync(AsStream(bracket), "b.log", LogFileFormat.Bracket, "admin");

            Assert.Equal(1, asBracket.ImportedCount);
            Assert.Equal(LogLevelType.Error, Assert.Single(_logs.Items).LEVEL);
        }
    }
}
