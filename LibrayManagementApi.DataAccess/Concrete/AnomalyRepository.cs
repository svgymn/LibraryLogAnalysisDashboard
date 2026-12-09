using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Data;
using LibrayManagementApi.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibrayManagementApi.DataAccess.Concrete
{
    public class AnomalyRepository : GenericRepository<ANOMALY>, IAnomalyRepository
    {
        public AnomalyRepository(LibManagementContext context) : base(context)
        {
        }

        public async Task<PagedResult<ANOMALY>> ListAsync(int page, int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 100 ? 25 : pageSize;

            var query = _context.ANOMALY.AsNoTracking();
            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.DETECTEDAT)
                .ThenByDescending(x => x.ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<ANOMALY> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
        }

        public Task<List<ANOMALY>> GetLatestAsync(int count) =>
            _context.ANOMALY.AsNoTracking()
                .OrderByDescending(x => x.DETECTEDAT)
                .ThenByDescending(x => x.ID)
                .Take(count)
                .ToListAsync();

        public Task<int> CountAsync() => _context.ANOMALY.CountAsync();

        public Task<int> CountHighSeverityAsync() =>
            _context.ANOMALY.CountAsync(x => x.SEVERITY == AnomalySeverity.High);

        public Task<int> GetLatestIdAsync() =>
            _context.ANOMALY.OrderByDescending(x => x.ID).Select(x => x.ID).FirstOrDefaultAsync();

        public Task<int> CountAfterIdAsync(int afterId) =>
            _context.ANOMALY.CountAsync(x => x.ID > afterId);

        public Task<List<ANOMALY>> GetAfterIdAsync(int afterId, int max) =>
            _context.ANOMALY.AsNoTracking()
                .Where(x => x.ID > afterId)
                .OrderByDescending(x => x.ID)
                .Take(max)
                .ToListAsync();

        public Task<ANOMALY?> GetWithLogsAsync(int id) =>
            _context.ANOMALY.AsNoTracking()
                .Include(x => x.ANOMALYLOGS)
                    .ThenInclude(al => al.LOGENTRY)
                .FirstOrDefaultAsync(x => x.ID == id);

        public async Task<HashSet<int>> GetLinkedLogIdsAsync(string ruleName)
        {
            var ids = await _context.ANOMALY_LOG
                .Where(al => al.ANOMALY!.RULENAME == ruleName)
                .Select(al => al.LOGENTRYID)
                .ToListAsync();

            return ids.ToHashSet();
        }

        public async Task<ANOMALY> AddWithLogsAsync(ANOMALY anomaly, IEnumerable<int> logIds)
        {
            foreach (var logId in logIds.Distinct())
                anomaly.ANOMALYLOGS.Add(new ANOMALY_LOG { LOGENTRYID = logId });

            await _context.ANOMALY.AddAsync(anomaly);
            await _context.SaveChangesAsync();

            return anomaly;
        }
    }
}
