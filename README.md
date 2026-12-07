# RayTrace — Ray İzleme Sistemi

Bu projede Marmarayda çalışan bir trenden gelen GPS ve titreşim sensörü verilerini toplayan, saklayan, canlı takip eden ve titreşim verilerinden ray kusurlarını tespit edilmeye çalışılmıştır.

![Uygulama Ekran Görüntüsü](.github/SCR-20261207-hahe.jpeg)

## Kurulum ve Çalıştırma

```bash
docker-compose up --build
```

Servisler başladıktan sonra:
- Web Arayüzü: http://localhost:5173
- Backend ve swagger: http://localhost:5080/swagger
- PostgreSQL: localhost:5432 database ismi: Raytrace1, user: admin, password: admin

İlk açılışta EF Core migration'ları otomatik uygulanır ve iki hazır kullanıcı doğrudan veritabanına eklenir (dokümanda belirtilmediği ve hızlı ilerlemek için ayrı bir kayıt/register akışı eklenmedi):
- Yönetici: admin / admin123
- İzleyici: user / user123

Swagger arayüzü (http://localhost:5080/swagger) üzerinden /api/auth/login ile alınan JWT token'ı **Authorize (Bearer)** alanına girerek tüm korumalı uç noktalar doğrudan test edilebilir.

Simülatör, yerel geliştirmede tek seferde ayağa kaldırıp hızlı test edebilmek için repo içinde tutulmuştur; ancak `docker-compose.yml` dosyasında şu an yorum satırındadır. Dışarıdaki herhangi bir simülatör örneği doğrudan `http://localhost:5080` adresine bağlanabilir:

```bash
dotnet run --project simulator/src/DsRailSim -- http://localhost:5080 --hiz 10
```

İstenirse `docker-compose.yml` içindeki `simulator` servisinin yorum satırları açılarak simülatör de Compose ile birlikte başlatılabilir.

## Sistem Diyagramı

![Sistem Diyagramı](.github/diagram.jpg)

## Mimari ve Katmanlar

Proje Clean Architecture yaklaşımıyla 4 ana katman ve 1 test projesine ayrılmıştır:

- **RayTrace.Domain:** Varlıklar (`GpsRecords`, `RailTelemetry`, `Defect`, `DefectMeasurement`, `User`). Hiçbir katmana veya dış pakete bağımlı değildir.
- **RayTrace.Application:** Query'ler (`GetTrainStatusQuery`, `GetDefectsQuery`, `GetLatestGpsQuery`, `GetLatestRailQuery`), DTO'lar, arayüzler (`IDefectReadRepository`, `ITelemetryReadRepository`, `ITrainStateStore`, `ITelemetryQueue`) ve doğrulayıcılar (`LoginRequestValidator`). Yalnızca `RayTrace.Domain`'e bağımlıdır.
- **RayTrace.Infrastructure:** `RayTraceDbContext`, migration'lar, read repository'ler, bellek içi tren durumu (`InMemoryTrainStateStore`) ve `TelemetryQueue`. `Application` ve `Domain`'e bağımlıdır.
- **RayTrace.Api:** Composition root; REST controller/endpoint'leri, SignalR hub'ları (`GpsHub`, `TelemetryHub`, `DashboardHub`), `TelemetryBatchWriterWorker`, `RailLine` hat eşleştirme yardımcısı ve observability ayarları.
- **RayTrace.UnitTests:** xUnit tabanlı birim test projesi.

**Not:** Proje referans yönü Clean Architecture kuralına uygundur. Ancak iyileştirme alanı olarak `RayTrace.Api` içindeki bazı sınıflar (`AuthController`, `TelemetryHub`, `TelemetryBatchWriterWorker`) yazma işlemlerinde Application katmanını atlayıp doğrudan `RayTraceDbContext`'e erişmektedir.

## Teknoloji Seçimleri

- **.NET 11, ASP.NET Core Web API & SignalR:**
- **PostgreSQL & EF Core (Npgsql):** 
- **MediatR & FluentValidation:** 
- **React, Vite, Leaflet & Tailwind CSS (JavaScript):**
- **xUnit:**
- **Serilog & OpenTelemetry:**

## Tasarım Desenleri

- **CQRS (MediatR):** Okuma sorguları (`GetTrainStatusQuery`, `GetDefectsQuery` vb.) handler sınıflarına ayrılarak endpoint'ler sade tutuldu.
- **Repository:** Okuma tarafında `IDefectReadRepository` ve `ITelemetryReadRepository` arayüzleri ile Application katmanı EF Core'dan izole edildi.
- **Producer–Consumer (`System.Threading.Channels`):** SignalR hub'ları gelen telemetriyi bekletmeden `TelemetryQueue` kanalına yazar; `TelemetryBatchWriterWorker` arka planda toplu olarak veritabanına aktarır.
- **Dependency Injection:** Tüm servisler, repository'ler ve durum depoları DI container üzerinden yönetilir.

## Veri Erişimi ve Yaşam Döngüsü

- **HTTP İstekleri:** `RayTraceDbContext`, `AddDbContext` ile **Scoped** olarak kayıtlıdır; her HTTP isteği kendi context örneğini kullanır. Okuma sorgularında (`DefectReadRepository`, `TelemetryReadRepository`) gereksiz takip maliyetini önlemek için `AsNoTracking()` kullanılır.
- **Arka Plan Servisi (`TelemetryBatchWriterWorker`):** Uygulama boyunca yaşayan bir `BackgroundService` olduğu için `DbContext` doğrudan enjekte edilmez. Her flush döngüsünde `IServiceScopeFactory.CreateScope()` ile yeni bir scope açılmıştır.
- **SignalR Hub'ları (`GpsHub`, `TelemetryHub`):** Ham telemetri kayıtları doğrudan DB'ye yazılmak yerine `ITelemetryQueue` (singleton) üzerinden kuyruğa bırakılır. `TelemetryHub` içinde kusur tespiti yapıldığında DB erişimi için `IServiceScopeFactory` (singleton) ile kısa ömürlü scope oluşturulur.
- **Transaction:** Projede transaction kullanımı yoktur.

## Kusur Tespiti ve Varsayımlar

- Sensör ile GPS anteni arasındaki mesafe sabit `47.5 m` kabul edilmiştir.
- Bir saniyelik titreşim kaydında `Flags & 1 == 1` (clipping) varsa veya `MaxMicroRmsZ / RmsZ > 1.8` ve `(PeakRawZ / 2048.0) / RmsZ > 6.5` koşulları birlikte sağlanıyorsa darbe olarak işaretlenir.
- Birbirine `100 m` mesafe içindeki darbeler aynı kusur altında kümelenir ve kusurun konumu ortalamayla güncellenir.
- `confidence` geçiş sayısına göre kademeli olarak artar 1 geçiş `0.33`, 2 geçiş `0.66`, 3 ve üzeri `1.0`.
- Cihaz saat farkı otomatik hesaplanmamaktadır.

## İsteğe Bağlı Eklenen Özellikler

- Kimlik Doğrulama ve Yetkilendirme: JWT tabanlı giriş (`Admin` / `User` rolleri) ve yönetim paneli.
- Gözlemlenebilirlik: Serilog ve OpenTelemetry.
- CI: GitHub Actions `.github/workflows/docker-image.yml` ile her push ve PR'da birim testlerin çalıştırılması ve Docker imajlarının derlenmesi.

## Tamamlanamayan Kısımlar ve Bilinen Eksikler

- **GPS Yokken Konum Tahmini:** GPS sinyali kesildiğinde konum tahmini (`estimate`) ve hata payı (`uncertaintyM`) hesabı yapılmamaktadır; tren konumu yalnızca geçerli GPS verisi geldikçe güncellenir.
- **Test Kapsamı:** `LoginRequestValidator` ve `RayTrace.Application` içindeki Query Handler'lar (`GetDefectsQuery`, `GetLatestGpsQuery`, `GetLatestRailQuery`, `GetTrainStatusQuery`) arayüzlere bağımlı olduğu için DB ve ağ bağlantısı olmadan test edilebilir durumdadır (`RayTrace.UnitTests` mevcut). Ancak asıl iş kuralları olan kusur tespit/kümeleme/confidence mantığı (`TelemetryHub`), hat eşleştirme (`RailLine`) ve giriş akışı (`AuthController`) şu an `RayTrace.Api` katmanında ve kısmen `RayTraceDbContext`/SignalR ile iç içe olduğundan doğrudan birim test edilememektedir.
- **Kusur Tespiti İyileştirmeleri:** Kusur tespiti projenin son aşamasında eklendiği için hız bazlı dinamik eşik uyarlaması, aynı geçişte art arda gelen darbeleri tek geçiş sayma ve cihaz saat farkı telafisi henüz eklenmemiştir.
- **Katman Sınırı:** Yukarıda belirtildiği gibi bazı yazma işlemleri (`AuthController`, `TelemetryHub`, `TelemetryBatchWriterWorker`) Application katmanı üzerinden değil doğrudan `RayTraceDbContext` ile yapılmaktadır.

## Geliştirme Notu

Frontend bilgim sınırlı olduğu için harita kullanımı, ray hattının çizimi ve marker yönetimi gibi konularda hangi kütüphaneyi nasıl kullanabileceğimi anlamak adına yapay zekaya sorular sorarak fikir aldım. Benzer şekilde backend tarafında ray kusuru tespiti için titreşim sensörü verilerinin (`rms`, `max_micro_rms`, `peak_raw`) nasıl yorumlanacağı konusunda da kavramsal olarak danıştım. Ayrıca gelen telemetri verilerini `System.Threading.Channels` ve `BackgroundService` üzerinden parça parça (chunk/batch) veritabanına yazma yaklaşımını bu projede ilk defa uyguladım; daha önce çalıştığım banka ve e-ticaret altyapılarında bu kadar hızlı sürekli veri gelmediği ve bu yönde bir sorunla karşılaşmadığım için bu yöntemi bilmiyordum, bu kısımda da yapay zekadan destek aldım.
