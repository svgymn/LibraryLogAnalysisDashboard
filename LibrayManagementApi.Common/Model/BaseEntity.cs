using System.ComponentModel.DataAnnotations;

namespace LibrayManagementApi.Common.Model
{
    /// <summary>
    /// Ortak entity (E1). Tüm tablolarda tekrar eden ID ve CREATEDAT alanları burada tanımlanır.
    /// Hocanın entity'leri de artık bu sınıftan türer.
    /// </summary>
    public abstract class BaseEntity
    {
        [Key]
        public int ID { get; set; }

        public DateTime CREATEDAT { get; set; } = DateTime.Now;
    }
}
