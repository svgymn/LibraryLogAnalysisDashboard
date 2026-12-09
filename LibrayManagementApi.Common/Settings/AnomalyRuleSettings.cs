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
}
