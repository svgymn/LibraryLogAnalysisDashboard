using LibrayManagementApi.Data;
using LibrayManagementApi.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LibrayManagementApi.DataAccess.Concrete
{
    /// <summary>
    /// Hocanın generic repository'si. Davranışı korunmuştur; yalnızca şu düzeltmeler yapılmıştır:
    /// - _context alanı, türeyen repository'ler (LogRepository, AnomalyRepository) kullanabilsin diye protected yapıldı.
    /// - InsertManyAsync içindeki AddRangeAsync çağrısı await ediliyor.
    /// - Delete / DeleteAsync, bulunamayan kayıtta hata fırlatmak yerine false / 0 döndürüyor.
    /// </summary>
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly LibManagementContext _context;
        private readonly DbSet<T> table;
        static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1, 1);

        public GenericRepository(LibManagementContext context)
        {
            _context = context;
            table = _context.Set<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return table.ToList();
        }

        public T? GetById(object id)
        {
            return table.Find(id);
        }

        public bool Insert(T obj)
        {
            table.Add(obj);
            var result = _context.SaveChanges();

            return result > 0;
        }

        public bool Update(T obj)
        {
            table.Attach(obj);
            _context.Entry(obj).State = EntityState.Modified;

            var result = _context.SaveChanges();

            return result > 0;
        }

        public bool Delete(object id)
        {
            T? existing = table.Find(id);
            if (existing == null)
                return false; // Düzeltme: kayıt yoksa Remove(null) hata veriyordu.

            table.Remove(existing);
            var result = _context.SaveChanges();

            return result > 0;
        }

        public bool InsertMany(List<T> obj)
        {
            table.AddRange(obj);
            var result = _context.SaveChanges();

            return result > 0;
        }

        public async Task<bool> InsertManyAsync(List<T> obj)
        {
            await semaphoreSlim.WaitAsync();

            try
            {
                await table.AddRangeAsync(obj); // Düzeltme: await eksikti.
                var result = await _context.SaveChangesAsync();

                return result > 0;
            }
            finally
            {
                // Semaphore her durumda serbest bırakılmalı, aksi halde sonsuza kadar kilitli kalır.
                semaphoreSlim.Release();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        => await _context.Set<T>().ToListAsync();

        public async Task<T> InsertAsync(T entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity == null)
                return 0; // Düzeltme: kayıt yoksa Remove(null) hata veriyordu.

            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();

            return id;
        }

        public async Task<T?> GetByIdAsync(int id)
        => await _context.Set<T>().FindAsync(id);

        public async Task<T> UpdateAsync(T entity)
        {
            _context.ChangeTracker.Clear();
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<int> AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            await _context.AddRangeAsync(entities, cancellationToken);
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public virtual async Task<IEnumerable<T>> GetWhere(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(predicate).ToListAsync();
        }

        public async Task<int> DeleteRangeAsync(IEnumerable<T> entities)
        {
            _context.RemoveRange(entities);
            return await _context.SaveChangesAsync();
        }

        public void DeleteAll()
        {
            table.RemoveRange(table);
            _context.SaveChanges();
        }
    }
}
