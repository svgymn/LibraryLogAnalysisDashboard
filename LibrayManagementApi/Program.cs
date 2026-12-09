using LibrayManagementApi.Business.Interfaces;
using LibrayManagementApi.Business.Parsers;
using LibrayManagementApi.Business.Rules;
using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Business.Services;
using LibrayManagementApi.Common.Settings;
using LibrayManagementApi.Data;
using LibrayManagementApi.DataAccess.Concrete;
using LibrayManagementApi.DataAccess.Interfaces;
using LibrayManagementApi.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace LibrayManagementApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ---------------------------------------------------------------
            // 1) MVC + API
            // ---------------------------------------------------------------
            // AddControllersWithViews hem hocanın API controller'larını hem de panelin Razor View'larını çalıştırır.
            builder.Services.AddControllersWithViews();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ---------------------------------------------------------------
            // 2) Veri erişimi (hocanın kayıtları + yeni repository'ler)
            // ---------------------------------------------------------------
            builder.Services.AddDbContext<LibManagementContext>(p => p.UseSqlServer(builder.Configuration.GetSection("Settings:ConnectionString")?.Value));

            // Aynı GenericRepository sınıfı üç farklı interface ile istenebilir (ISP):
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped(typeof(IReadRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped(typeof(IWriteRepository<>), typeof(GenericRepository<>));

            builder.Services.AddScoped<ILogRepository, LogRepository>();
            builder.Services.AddScoped<IAnomalyRepository, AnomalyRepository>();

            // ---------------------------------------------------------------
            // 3) Ayarlar (İ3) – hocanın Settings örneğindeki gibi Singleton olarak kaydedilir
            // ---------------------------------------------------------------
            var ruleSettings = builder.Configuration.GetSection("AnomalyRules").Get<AnomalyRuleSettings>() ?? new AnomalyRuleSettings();
            builder.Services.AddSingleton(ruleSettings);

            // ---------------------------------------------------------------
            // 4) Business katmanı
            // ---------------------------------------------------------------
            // Aynı interface'e birden fazla sınıf kaydedilir. ImportService ve AnomalyDetector
            // bunları IEnumerable<...> olarak alır ve hepsini aynı şekilde kullanır (Liskov + DIP).
            builder.Services.AddSingleton<ILogParser, PipeLogParser>();
            builder.Services.AddSingleton<ILogParser, BracketLogParser>();

            builder.Services.AddSingleton<IAnomalyRule, RepeatedErrorRule>();
            builder.Services.AddSingleton<IAnomalyRule, KeywordRule>();
            builder.Services.AddSingleton<IAnomalyRule, FailedLoginRule>();      // E3
            builder.Services.AddSingleton<IAnomalyRule, OffHoursActivityRule>(); // E3

            builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

            builder.Services.AddScoped<ILogService, LogService>();
            builder.Services.AddScoped<IImportService, ImportService>();
            builder.Services.AddScoped<IAnomalyDetector, AnomalyDetector>();
            builder.Services.AddScoped<IAnomalyService, AnomalyService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IDataSeeder, DataSeeder>();

            // ---------------------------------------------------------------
            // 5) Giriş (G1): cookie ile kimlik doğrulama
            // ---------------------------------------------------------------
            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                    options.Cookie.HttpOnly = true;
                    options.Cookie.Name = "LogPanel.Auth";

                    // API isteklerinde giriş sayfasına yönlendirmek yerine 401/403 döndür.
                    options.Events.OnRedirectToLogin = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/api"))
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        else
                            context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    };
                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/api"))
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        else
                            context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    };
                });
            builder.Services.AddAuthorization();

            var app = builder.Build();

            // ---------------------------------------------------------------
            // 6) Veritabanını hazırla: migration'lar, VW_BOOK view'ı, başlangıç verisi
            // ---------------------------------------------------------------
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<LibManagementContext>();
                await DbInitializer.InitializeAsync(context);

                var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
                await seeder.SeedAsync();
            }

            // ---------------------------------------------------------------
            // 7) HTTP pipeline (sıra önemlidir)
            // ---------------------------------------------------------------
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseMiddleware<RequestLoggingMiddleware>();     // İ1: önce bu çalışır, en son o loglar
            app.UseMiddleware<ExceptionHandlingMiddleware>();  // İ2: içerideki hataları yakalar

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers(); // API: hocanın controller'ları + api/logs, api/anomalies, api/import
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Dashboard}/{action=Index}/{id?}"); // Panel ekranları

            await app.RunAsync();
        }
    }
}
