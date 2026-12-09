using System.Linq.Expressions;

namespace LibrayManagementApi.DataAccess.Interfaces
{
    /// <summary>
    /// Sadece okuma metotları (E5 – Interface Segregation).
    /// Yalnızca veri okuyan bir servis bu interface'i ister; yazma metotlarını görmez.
    /// </summary>
    public interface IReadRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? GetById(object id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetWhere(Expression<Func<T, bool>> predicate);
    }
}
