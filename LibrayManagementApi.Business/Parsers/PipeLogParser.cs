using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using System.Globalization;

namespace LibrayManagementApi.Business.Parsers
{
    /// <summary>
    /// A biçimi: "2026-12-01 10:15:32 | ERROR | BookController | Kitap güncellenemedi: ID=42"
    /// </summary>
    public class PipeLogParser : ILogParser
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        public LogFileFormat Format => LogFileFormat.Pipe;
        public string DisplayName => "A biçimi (dikey çizgili)";
        public string ExampleLine => "2026-12-01 10:15:32 | ERROR | BookController | Kitap güncellenemedi: ID=42";

        public bool TryParse(string line, out LOG_ENTRY? entry)
        {
            entry = null;
            if (string.IsNullOrWhiteSpace(line))
                return false;

            // En fazla 4 parça: açıklamanın içinde "|" geçse bile bölünmez.
            var parts = line.Split('|', 4);
            if (parts.Length != 4)
                return false;

            if (!DateTime.TryParseExact(parts[0].Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return false;

            if (!TryParseLevel(parts[1].Trim(), out var level))
                return false;

            var source = parts[2].Trim();
            var message = parts[3].Trim();
            if (source.Length == 0 || message.Length == 0)
                return false;

            entry = new LOG_ENTRY
            {
                LOGDATE = date,
                LEVEL = level,
                SOURCE = Truncate(source, 100),
                MESSAGE = Truncate(message, 2000),
                EVENTTYPE = EventType.Other,
                ORIGIN = LogOrigin.FileImport
            };
            return true;
        }

        private static bool TryParseLevel(string value, out LogLevelType level)
        {
            switch (value.ToUpperInvariant())
            {
                case "INFO": level = LogLevelType.Info; return true;
                case "WARN":
                case "WARNING": level = LogLevelType.Warning; return true;
                case "ERROR": level = LogLevelType.Error; return true;
                case "CRITICAL": level = LogLevelType.Critical; return true;
                default: level = default; return false;
            }
        }

        private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
    }
}
