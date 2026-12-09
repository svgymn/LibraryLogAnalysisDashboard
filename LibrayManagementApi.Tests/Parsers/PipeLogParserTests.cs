using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Tests.Parsers
{
    public class PipeLogParserTests
    {
        private readonly PipeLogParser _parser = new();

        [Fact]
        public void Gecerli_satir_okunur()
        {
            var ok = _parser.TryParse("2026-12-01 10:15:32 | ERROR | BookController | Kitap güncellenemedi: ID=42", out var entry);

            Assert.True(ok);
            Assert.NotNull(entry);
            Assert.Equal(new DateTime(2026, 12, 1, 10, 15, 32), entry!.LOGDATE);
            Assert.Equal(LogLevelType.Error, entry.LEVEL);
            Assert.Equal("BookController", entry.SOURCE);
            Assert.Equal("Kitap güncellenemedi: ID=42", entry.MESSAGE);
            Assert.Equal(LogOrigin.FileImport, entry.ORIGIN);
        }

        [Theory]
        [InlineData("INFO", LogLevelType.Info)]
        [InlineData("warn", LogLevelType.Warning)]
        [InlineData("WARNING", LogLevelType.Warning)]
        [InlineData("CRITICAL", LogLevelType.Critical)]
        public void Seviyeler_dogru_cevrilir(string level, LogLevelType expected)
        {
            var ok = _parser.TryParse($"2026-12-01 10:00:00 | {level} | X | mesaj", out var entry);

            Assert.True(ok);
            Assert.Equal(expected, entry!.LEVEL);
        }

        [Fact]
        public void Aciklamadaki_dikey_cizgi_bolunmez()
        {
            var ok = _parser.TryParse("2026-12-01 10:00:00 | INFO | X | a | b | c", out var entry);

            Assert.True(ok);
            Assert.Equal("a | b | c", entry!.MESSAGE);
        }

        [Theory]
        [InlineData("bu satır biçime uymuyor")]
        [InlineData("2026-12-01 13:00:00 | DEBUG | BookController | tanımsız seviye")]
        [InlineData("01.12.2026 10:00:00 | INFO | X | yanlış tarih biçimi")]
        [InlineData("2026-12-01 10:00:00 | INFO |  | kaynak boş")]
        [InlineData("")]
        public void Gecersiz_satir_okunamaz(string line)
        {
            var ok = _parser.TryParse(line, out var entry);

            Assert.False(ok);
            Assert.Null(entry);
        }
    }
}
