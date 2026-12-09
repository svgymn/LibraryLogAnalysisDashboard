using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Models
{
    /// <summary>Enum değerlerinin ekranda görünen Türkçe karşılıkları ve rozet stilleri.</summary>
    public static class UiText
    {
        public static string Level(LogLevelType level) => level switch
        {
            LogLevelType.Info => "Bilgi",
            LogLevelType.Warning => "Uyarı",
            LogLevelType.Error => "Hata",
            LogLevelType.Critical => "Kritik",
            _ => level.ToString()
        };

        public static string LevelCss(LogLevelType level) => level switch
        {
            LogLevelType.Info => "lvl-info",
            LogLevelType.Warning => "lvl-warning",
            LogLevelType.Error => "lvl-error",
            LogLevelType.Critical => "lvl-critical",
            _ => "lvl-info"
        };

        public static string LevelIcon(LogLevelType level) => level switch
        {
            LogLevelType.Info => "bi-info-circle",
            LogLevelType.Warning => "bi-exclamation-triangle",
            LogLevelType.Error => "bi-x-octagon",
            LogLevelType.Critical => "bi-radioactive",
            _ => "bi-circle"
        };

        public static string Severity(AnomalySeverity severity) => severity switch
        {
            AnomalySeverity.Low => "Düşük",
            AnomalySeverity.Medium => "Orta",
            AnomalySeverity.High => "Yüksek",
            _ => severity.ToString()
        };

        public static string SeverityCss(AnomalySeverity severity) => severity switch
        {
            AnomalySeverity.Low => "sev-low",
            AnomalySeverity.Medium => "sev-medium",
            AnomalySeverity.High => "sev-high",
            _ => "sev-low"
        };

        public static string Rule(string ruleName) => ruleName switch
        {
            "RepeatedError" => "Tekrarlanan hata",
            "Keyword" => "Anahtar ifade",
            "FailedLogin" => "Başarısız giriş",
            "OffHoursActivity" => "Mesai dışı yoğunluk",
            _ => ruleName
        };

        public static string Event(EventType type) => type switch
        {
            EventType.Request => "İstek",
            EventType.Create => "Ekleme",
            EventType.Update => "Güncelleme",
            EventType.Delete => "Silme",
            EventType.Login => "Giriş",
            EventType.LoginFailed => "Başarısız giriş",
            EventType.Logout => "Çıkış",
            EventType.Imported => "Aktarım",
            _ => "Diğer"
        };

        public static string Role(UserRole role) => role switch
        {
            UserRole.Admin => "Yönetici",
            UserRole.Librarian => "Kütüphaneci",
            _ => "Üye"
        };

        public static string Origin(LogOrigin origin) => origin == LogOrigin.FileImport ? "Dosya" : "API";
    }
}
