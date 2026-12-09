# Log Analizi ve Anomali Tespit Paneli

Kütüphane Yönetim Sistemi (LMS) için log analizi ve anomali tespit paneli. Proje, hocanın
[LibrayManagementApi](https://github.com/olcernaim/LibrayManagementApi) reposunun üzerine kurulmuştur;
hocanın katmanları korunmuş, Business katmanı ve Razor View panel ekranları eklenmiştir.

## Ne yapar?

- **Otomatik log:** `/api` ile başlayan her istek; tarih, seviye, kaynak, olay türü, açıklama, kullanıcı, durum kodu ve süreyle kaydedilir.
- **Dosyadan aktarma:** İki farklı metin biçimindeki log dosyası içe aktarılır; eklenen ve okunamayan satır sayısı gösterilir.
- **Arama:** Tarih, seviye ve açıklama metniyle filtreleme, sayfalama.
- **Genel bakış:** Toplam kayıt, seviye dağılımı, uyarı sayısı.
- **Analiz kuralları:** Kısa sürede tekrarlanan hatalar ve anahtar ifadeler uyarı üretir.
- **Uyarı detayı:** Tespit zamanı, kural ve uyarıyı oluşturan kayıtlar.
- **Giriş ve roller:** Cookie ile giriş, PBKDF2 ile şifre hash'leme, Admin ve Kütüphaneci rolleri.

## Katmanlar

```
LibrayManagementApi.Common      Entity'ler (BaseEntity), enum'lar, DTO'lar, ayar sınıfları
LibrayManagementApi.Data        LibManagementContext (EF Core), DbInitializer, Migrations
LibrayManagementApi.DataAccess  IReadRepository, IWriteRepository, IGenericRepository, LogRepository, AnomalyRepository
LibrayManagementApi.Business    Servisler, ILogParser + parser'lar, IAnomalyRule + kurallar, şifre hash'leme
LibrayManagementApi             API controller'ları, panel controller'ları, Razor View'lar, middleware, Program.cs
```

Bağımlılık yönü: `Common ← Data ← DataAccess ← Business ← LibrayManagementApi`. Tüm servisler
`Program.cs` içinde kaydedilir ve constructor üzerinden verilir.

## SOLID nerede?

| İlke | Yer |
|---|---|
| SRP | Middleware'ler, LogService, ImportService, AnomalyDetector, AuthService ayrı işler yapar |
| OCP | Yeni kural ya da dosya biçimi için yeni sınıf yazılır; AnomalyDetector ve ImportService değişmez |
| LSP | `IAnomalyRule` (RepeatedErrorRule, KeywordRule) ve `ILogParser` (PipeLogParser, BracketLogParser) birbirinin yerine kullanılabilir; LogRepository, IGenericRepository yerine geçebilir |
| ISP | `IGenericRepository` = `IReadRepository` + `IWriteRepository`; LogService okuma ve yazma için ayrı interface'ler kullanır |
| DIP | Controller → servis interface'i → repository interface'i; somut sınıflar yalnızca `Program.cs`'te |

## Kurulum

Gerekenler: **.NET 8 SDK**, **SQL Server Express** (ya da LocalDB), **Visual Studio 2022** veya VS Code.

1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/svgymn/LibraryLogAnalysisDashboard.git
   cd LibraryLogAnalysisDashboard
   ```
2. `LibrayManagementApi/appsettings.json` içindeki bağlantı dizesini kendi SQL Server'ınıza göre düzenleyin:
   ```json
   "ConnectionString": "Server=localhost\\SQLEXPRESS;Database=LibraryLogDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```
   LocalDB kullanıyorsanız: `Server=(localdb)\\MSSQLLocalDB;Database=LibraryLogDb;Trusted_Connection=True;TrustServerCertificate=True`
3. EF Core aracını kurun (bir kez):
   ```bash
   dotnet tool install --global dotnet-ef --version 9.0.0
   ```
4. İlk migration'ı oluşturun (solution klasöründe):
   ```bash
   dotnet ef migrations add InitialCreate --project LibrayManagementApi.Data --startup-project LibrayManagementApi
   ```
5. Çalıştırın:
   ```bash
   dotnet run --project LibrayManagementApi
   ```
   Uygulama açılırken veritabanını oluşturur, `VW_BOOK` view'ını ekler ve başlangıç kullanıcılarını yazar.
6. Tarayıcıda `http://localhost:5281` adresini açın. Swagger: `http://localhost:5281/swagger`.

### Başlangıç kullanıcıları

| Kullanıcı adı | Şifre | Rol |
|---|---|---|
| `admin` | `Admin123!` | Admin |
| `kutuphaneci` | `Kutuphane123!` | Librarian |

Teslimden ya da yayından önce şifreleri değiştirin.

## Hızlı deneme

1. `admin` ile giriş yapın.
2. **Dosya aktarma** ekranında `SampleLogs/ornek_A_bicimi.log` dosyasını "A biçimi" ile aktarın: 10 kayıt eklenir, 2 satır okunamaz.
3. `SampleLogs/ornek_B_bicimi.log` dosyasını "B biçimi" ile aktarın: 9 kayıt eklenir, 1 satır okunamaz.
4. **Genel bakış** ekranında **Analizi çalıştır**'a basın: tekrarlanan hata ve anahtar ifade uyarıları oluşur.
5. **Uyarılar** ekranından bir uyarıyı açıp bağlı kayıtları inceleyin.
6. Swagger'dan `PUT /api/Book` ile var olmayan bir kitabı (ör. `"ID": 999`) birkaç kez güncellemeyi deneyin: her deneme Error olarak loglanır ve analiz bunları tek uyarıda toplar.

## Kural ayarları

`appsettings.json` → `AnomalyRules`:

```json
"AnomalyRules": {
  "RepeatedError": { "WindowMinutes": 5, "Threshold": 3 },
  "Keyword": { "Keywords": [ "yetkisiz", "unauthorized", "timeout", "zaman aşımı", "sql injection" ] }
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

Birim testleri, ek kurallar (başarısız giriş, mesai dışı yoğunluk), uyarı durumu, veritabanı indeksleri,
aynı dosyanın iki kez aktarılmasını engelleme, API için JWT, RequestId, otomatik analiz, CSV dışa aktarma,
dosya biçimini otomatik tanıma, e-posta bildirimi.
