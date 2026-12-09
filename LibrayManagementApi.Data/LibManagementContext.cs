using LibrayManagementApi.Common.Model;
using Microsoft.EntityFrameworkCore;

namespace LibrayManagementApi.Data
{
    public class LibManagementContext : DbContext
    {
        public LibManagementContext(DbContextOptions<LibManagementContext> options) : base(options)
        {
        }

        // Hocanın tabloları (düzeltme: erişim belirteci public yapıldı)
        public DbSet<BOOK> BOOK { get; set; } = null!;
        public DbSet<AUTHOR> AUTHOR { get; set; } = null!;
        public DbSet<CATEGORY> CATEGORY { get; set; } = null!;
        public DbSet<PUBLISHER> PUBLISHER { get; set; } = null!;
        public DbSet<USERS> USERS { get; set; } = null!;
        public DbSet<VW_BOOK> VW_BOOK { get; set; } = null!;

        // Log paneli tabloları
        public DbSet<LOG_ENTRY> LOG_ENTRY { get; set; } = null!;
        public DbSet<ANOMALY> ANOMALY { get; set; } = null!;
        public DbSet<ANOMALY_LOG> ANOMALY_LOG { get; set; } = null!;
        public DbSet<IMPORT_HISTORY> IMPORT_HISTORY { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // VW_BOOK bir view'dır: migration bu tabloyu oluşturmaya çalışmaz.
            // View'ın kendisi DbInitializer içinde SQL ile oluşturulur.
            modelBuilder.Entity<VW_BOOK>().ToView("VW_BOOK");

            // Çoka-çok bağlantı tablosu: birincil anahtar iki kolonun birleşimi.
            modelBuilder.Entity<ANOMALY_LOG>(entity =>
            {
                entity.HasKey(x => new { x.ANOMALYID, x.LOGENTRYID });

                entity.HasOne(x => x.ANOMALY)
                      .WithMany(a => a.ANOMALYLOGS)
                      .HasForeignKey(x => x.ANOMALYID)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.LOGENTRY)
                      .WithMany()
                      .HasForeignKey(x => x.LOGENTRYID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // İ6: Sık filtrelenen ve sıralanan alanlara indeks.
            // Log arama tarihe göre sıralar ve seviyeye göre filtreler; kurallar kaynağa göre gruplar.
            modelBuilder.Entity<LOG_ENTRY>().HasIndex(x => x.LOGDATE);
            modelBuilder.Entity<LOG_ENTRY>().HasIndex(x => x.LEVEL);
            modelBuilder.Entity<LOG_ENTRY>().HasIndex(x => x.SOURCE);
            modelBuilder.Entity<ANOMALY>().HasIndex(x => x.DETECTEDAT);
            modelBuilder.Entity<IMPORT_HISTORY>().HasIndex(x => x.FILEHASH); // İ4: tekrar kontrolü hızlı olsun

            // Dosyadan gelen log kaydı, ait olduğu aktarıma bağlanır.
            modelBuilder.Entity<LOG_ENTRY>()
                        .HasOne<IMPORT_HISTORY>()
                        .WithMany()
                        .HasForeignKey(x => x.IMPORTID)
                        .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
