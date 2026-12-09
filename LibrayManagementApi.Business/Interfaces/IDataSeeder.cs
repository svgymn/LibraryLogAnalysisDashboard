namespace LibrayManagementApi.Business.Interfaces
{
    public interface IDataSeeder
    {
        /// <summary>Boş veritabanına başlangıç kullanıcılarını ve örnek kütüphane verisini ekler.</summary>
        Task SeedAsync();
    }
}
