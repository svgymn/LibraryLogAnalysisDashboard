using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Common.Enums;

namespace LibrayManagementApi.Middleware
{
    /// <summary>
    /// Global hata yakalama (İ2). Yakalanmayan her hata burada durur:
    /// - API isteğinde kullanıcıya 500 ve düzgün bir JSON mesajı döner; hata RequestLoggingMiddleware'e
    ///   iletilir ve o isteğin log kaydına eklenir (tek kayıt, seviye Error).
    /// - Panel sayfalarında hata ayrıca loglanır ve kullanıcı hata sayfasına yönlendirilir.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yakalanmayan hata: {Path}", context.Request.Path);

                if (context.Response.HasStarted)
                    throw; // Yanıt gönderilmeye başlandıysa artık değiştirilemez.

                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Items[RequestLoggingMiddleware.ExceptionItemKey] = ex;

                    context.Response.Clear();
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        title = "Beklenmeyen bir hata oluştu.",
                        status = 500,
                        detail = ex.GetBaseException().Message,
                        traceId = context.TraceIdentifier
                    });
                    return;
                }

                await LogPanelErrorAsync(context, ex);
                context.Response.Clear();
                context.Response.Redirect("/Error");
            }
        }

        private async Task LogPanelErrorAsync(HttpContext context, Exception ex)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var logService = scope.ServiceProvider.GetRequiredService<ILogService>();
                var controller = context.GetRouteValue("controller")?.ToString();

                await logService.WriteAsync(
                    LogLevelType.Error,
                    string.IsNullOrEmpty(controller) ? "Panel" : controller + "Controller",
                    EventType.Other,
                    $"{context.Request.Method} {context.Request.Path} | Hata: {ex.GetBaseException().Message}",
                    context.User.Identity?.IsAuthenticated == true ? context.User.Identity.Name : null);
            }
            catch (Exception logEx)
            {
                _logger.LogError(logEx, "Panel hatası loglanamadı.");
            }
        }
    }
}
