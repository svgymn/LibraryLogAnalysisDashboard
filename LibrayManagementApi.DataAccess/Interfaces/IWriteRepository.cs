namespace LibrayManagementApi.DataAccess.Interfaces
{
    /// <summary>
    /// Sadece yazma metotları (E5 – Interface Segregation).
    /// </summary>
    public interface IWriteRepository<T> where T : class
    {
        bool Insert(T obj);
        bool Update(T obj);
        bool Delete(object id);
        bool InsertMany(List<T> objList);
        void DeleteAll();
        Task<bool> InsertManyAsync(List<T> obj);
        Task<T> InsertAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<int> DeleteAsync(int id);
        Task<int> AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
        Task<int> DeleteRangeAsync(IEnumerable<T> entities);
    }
}
