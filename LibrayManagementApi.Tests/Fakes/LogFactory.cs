using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.Common.Settings;

namespace LibrayManagementApi.Tests.Fakes
{
    /// <summary>Testlerde kısa yoldan log kaydı ve ayar üretmek için.</summary>
    public static class LogFactory
    {
        private static int _id = 1000;
        public static readonly DateTime Day = new(2026, 12, 1);

        public static LOG_ENTRY Log(string time, LogLevelType level = LogLevelType.Info, string source = "BookController",
            string message = "işlem", EventType eventType = EventType.Request, string? user = null, LogOrigin origin = LogOrigin.Api) =>
            new()
            {
                ID = _id++,
                LOGDATE = Day + TimeSpan.Parse(time),
                LEVEL = level,
                SOURCE = source,
                MESSAGE = message,
                EVENTTYPE = eventType,
                USERNAME = user,
                ORIGIN = origin
            };

        public static AnomalyRuleSettings Settings() => new()
        {
            RepeatedError = new RepeatedErrorSettings { WindowMinutes = 5, Threshold = 3 },
            Keyword = new KeywordSettings { Keywords = new() { "yetkisiz", "unauthorized", "timeout" } },
            FailedLogin = new FailedLoginSettings { WindowMinutes = 10, Threshold = 5 },
            OffHours = new OffHoursSettings { StartHour = 8, EndHour = 20, Threshold = 3 }
        };
    }
}
