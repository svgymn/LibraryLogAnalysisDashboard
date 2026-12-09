using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Dtos;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;

namespace LibrayManagementApi.Tests.Fakes
{
    /// <summary>Yazılan logları sadece bir listede tutan sahte log servisi.</summary>
    public class FakeLogService : ILogService
    {
        public List<LOG_ENTRY> Written { get; } = new();

        public Task WriteAsync(LOG_ENTRY entry)
        {
            Written.Add(entry);
            return Task.CompletedTask;
        }

        public Task WriteAsync(LogLevelType level, string source, EventType eventType, string message, string? username = null) =>
            WriteAsync(new LOG_ENTRY { LEVEL = level, SOURCE = source, EVENTTYPE = eventType, MESSAGE = message, USERNAME = username, LOGDATE = DateTime.Now });

        public Task<PagedResult<LOG_ENTRY>> SearchAsync(LogSearchFilter filter) => Task.FromResult(new PagedResult<LOG_ENTRY>());
        public Task<OverviewDto> GetOverviewAsync() => Task.FromResult(new OverviewDto());
    }
}
