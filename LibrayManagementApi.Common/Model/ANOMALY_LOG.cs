namespace LibrayManagementApi.Common.Model
{
    /// <summary>
    /// Uyarı ile log kaydı arasındaki çoka-çok bağlantı tablosu.
    /// Birincil anahtar (ANOMALYID, LOGENTRYID) ikilisidir; bu yüzden BaseEntity'den türemez.
    /// </summary>
    public class ANOMALY_LOG
    {
        public int ANOMALYID { get; set; }
        public int LOGENTRYID { get; set; }

        public ANOMALY? ANOMALY { get; set; }
        public LOG_ENTRY? LOGENTRY { get; set; }
    }
}
