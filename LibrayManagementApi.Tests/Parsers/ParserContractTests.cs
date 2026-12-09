using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Tests.Parsers
{
    /// <summary>
    /// Liskov ilkesi testi: ILogParser'ı uygulayan HER sınıf aynı sözleşmeye uymalı.
    /// Yeni bir parser eklendiğinde buraya bir satır eklemek yeterli.
    /// </summary>
    public class ParserContractTests
    {
        private static ILogParser Create(string name) => name switch
        {
            nameof(PipeLogParser) => new PipeLogParser(),
            nameof(BracketLogParser) => new BracketLogParser(),
            _ => throw new ArgumentException(name)
        };

        [Theory]
        [InlineData(nameof(PipeLogParser))]
        [InlineData(nameof(BracketLogParser))]
        public void Kendi_ornek_satirini_okuyabilir(string parserName)
        {
            ILogParser parser = Create(parserName);

            var ok = parser.TryParse(parser.ExampleLine, out var entry);

            Assert.True(ok);
            Assert.Equal(LogOrigin.FileImport, entry!.ORIGIN);
            Assert.Equal(LogLevelType.Error, entry.LEVEL);
        }

        [Theory]
        [InlineData(nameof(PipeLogParser))]
        [InlineData(nameof(BracketLogParser))]
        public void Bos_ya_da_anlamsiz_satirda_hata_firlatmaz_false_doner(string parserName)
        {
            ILogParser parser = Create(parserName);

            Assert.False(parser.TryParse("", out _));
            Assert.False(parser.TryParse("   ", out _));
            Assert.False(parser.TryParse("rastgele metin ||| [[[ (((", out _));
        }

        [Theory]
        [InlineData(nameof(PipeLogParser))]
        [InlineData(nameof(BracketLogParser))]
        public void Baska_parserin_satirini_okumaz(string parserName)
        {
            ILogParser parser = Create(parserName);
            var other = parserName == nameof(PipeLogParser) ? new BracketLogParser() : (ILogParser)new PipeLogParser();

            Assert.False(parser.TryParse(other.ExampleLine, out _));
        }
    }
}
