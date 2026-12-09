using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;

namespace LibrayManagementApi.Business.Services
{
    /// <summary>
    /// Log yazma, arama ve genel bakış. Yazma için IWriteRepository, okuma için ILogRepository kullanır:
    /// hangi işi yapıyorsa yalnızca ona ait interface'e bağımlıdır (ISP + DIP).
    /// </summary>
    public class LogService : ILogService
    {
        private readonly IWriteRepository<LOG_ENTRY> _logWriter;
        private readonly ILogRepository _logReader;
        private readonly IAnomalyRepository _anomalies;

        public LogService(IWriteRepository<LOG_ENTRY> logWriter, ILogRepository logReader, IAnomalyRepository anomalies)
        {
            _logWriter = logWriter;
            _logReader = logReader;
            _anomalies = anomalies;
        }

        public async Task WriteAsync(LOG_ENTRY entry)
        {
            if (entry.LOGDATE == default)
                entry.LOGDATE = DateTime.Now;

            entry.CREATEDAT = DateTime.Now;
            entry.SOURCE = Truncate(entry.SOURCE, 100);
            entry.MESSAGE = Truncate(entry.MESSAGE, 2000);

            await _logWriter.InsertAsync(entry);
        }

        public Task WriteAsync(LogLevelType level, string source, EventType eventType, string message, string? username = null) =>
            WriteAsync(new LOG_ENTRY
            {
                LOGDATE = DateTime.Now,
                LEVEL = level,
                SOURCE = source,
                EVENTTYPE = eventType,
                MESSAGE = message,
                USERNAME = username,
                ORIGIN = LogOrigin.Api
            });

        public Task<PagedResult<LOG_ENTRY>> SearchAsync(LogSearchFilter filter) => _logReader.SearchAsync(filter);

        public async Task<OverviewDto> GetOverviewAsync()
        {
            // Aynı DbContext üzerinde sorgular sırayla çalışmalıdır (EF Core paralel sorguya izin vermez).
            var levelCounts = await _logReader.CountByLevelAsync();
            var anomalyCount = await _anomalies.CountAsync();
            var highCount = await _anomalies.CountHighSeverityAsync();
            var latest = await _anomalies.GetLatestAsync(5);

            return new OverviewDto
            {
                TotalLogs = levelCounts.Values.Sum(),
                LevelCounts = levelCounts,
                AnomalyCount = anomalyCount,
                HighSeverityAnomalyCount = highCount,
                LatestAnomalies = latest
            };
        }

        private static string Truncate(string? value, int max)
        {
            value ??= string.Empty;
            return value.Length <= max ? value : value[..max];
        }
    }
}
