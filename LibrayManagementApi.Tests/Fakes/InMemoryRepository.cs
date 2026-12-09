using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;
using System.Linq.Expressions;

namespace LibrayManagementApi.Tests.Fakes
{
    /// <summary>
    /// Veritabanı yerine bellekte çalışan sahte repository.
    /// Business katmanı somut GenericRepository'yi değil interface'leri istediği için (DIP),
    /// testlerde gerçek veritabanı yerine bunu verebiliyoruz.
    /// </summary>
    public class InMemoryRepository<T> : IGenericRepository<T> where T : class
    {
        private int _nextId = 1;
        public List<T> Items { get; } = new();

        private void AssignId(T entity)
        {
            if (entity is BaseEntity e && e.ID == 0)
                e.ID = _nextId++;
        }

        private static int IdOf(T entity) => entity is BaseEntity e ? e.ID : 0;

        public IEnumerable<T> GetAll() => Items.ToList();
        public T? GetById(object id) => Items.FirstOrDefault(x => IdOf(x) == (int)id);
        public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult<IEnumerable<T>>(Items.ToList());
        public Task<T?> GetByIdAsync(int id) => Task.FromResult(Items.FirstOrDefault(x => IdOf(x) == id));
        public Task<IEnumerable<T>> GetWhere(Expression<Func<T, bool>> predicate) =>
            Task.FromResult<IEnumerable<T>>(Items.Where(predicate.Compile()).ToList());

        public bool Insert(T obj) { AssignId(obj); Items.Add(obj); return true; }
        public bool Update(T obj) => true;
        public bool Delete(object id) => Items.RemoveAll(x => IdOf(x) == (int)id) > 0;
        public bool InsertMany(List<T> objList) { objList.ForEach(o => Insert(o)); return true; }
        public void DeleteAll() => Items.Clear();
        public Task<bool> InsertManyAsync(List<T> obj) => Task.FromResult(InsertMany(obj));
        public Task<T> InsertAsync(T entity) { Insert(entity); return Task.FromResult(entity); }
        public Task<T> UpdateAsync(T entity) => Task.FromResult(entity);
        public Task<int> DeleteAsync(int id) => Task.FromResult(Delete(id) ? id : 0);

        public Task<int> AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            var list = entities.ToList();
            list.ForEach(e => Insert(e));
            return Task.FromResult(list.Count);
        }

        public Task<int> DeleteRangeAsync(IEnumerable<T> entities)
        {
            var count = 0;
            foreach (var e in entities.ToList())
                if (Items.Remove(e)) count++;
            return Task.FromResult(count);
        }
    }
}
