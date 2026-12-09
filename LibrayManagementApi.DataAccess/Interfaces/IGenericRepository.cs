namespace LibrayManagementApi.DataAccess.Interfaces
{
    /// <summary>
    /// Hocanın generic repository interface'i. Metotları artık iki küçük interface'te tanımlı;
    /// bu interface ikisini birleştirir. Bu yüzden hocanın controller'ları hiç değişmeden çalışır.
    /// </summary>
    public interface IGenericRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : class
    {
    }
}
