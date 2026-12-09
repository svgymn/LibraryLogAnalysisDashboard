using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Enums;
using LibrayManagementApi.Common.Model;
using System.Diagnostics;

namespace LibrayManagementApi.Middleware
{
    /// <summary>
    /// /api ile başlayan her isteği otomatik loglar (Z1, İ1).
    /// Hocanın controller'larına tek satır bile eklemeden tüm API işlemleri kayıt altına alınır.
    /// Bu sınıfın tek işi loglamaktır (SRP).
    /// </summary>
    public class RequestLoggingMiddleware
    {
        /// <summary>ExceptionHandlingMiddleware yakaladığı hatayı bu anahtarla HttpContext.Items'a koyar.</summary>
        public const string ExceptionItemKey = "LogPanel.Exception";

        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Path.StartsWithSegments("/api"))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                await WriteLogAsync(context, stopwatch.ElapsedMilliseconds);
            }
        }

        private async Task WriteLogAsync(HttpContext context, long elapsedMs)
        {
            try
            {
                var exception = context.Items[ExceptionItemKey] as Exception;
                var status = context.Response.StatusCode;
                var request = context.Request;

                var level = exception != null || status >= 500 ? LogLevelType.Error
                          : status >= 400 ? LogLevelType.Warning
                          : LogLevelType.Info;

                var message = $"{request.Method} {request.Path}{request.QueryString} → {status} ({elapsedMs} ms)";
                if (exception != null)
                    message += $" | Hata: {exception.GetBaseException().Message}";

                var entry = new LOG_ENTRY
                {
                    LOGDATE = DateTime.Now,
                    LEVEL = level,
                    SOURCE = GetSource(context),
                    EVENTTYPE = GetEventType(request.Method),
                    MESSAGE = message,
                    USERNAME = context.User.Identity?.IsAuthenticated == true ? context.User.Identity.Name : null,
                    ORIGIN = LogOrigin.Api,
                    HTTPMETHOD = request.Method,
                    REQUESTPATH = Truncate(request.Path.Value ?? string.Empty, 300),
                    STATUSCODE = status,
                    DURATIONMS = (int)Math.Min(elapsedMs, int.MaxValue)
                };

                // Log, isteğin DbContext'inden AYRI bir scope ile yazılır. Böylece istek sırasında
                // veritabanı hatası olsa bile (ör. bozuk bir UPDATE) log kaydı bundan etkilenmez.
                using var scope = _scopeFactory.CreateScope();
                var logService = scope.ServiceProvider.GetRequiredService<ILogService>();
                await logService.WriteAsync(entry);
            }
            catch (Exception ex)
            {
                // Log yazılamasa bile kullanıcının isteği bozulmamalı.
                _logger.LogError(ex, "İstek logu veritabanına yazılamadı.");
            }
        }

        private static string GetSource(HttpContext context)
        {
            var controller = context.GetRouteValue("controller")?.ToString();
            if (!string.IsNullOrEmpty(controller))
                return controller + "Controller";

            // Route bulunamadıysa (ör. 404) yolun ikinci parçası kullanılır: /api/Book/... -> Book
            var segments = context.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
            return segments is { Length: > 1 } ? segments[1] : "API";
        }

        private static EventType GetEventType(string method) => method.ToUpperInvariant() switch
        {
            "POST" => EventType.Create,
            "PUT" or "PATCH" => EventType.Update,
            "DELETE" => EventType.Delete,
            _ => EventType.Request
        };

        private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
    }
}
