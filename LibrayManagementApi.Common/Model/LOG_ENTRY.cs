using LibrayManagementApi.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace LibrayManagementApi.Common.Model
{
    /// <summary>
    /// Bir log kaydı (Z1). API'den (middleware) ya da dosya aktarımından (Z2) gelir.
    /// </summary>
    public class LOG_ENTRY : BaseEntity
    {
        /// <summary>Olayın gerçekleştiği tarih ve saat.</summary>
        public DateTime LOGDATE { get; set; }

        public LogLevelType LEVEL { get; set; }

        /// <summary>Kaynak, örneğin "BookController".</summary>
        [MaxLength(100)]
        public string SOURCE { get; set; } = string.Empty;

        public EventType EVENTTYPE { get; set; } = EventType.Other;

        [MaxLength(2000)]
        public string MESSAGE { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? USERNAME { get; set; }

        public LogOrigin ORIGIN { get; set; } = LogOrigin.Api;

        [MaxLength(10)]
        public string? HTTPMETHOD { get; set; }

        [MaxLength(300)]
        public string? REQUESTPATH { get; set; }

        public int? STATUSCODE { get; set; }

        public int? DURATIONMS { get; set; }

        /// <summary>Kayıt dosyadan geldiyse hangi aktarımla geldiği (IMPORT_HISTORY.ID).</summary>
        public int? IMPORTID { get; set; }
    }
}
