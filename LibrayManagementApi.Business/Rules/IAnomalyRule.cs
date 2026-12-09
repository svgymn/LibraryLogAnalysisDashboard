using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Business.Rules
{
    /// <summary>
    /// Analiz kurallarının ortak sözleşmesi (Z5, Tasarım gereksinimi 3).
    /// Liskov ilkesi: AnomalyDetector, IAnomalyRule tipindeki her kuralı aynı şekilde çağırır;
    /// hangi kuralın geldiğini bilmesine gerek yoktur. Her kural:
    ///  - verilen kayıtları değiştirmez,
    ///  - hata fırlatmaz, bir şey bulamazsa boş liste döner,
    ///  - sonucu AnomalyResult biçiminde döner.
    /// </summary>
    public interface IAnomalyRule
    {
        /// <summary>Kuralın benzersiz adı; ANOMALY.RULENAME alanına yazılır.</summary>
        string Name { get; }

        /// <summary>Kuralın kısa açıklaması (ekranda gösterilir).</summary>
        string Description { get; }

        /// <param name="logs">Tarihe göre sıralı log kayıtları.</param>
        IReadOnlyList<AnomalyResult> Evaluate(IReadOnlyList<LOG_ENTRY> logs);
    }
}
