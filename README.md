# Log Analizi ve Anomali Tespit Paneli

Kütüphane Yönetim Sistemi (LMS) için log analizi ve anomali tespit paneli. Proje, hocanın
[LibrayManagementApi](https://github.com/olcernaim/LibrayManagementApi) reposunun üzerine kurulmuştur;
hocanın katmanları korunmuş, Business katmanı ve Razor View panel ekranları eklenmiştir.

## Ne yapar?

- **Otomatik log:** `/api` ile başlayan her istek; tarih, seviye, kaynak, olay türü, açıklama, kullanıcı, durum kodu ve süreyle kaydedilir.
- **Dosyadan aktarma:** İki farklı metin biçimindeki log dosyası içe aktarılır; eklenen ve okunamayan satır sayısı gösterilir.
- **Arama:** Tarih, seviye ve açıklama metniyle filtreleme, sayfalama.
- **Genel bakış:** Toplam kayıt, seviye dağılımı, uyarı sayısı.
- **Analiz kuralları:** Kısa sürede tekrarlanan hatalar, anahtar ifadeler, çok sayıda başarısız giriş ve mesai dışı yoğunluk uyarı üretir.
- **Tekrar aktarım engeli:** Aynı içerikteki dosya ikinci kez aktarılmaz.
- **Uyarı detayı:** Tespit zamanı, kural ve uyarıyı oluşturan kayıtlar.
- **Kişiselleştirme:** Koyu/açık tema, vurgu rengi, daraltılabilir menü, yeni uyarı rozeti ve ekran bildirimi (isteğe bağlı sesli). Tercihler tarayıcıda saklanır.
- **Giriş ve roller:** Cookie ile giriş, PBKDF2 ile şifre hash'leme, Admin ve Kütüphaneci rolleri.
- **Kullanıcı yönetimi:** Yönetici kullanıcı ekler, rol değiştirir, hesabı aktif değil olarak işaretler, şifre sıfırlar ve siler; herkes kendi şifresini değiştirebilir. Kendi hesabını ve son aktif yöneticiyi kimse silemez ya da aktif değil yapamaz.

## Katmanlar

```
LibrayManagementApi.Common      Entity'ler (BaseEntity), enum'lar, DTO'lar, ayar sınıfları
LibrayManagementApi.Data        LibManagementContext (EF Core), DbInitializer, Migrations
LibrayManagementApi.DataAccess  IReadRepository, IWriteRepository, IGenericRepository, LogRepository, AnomalyRepository
LibrayManagementApi.Business    Servisler, ILogParser + parser'lar, IAnomalyRule + kurallar, şifre hash'leme
LibrayManagementApi             API controller'ları, panel controller'ları, Razor View'lar, middleware, Program.cs
LibrayManagementApi.Tests       xUnit birim testleri (parser'lar, kurallar, şifre hash'leme, ImportService)
```

Bağımlılık yönü: `Common ← Data ← DataAccess ← Business ← LibrayManagementApi`. Tüm servisler
`Program.cs` içinde kaydedilir ve constructor üzerinden verilir.

## SOLID nerede?

| İlke | Yer |
|---|---|
| SRP | Middleware'ler, LogService, ImportService, AnomalyDetector, AuthService ayrı işler yapar |
| OCP | Yeni kural ya da dosya biçimi için yeni sınıf yazılır; AnomalyDetector ve ImportService değişmez |
| LSP | `IAnomalyRule` (RepeatedErrorRule, KeywordRule, FailedLoginRule, OffHoursActivityRule) ve `ILogParser` (PipeLogParser, BracketLogParser) birbirinin yerine kullanılabilir; `RuleContractTests` ve `ParserContractTests` bunu testle kanıtlar. LogRepository, IGenericRepository yerine geçebilir |
| ISP | `IGenericRepository` = `IReadRepository` + `IWriteRepository`; LogService okuma ve yazma için ayrı interface'ler kullanır |
| DIP | Controller → servis interface'i → repository interface'i; somut sınıflar yalnızca `Program.cs`'te. Bu sayede `ImportServiceTests` veritabanı yerine bellekteki sahte repository'lerle çalışır |

## Kurulum

Gerekenler (hepsi ücretsiz): **.NET 8 SDK**, **SQL Server Express** veya **LocalDB**, **Git**, isteğe bağlı **Visual Studio 2026 Community**
(kurulumda "ASP.NET ve web geliştirme" iş yükünü seçin; LocalDB de bununla gelir).

1. Repoyu klonlayın:
   ```powershell
   git clone https://github.com/svgymn/LibraryLogAnalysisDashboard.git
   cd LibraryLogAnalysisDashboard
   ```
2. `LibrayManagementApi/appsettings.json` içindeki bağlantı dizesini seçin. **LocalDB önerilir**, çünkü ek yetki gerektirmez:
   ```json
   "ConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=LibraryLogDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```
   SQL Server Express kullanacaksanız:
   ```json
   "ConnectionString": "Server=localhost\\SQLEXPRESS;Database=LibraryLogDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```
   LocalDB'nin kurulu olup olmadığını `sqllocaldb info` komutuyla görebilirsiniz.
3. EF Core aracını kurun (bir kez), sonra terminali kapatıp açın:
   ```powershell
   dotnet tool install --global dotnet-ef --version 9.0.0
   ```
4. Migration'ları kontrol edin. `LibrayManagementApi.Data/Migrations` klasörü repoda varsa bu adımı atlayın.
   Yoksa ya da entity'lerde değişiklik yaptıysanız yeni bir migration oluşturun:
   ```powershell
   dotnet ef migrations add <MigrationAdi> --project LibrayManagementApi.Data --startup-project LibrayManagementApi
   ```
5. Çalıştırın:
   ```powershell
   dotnet run --project LibrayManagementApi
   ```
   Uygulama açılırken veritabanını oluşturur, migration'ları uygular, `VW_BOOK` view'ını ekler ve başlangıç kullanıcılarını yazar.
6. Tarayıcıda `http://localhost:5281` adresini açın. Swagger: `http://localhost:5281/swagger`.

### Sık karşılaşılan hatalar

| Hata | Neden | Çözüm |
|---|---|---|
| `CREATE DATABASE permission denied in database 'master'` | Windows kullanıcınızın SQL Server Express'te veritabanı oluşturma yetkisi yok | Bağlantı dizesini LocalDB'ye çevirin (2. adım) |
| `A network-related or instance-specific error` | SQL Server çalışmıyor ya da instance adı farklı | Hizmetler'de "SQL Server (SQLEXPRESS)" çalışıyor mu bakın; instance adını kontrol edin |
| `Projede henüz migration yok` | Migrations klasörü yok | 4. adımdaki komutu çalıştırın |
| `pending changes` / `PendingModelChangesWarning` | Entity'ler değişmiş ama migration oluşturulmamış | 4. adımdaki komutla yeni bir migration oluşturun |
| `dotnet ef ... not recognized` | Araç yeni kuruldu, terminal görmüyor | Terminali kapatıp açın |

## Testler

```powershell
dotnet test
```

86 birim testi; parser'ları, dört analiz kuralını, şifre hash'lemeyi, girişi, kullanıcı yönetimi kurallarını ve dosya aktarımını (tekrar aktarım engeli dahil) kontrol eder.
`RuleContractTests` ve `ParserContractTests`, aynı interface'i uygulayan bütün sınıfların aynı sözleşmeye uyduğunu (Liskov) doğrular.
Testler veritabanı kullanmaz.

### Başlangıç kullanıcıları

| Kullanıcı adı | Şifre | Rol |
|---|---|---|
| `admin` | `Admin123!` | Admin |
| `kutuphaneci` | `Kutuphane123!` | Librarian |

Teslimden ya da yayından önce şifreleri **Kullanıcılar** ekranından ya da sol alttaki anahtar simgesinden (Şifremi değiştir) değiştirin.

## Hızlı deneme

1. `admin` ile giriş yapın.
2. **Dosya aktarma** ekranında `SampleLogs/ornek_A_bicimi.log` dosyasını "A biçimi" ile aktarın: 10 kayıt eklenir, 2 satır okunamaz.
3. `SampleLogs/ornek_B_bicimi.log` dosyasını "B biçimi" ile aktarın: 9 kayıt eklenir, 1 satır okunamaz.
4. Aynı dosyayı tekrar aktarmayı deneyin: "Bu dosya daha önce aktarılmış" uyarısı çıkar, kayıt eklenmez.
5. **Genel bakış** ekranında **Analizi çalıştır**'a basın: tekrarlanan hata ve anahtar ifade uyarıları oluşur.
6. **Uyarılar** ekranından bir uyarıyı açıp bağlı kayıtları inceleyin.
7. Çıkış yapıp `admin` kullanıcısıyla 5 kez yanlış şifre girin, sonra doğru şifreyle girip analizi tekrar çalıştırın: "Başarısız giriş" uyarısı oluşur.
8. Swagger'dan `PUT /api/Book` ile var olmayan bir kitabı (ör. `"ID": 999`) birkaç kez güncellemeyi deneyin: her deneme Error olarak loglanır ve analiz bunları tek uyarıda toplar.

## Kural ayarları

`appsettings.json` → `AnomalyRules`:

```json
"AnomalyRules": {
  "RepeatedError": { "WindowMinutes": 5, "Threshold": 3 },
  "Keyword": { "Keywords": [ "yetkisiz", "unauthorized", "timeout", "zaman aşımı", "sql injection" ] },
  "FailedLogin": { "WindowMinutes": 10, "Threshold": 5 },
  "OffHours": { "StartHour": 8, "EndHour": 20, "Threshold": 20 }
}
```

## Log dosya biçimleri

A biçimi (dikey çizgili):
```
2026-12-01 10:15:32 | ERROR | BookController | Kitap güncellenemedi: ID=42
```
Seviyeler: `INFO`, `WARNING`/`WARN`, `ERROR`, `CRITICAL`

B biçimi (köşeli parantezli):
```
[01.12.2026 10:15:32] [HATA] (BookController) Kitap güncellenemedi: ID=42
```
Seviyeler: `BILGI`, `UYARI`, `HATA`, `KRITIK` (Türkçe İ ile de yazılabilir)

## API uç noktaları (yeni)

| Yöntem | Yol | Yetki |
|---|---|---|
| GET | `/api/logs?From=&To=&Level=&Text=&Page=` | Giriş yapmış |
| GET | `/api/logs/overview` | Giriş yapmış |
| GET | `/api/anomalies`, `/api/anomalies/{id}` | Giriş yapmış |
| POST | `/api/anomalies/analyze` | Admin |
| POST | `/api/import` (multipart: `file`, `format`) | Admin |

Hocanın uç noktaları (`/api/Book`, `/api/User`, `/api/Author`, `/api/Category`) eskisi gibi çalışır ve otomatik loglanır.

## Sonraki sürüm için planlananlar

Uyarıyı "incelendi" olarak işaretleme, API için JWT, RequestId, otomatik analiz, CSV dışa aktarma,
dosya biçimini otomatik tanıma, e-posta bildirimi, .NET 10'a geçiş.
