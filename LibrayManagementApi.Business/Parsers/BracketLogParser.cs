using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LibrayManagementApi.Business.Parsers
{
    /// <summary>
    /// B biçimi: "[01.12.2026 10:15:32] [HATA] (BookController) Kitap güncellenemedi: ID=42"
    /// </summary>
    public class BracketLogParser : ILogParser
    {
        private const string DateFormat = "dd.MM.yyyy HH:mm:ss";

        private static readonly Regex LineRegex = new(
            @"^\[(?<date>[^\]]+)\]\s*\[(?<level>[^\]]+)\]\s*\((?<source>[^)]+)\)\s*(?<message>.+)$",
            RegexOptions.Compiled);

        public LogFileFormat Format => LogFileFormat.Bracket;
        public string DisplayName => "B biçimi (köşeli parantezli)";
        public string ExampleLine => "[01.12.2026 10:15:32] [HATA] (BookController) Kitap güncellenemedi: ID=42";

        public bool TryParse(string line, out LOG_ENTRY? entry)
        {
            entry = null;
            if (string.IsNullOrWhiteSpace(line))
                return false;

            var match = LineRegex.Match(line.Trim());
            if (!match.Success)
                return false;

            if (!DateTime.TryParseExact(match.Groups["date"].Value.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return false;

            if (!TryParseLevel(match.Groups["level"].Value.Trim(), out var level))
                return false;

            var source = match.Groups["source"].Value.Trim();
            var message = match.Groups["message"].Value.Trim();
            if (source.Length == 0 || message.Length == 0)
                return false;

            entry = new LOG_ENTRY
            {
                LOGDATE = date,
                LEVEL = level,
                SOURCE = source.Length <= 100 ? source : source[..100],
                MESSAGE = message.Length <= 2000 ? message : message[..2000],
                EVENTTYPE = EventType.Other,
                ORIGIN = LogOrigin.FileImport
            };
            return true;
        }

        private static bool TryParseLevel(string value, out LogLevelType level)
        {
            // "BİLGİ" ve "BILGI" ikisi de kabul edilsin diye Türkçe İ harfi I'ya çevrilir.
            var normalized = value.ToUpper(new CultureInfo("tr-TR")).Replace('İ', 'I');
            switch (normalized)
            {
                case "BILGI": level = LogLevelType.Info; return true;
                case "UYARI": level = LogLevelType.Warning; return true;
                case "HATA": level = LogLevelType.Error; return true;
                case "KRITIK": level = LogLevelType.Critical; return true;
                default: level = default; return false;
            }
        }
    }
}
