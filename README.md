# RayTrace

Bu projede Marmarayda çalışan bir trenden gelen GPS ve titreşim sensörü verilerini toplayan, saklayan, canlı takip eden ve titreşim verilerinden ray kusurlarını tespit edilmeye çalışılmıştır.

Canlı Demo: https://haruntren.goktu.com/

## Teknolojiler

- **.NET 11, ASP.NET Core Web API & SignalR**
- **PostgreSQL & EF Core (Npgsql)** 
- **MediatR & FluentValidation** 
- **React, Vite, Leaflet & Tailwind CSS (JavaScript)**
- **xUnit**
- **Serilog & OpenTelemetry**

![Uygulama Ekran Görüntüsü](.github/SCR-20261207-izhs.jpeg)

## Çalıştırma

```bash
docker-compose up --build
```

Servisler başladıktan sonra:
- Web Arayüzü: http://localhost:5173
- Backend ve swagger: http://localhost:5080/swagger
- PostgreSQL: localhost:5432 database ismi: Raytrace1, user: admin, password: admin

İlk açılışta EF Core migration'ları otomatik uygulanır ve iki hazır kullanıcı veritabanına eklenir seeder yardımı ile (dokümanda belirtilmediği ve hızlı ilerlemek için ayrı bir kayıt/register akışı eklenmedi):
- Admin: admin / admin123
- Sıradan kullanıcı: user / user123

Swagger arayüzü (http://localhost:5080/swagger) üzerinden /api/auth/login ile alınan JWT token'ı **Authorize (Bearer)** alanına girerek tüm korumalı uç noktalar doğrudan test edilebilir.

Simülatör, yerel geliştirmede tek seferde ayağa kaldırıp hızlı test edebilmek için repo içinde tutulmuştur, ancak `docker-compose.yml` dosyasında şu an yorum satırındadır. Dışarıdaki simülatör doğrudan `http://localhost:5080` adresine bağlanabilir.

```bash
dotnet run --project simulator/src/DsRailSim -- http://localhost:5080 --hiz 10
```

## Sistem Diyagramı

![Sistem Diyagramı](.github/diagram.jpg)

## Mimari ve Katmanlar

Proje Clean Architecture yaklaşımıyla 4 ana katman ve 1 test projesine ayrıldı:

- **RayTrace.Domain:** Domain katmanı diğer katmanlara veya dış pakete bağımlı değildir.
- **RayTrace.Application:** Query'ler (`GetTrainStatusQuery`, `GetDefectsQuery`, `GetLatestGpsQuery`, `GetLatestRailQuery`), DTO'lar ve arayüzler (`IDefectReadRepository`, `ITelemetryReadRepository`, `ITrainStateStore`, `ITelemetryQueue`). Sadece `RayTrace.Domain`'e bağımlıdır.
- **RayTrace.Infrastructure:** `RayTraceDbContext`, migration'lar, read repository'ler, bellek içi tren durumu (`InMemoryTrainStateStore`) ve `TelemetryQueue`. `Application` ve `Domain`'e bağımlıdır.
- **RayTrace.Api:** Endpointler, SignalR hub'ları ve `TelemetryBatchWriterWorker` hat eşleştirme ve observability ayarları bu katmanda tutulmuştur.
- **RayTrace.UnitTests:** xUnit tabanlı birim test projesi.

**Not:** Proje referans yönü Clean Architecture kuralına uygundur. Ancak iyileştirme alanı olarak `RayTrace.Api` içindeki bazı sınıflar (`AuthController`, `TelemetryHub`, `TelemetryBatchWriterWorker`) yazma işlemlerinde Application katmanını atlayıp doğrudan `RayTraceDbContext`'e erişmektedir.


## Tasarım Desenleri

- **CQRS (MediatR):** Okuma sorguları (`GetTrainStatusQuery`, `GetDefectsQuery` vb.) handler sınıflarına ayrılarak endpoint'ler sade tutuldu.
- **Repository:** Okuma tarafında `IDefectReadRepository` ve `ITelemetryReadRepository` arayüzleri ile Application katmanı EF Core'dan izole edildi.
- **Producer–Consumer (`System.Threading.Channels`):** SignalR hub'ları gelen telemetriyi bekletmeden `TelemetryQueue` kanalına yazar; `TelemetryBatchWriterWorker` arka planda toplu olarak veritabanına aktarır.
- **Dependency Injection:** Tüm servisler, repository'ler ve durum depoları DI container üzerinden yönetilir.

## Veri Erişimi ve Yaşam Döngüsü

- **HTTP İstekleri:** `RayTraceDbContext`, `AddDbContext` ile **Scoped** olarak kayıtlıdır, her HTTP isteği kendi context örneğini kullanır. Okuma sorgularında (`DefectReadRepository`, `TelemetryReadRepository`) gereksiz takip maliyetini önlemek için `AsNoTracking()` kullanılır.
- **Arka Plan Servisi (`TelemetryBatchWriterWorker`):** Uygulama boyunca yaşayan bir `BackgroundService` olduğu için `DbContext` doğrudan enjekte edilmez. Her flush döngüsünde `IServiceScopeFactory.CreateScope()` ile yeni bir scope açılır.
- **SignalR Hub'ları (`GpsHub`, `TelemetryHub`):** Ham telemetri kayıtları doğrudan DB'ye yazılmak yerine `ITelemetryQueue` (singleton) üzerinden kuyruğa bırakılır. `TelemetryHub` içinde kusur tespiti yapıldığında DB erişimi için `IServiceScopeFactory` (singleton) ile kısa ömürlü scope oluşturulur.
- **Transaction:** Projede explicit transaction kullanımı yoktur.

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

## Tamamlanamayan Kısımlar

- **GPS Yokken Konum Tahmini:** GPS sinyali kesildiğinde konum tahmini (`estimate`) ve hata payı (`uncertaintyM`) hesabı yapılmamaktadır, tren konumu yalnızca geçerli GPS verisi geldikçe güncellenir.
- **Test Kapsamı:** Şu an yalnızca `LoginRequestValidator` için birim test yazılmıştır diğer sorgular ve API katmanındaki iş kuralları için test kapsamı eksiktir.
- **Kusur Tespiti İyileştirmeleri:** Kusur tespiti projenin son aşamasında eklendiği için hız bazlı dinamik eşik uyarlaması, aynı geçişte art arda gelen darbeleri tek geçiş sayma ve cihaz saat farkı telafisi henüz eklenmemiştir.
- **Katman Sınırı:** Yukarıda belirtildiği gibi bazı yazma işlemleri (`AuthController`, `TelemetryHub`, `TelemetryBatchWriterWorker`) Application katmanı üzerinden değil doğrudan `RayTraceDbContext` ile yapılmaktadır.

## Geliştirme Notu

Frontend bilgim sınırlı olduğu için harita kullanımı, ray hattının çizimi ve marker yönetimi gibi konularda hangi kütüphaneyi nasıl kullanabileceğimi anlamak adına yapay zekadan fikir aldım. Benzer şekilde backend tarafında ray kusuru tespiti için titreşim sensörü verilerinin (`rms`, `max_micro_rms`, `peak_raw`) nasıl yorumlanacağı konusunda da danıştım.
