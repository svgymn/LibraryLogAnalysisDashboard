using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Data;
using LibrayManagementApi.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibrayManagementApi.DataAccess.Concrete
{
    /// <summary>
    /// Hocanın GenericRepository'sinden türer, yani onun tüm metotlarını hazır alır (LSP:
    /// bir LogRepository, IGenericRepository&lt;LOG_ENTRY&gt; beklenen her yerde kullanılabilir).
    /// Üstüne log'a özel sorguları ekler.
    /// </summary>
    public class LogRepository : GenericRepository<LOG_ENTRY>, ILogRepository
    {
        public LogRepository(LibManagementContext context) : base(context)
        {
        }

        public async Task<PagedResult<LOG_ENTRY>> SearchAsync(LogSearchFilter filter)
        {
            var page = filter.Page < 1 ? 1 : filter.Page;
            var pageSize = filter.PageSize is < 1 or > 100 ? 25 : filter.PageSize;

            IQueryable<LOG_ENTRY> query = _context.LOG_ENTRY.AsNoTracking();

            if (filter.From.HasValue)
                query = query.Where(x => x.LOGDATE >= filter.From.Value);

            if (filter.To.HasValue)
            {
                // Bitiş tarihi gün olarak verilir; o günün tamamı dahil edilir.
                var toExclusive = filter.To.Value.Date.AddDays(1);
                query = query.Where(x => x.LOGDATE < toExclusive);
            }

            if (filter.Level.HasValue)
                query = query.Where(x => x.LEVEL == filter.Level.Value);

            if (!string.IsNullOrWhiteSpace(filter.Text))
            {
                var text = filter.Text.Trim();
                query = query.Where(x => x.MESSAGE.Contains(text));
            }

            var total = await query.CountAsync();

            // Kullanıcının seçtiği yöne göre sırala. Aynı saniyedeki kayıtlar ID ile sabit sırada kalır.
            var ordered = filter.Ascending
                ? query.OrderBy(x => x.LOGDATE).ThenBy(x => x.ID)
                : query.OrderByDescending(x => x.LOGDATE).ThenByDescending(x => x.ID);

            var items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<LOG_ENTRY>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public Task<int> CountAsync() => _context.LOG_ENTRY.CountAsync();

        public async Task<Dictionary<LogLevelType, int>> CountByLevelAsync()
        {
            var rows = await _context.LOG_ENTRY
                .GroupBy(x => x.LEVEL)
                .Select(g => new { Level = g.Key, Count = g.Count() })
                .ToListAsync();

            // Hiç kaydı olmayan seviyeler de 0 olarak görünsün.
            var result = Enum.GetValues<LogLevelType>().ToDictionary(l => l, _ => 0);
            foreach (var row in rows)
                result[row.Level] = row.Count;

            return result;
        }

        public Task<List<LOG_ENTRY>> GetAllOrderedAsync() =>
            _context.LOG_ENTRY.AsNoTracking()
                .OrderBy(x => x.LOGDATE)
                .ThenBy(x => x.ID)
                .ToListAsync();
    }
}
