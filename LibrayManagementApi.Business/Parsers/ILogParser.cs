using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Parsers
{
    /// <summary>
    /// Bir log dosyası biçimini okuyan sınıfların ortak sözleşmesi (E4).
    /// Liskov ilkesi: ImportService hangi parser gelirse gelsin onu aynı şekilde çağırır
    /// ve sonucu aynı şekilde işler. Yeni bir biçim eklemek için yeni bir sınıf yazmak yeterlidir.
    /// </summary>
    public interface ILogParser
    {
        LogFileFormat Format { get; }

        /// <summary>Ekranda gösterilecek ad, örneğin "A biçimi (dikey çizgili)".</summary>
        string DisplayName { get; }

        /// <summary>Kullanıcıya gösterilecek örnek satır.</summary>
        string ExampleLine { get; }

        /// <summary>
        /// Bir satırı okumaya çalışır. Satır biçime uymuyorsa false döner ve entry null olur.
        /// Hata fırlatmaz; okunamayan satır sayımı ImportService'in işidir.
        /// </summary>
        bool TryParse(string line, out LOG_ENTRY? entry);
    }
}
