namespace LibrayManagementApi.Common.Enums
{
    /// <summary>
    /// Log seviyesi (Z7). Adı "LogLevel" değil, çünkü .NET'in Microsoft.Extensions.Logging.LogLevel türüyle çakışır.
    /// </summary>
    public enum LogLevelType
    {
        Info = 1,
        Warning = 2,
        Error = 3,
        Critical = 4
    }
}
