using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Tests.Parsers
{
    public class BracketLogParserTests
    {
        private readonly BracketLogParser _parser = new();

        [Fact]
        public void Gecerli_satir_okunur()
        {
            var ok = _parser.TryParse("[01.12.2026 10:15:32] [HATA] (BookController) Kitap güncellenemedi: ID=42", out var entry);

            Assert.True(ok);
            Assert.Equal(new DateTime(2026, 12, 1, 10, 15, 32), entry!.LOGDATE);
            Assert.Equal(LogLevelType.Error, entry.LEVEL);
            Assert.Equal("BookController", entry.SOURCE);
            Assert.Equal("Kitap güncellenemedi: ID=42", entry.MESSAGE);
        }

        [Theory]
        [InlineData("BILGI", LogLevelType.Info)]
        [InlineData("BİLGİ", LogLevelType.Info)]
        [InlineData("uyari", LogLevelType.Warning)]
        [InlineData("KRİTİK", LogLevelType.Critical)]
        public void Turkce_seviyeler_ve_I_harfi_desteklenir(string level, LogLevelType expected)
        {
            var ok = _parser.TryParse($"[01.12.2026 10:00:00] [{level}] (X) mesaj", out var entry);

            Assert.True(ok);
            Assert.Equal(expected, entry!.LEVEL);
        }

        [Theory]
        [InlineData("02.12.2026 11:05:00 HATA köşeli parantez yok")]
        [InlineData("[2026-12-01 10:00:00] [HATA] (X) yanlış tarih biçimi")]
        [InlineData("[01.12.2026 10:00:00] [DEBUG] (X) tanımsız seviye")]
        [InlineData("[01.12.2026 10:00:00] [HATA] kaynak yok")]
        public void Gecersiz_satir_okunamaz(string line)
        {
            Assert.False(_parser.TryParse(line, out var entry));
            Assert.Null(entry);
        }
    }
}
