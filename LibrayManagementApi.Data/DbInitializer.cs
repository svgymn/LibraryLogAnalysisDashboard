using Microsoft.EntityFrameworkCore;

namespace LibrayManagementApi.Data
{
    /// <summary>
    /// Uygulama açılırken veritabanını hazırlar:
    /// 1) Bekleyen migration'ları uygular (tablolar yoksa oluşturulur).
    /// 2) VW_BOOK view'ı yoksa oluşturur.
    /// </summary>
    public static class DbInitializer
    {
        public static async Task InitializeAsync(LibManagementContext context)
        {
            if (!context.Database.GetMigrations().Any())
            {
                throw new InvalidOperationException(
                    "Projede henüz migration yok. Solution klasöründe şu komutu çalıştırın: " +
                    "dotnet ef migrations add InitialCreate --project LibrayManagementApi.Data --startup-project LibrayManagementApi");
            }

            await context.Database.MigrateAsync();

            // CREATE VIEW, bir batch'in ilk komutu olmak zorunda olduğu için EXEC içinde çalıştırılır.
            await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'dbo.VW_BOOK', N'V') IS NULL
EXEC(N'CREATE VIEW dbo.VW_BOOK AS
SELECT  B.ID,
        B.NAME,
        B.NUMBEROFPAGES,
        ISNULL(P.NAME, N'''') AS PUBLISHERNAME,
        ISNULL(C.NAME, N'''') AS CATEGORYNAME,
        ISNULL(A.NAME, N'''') AS AUTHORNAME,
        B.DATEOFPUBLICATIONS
FROM dbo.BOOK B
LEFT JOIN dbo.PUBLISHER P ON P.ID = B.PUBLISHERID
LEFT JOIN dbo.CATEGORY  C ON C.ID = B.CATEGORYID
LEFT JOIN dbo.AUTHOR    A ON A.ID = B.AUTHORID')");
        }
    }
}
