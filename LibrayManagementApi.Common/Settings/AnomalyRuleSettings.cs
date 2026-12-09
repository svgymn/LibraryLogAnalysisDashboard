namespace LibrayManagementApi.Common.Settings
{
    /// <summary>
    /// appsettings.json içindeki "AnomalyRules" bölümü (İ3).
    /// Program.cs bu sınıfı doldurup Singleton olarak kaydeder (hocanın Settings örneğiyle aynı yöntem).
    /// </summary>
    public class AnomalyRuleSettings
    {
        public RepeatedErrorSettings RepeatedError { get; set; } = new();
        public KeywordSettings Keyword { get; set; } = new();
        public FailedLoginSettings FailedLogin { get; set; } = new();
        public OffHoursSettings OffHours { get; set; } = new();
    }

    public class RepeatedErrorSettings
    {
        /// <summary>Hataların sayıldığı zaman penceresi (dakika).</summary>
        public int WindowMinutes { get; set; } = 5;

        /// <summary>Pencere içinde en az kaç hata olursa uyarı üretilir.</summary>
        public int Threshold { get; set; } = 3;
    }

    public class KeywordSettings
    {
        public List<string> Keywords { get; set; } = new();
    }

    public class FailedLoginSettings
    {
        public int WindowMinutes { get; set; } = 10;
        public int Threshold { get; set; } = 5;
    }

    public class OffHoursSettings
    {
        /// <summary>Mesainin başladığı saat (dahil).</summary>
        public int StartHour { get; set; } = 8;

        /// <summary>Mesainin bittiği saat (bu saatten itibaren mesai dışı).</summary>
        public int EndHour { get; set; } = 20;

        /// <summary>Bir günde mesai dışında en az kaç API işlemi olursa uyarı üretilir.</summary>
        public int Threshold { get; set; } = 20;
    }
}
