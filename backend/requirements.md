# DS Rail Simulator — Backend Entegrasyon ve Teknik Şartname

## 1. Genel Bakış
`ds-rail-sim` uygulaması, Marmaray B1 hattında (**Halkalı ⇄ Gebze**, `75.650,6 m`, 43 istasyon) çalışan bir treni simüle eden bir **SignalR istemcisidir**. Backend sunucusu, bu simülatörün bağlanacağı iki SignalR hub'ını sunmalı, gelen telemetri akışını güvenilir biçimde alıp saklamalı, GPS ve titreşim verilerini eşleştirerek ray kusurlarını tespit ve konumlandırmalıdır.

- **Protokol:** DsXr v2 (ASP.NET Core SignalR)
- **Simülatör çalıştırma örneği:**
  ```bash
  dotnet run --project src/DsRailSim -- http://localhost:5080 --hiz 10
  ```

---

## 2. SignalR Hub Sözleşmesi

Simülatör, verilen `<host>` altında **iki ayrı SignalR hub'ına** bağlanır ve her kayıt için hub üzerindeki `ingest` metodunu çağırır (SignalR metot adları büyük/küçük harf duyarsızdır; C#'ta `Ingest` olabilir).

| Cihaz | Hub Yolu | Query Parametresi | Gönderim Sıklığı |
|---|---|---|---|
| GPS | `<host>/gps-telemetry` | `?routerId=<id>` (ör. `MR-GPS-512`) | Sinyal varken saniyede 1 |
| Titreşim (RAIL) | `<host>/feature-telemetry` | `?routerId=<id>` (ör. `MR-RTR-207`) | Hareket halindeyken saniyede 1, dururken 10 saniyede 1 |

### Metot ve Hata Kuralları
- **Çağrı imzası:** Her `InvokeAsync("ingest", message)` çağrısında **tek bir kayıt** gönderilir, dönüş değeri beklenmez (`Task`).
- **Zaman aşımı (Timeout):** İstemci çağrı başına **10 saniye** timeout uygular. `Ingest` metodu hızlı dönmelidir (ağır işleme arka plan kuyruğunda yapılmalıdır).
- **Teslim / Tekrar / Red semantiği:**
  - Metot hatasız tamamlanırsa kayıt **teslim edildi** sayılır.
  - Metot `HubException` fırlatırsa kayıt **reddedildi** sayılır ve cihaz aynı kaydı **tekrar göndermez**.
  - Bağlantı kopması, timeout veya diğer sunucu hatalarında cihaz kaydı kuyruğuna geri koyar ve **sonra yeniden gönderir**.
- **Opsiyonel sunucu mesajı:** Sunucu isterse istemciye `server_message` olayıyla tek parametreli metin/obje gönderebilir (zorunlu değildir).

---

## 3. Gelen Veri Şemaları (JSON & Tipler)

### 3.1. GPS Kaydı (`/gps-telemetry`)

```json
{
  "routerId": "MR-GPS-512",
  "msgId": 1834,
  "payload": {
    "ts": "2026-11-17T09:41:07Z",
    "lat": 41.0034871,
    "lon": 28.9771205,
    "route": "Marmaray: Halkalı - Gebze"
  }
}
```

| Alan | Tip | Açıklama |
|---|---|---|
| `routerId` | `string` | GPS cihazının kimliği. |
| `msgId` | `long` | Cihaz bazında artan benzersiz sıra numarası (`1, 2, 3, ...`). |
| `payload.ts` | `string` (ISO-8601 UTC) | Format: `yyyy-MM-ddTHH:mm:ssZ`. GPS saatidir, **referans doğru zaman** kabul edilir. |
| `payload.lat` | `double` | Enlem (7 ondalık). |
| `payload.lon` | `double` | Boylam (7 ondalık). |
| `payload.route` | `string` | Yön bilgisi: `"Marmaray: Halkalı - Gebze"` veya `"Marmaray: Gebze - Halkalı"`. |

---

### 3.2. Titreşim / RAIL Kaydı (`/feature-telemetry`)

```json
{
  "routerId": "MR-RTR-207",
  "unitId": "2f6c0b8e-1234-5678-9abc-def012345678",
  "msgId": 912,
  "payload": {
    "uuid": "2f6c0b8e-1234-5678-9abc-def012345678",
    "mid": 912,
    "can_id": 3,
    "ts": "2026-11-17T09:41:05.412Z",
    "source_row_id": 912,
    "record_type": "rail",
    "rail_record": {
      "session_id": 4127,
      "sequence": 38,
      "first_sample_index": 18734000,
      "rms_x": 0.05121,
      "rms_y": 0.06873,
      "rms_z": 0.08544,
      "max_micro_rms_x": 0.0712,
      "max_micro_rms_y": 0.0951,
      "max_micro_rms_z": 0.1188,
      "peak_raw_x": 611,
      "peak_raw_y": 702,
      "peak_raw_z": 1033,
      "peak_offset_x": 417,
      "peak_offset_y": 88,
      "peak_offset_z": 731,
      "sample_count": 1000,
      "flags": 0
    }
  }
}
```

#### Üst Seviye ve `payload` Alanları

| Alan | Tip | Açıklama |
|---|---|---|
| `routerId` | `string` | Sensörün bağlı olduğu router/cihaz kimliği. |
| `unitId`, `payload.uuid` | `string` (GUID) | Sensör kimliği (ikisi aynı değerdir). |
| `msgId`, `payload.mid`, `payload.source_row_id` | `long` | Kaydın benzersiz sıra numarası (üçü aynı değerdir). |
| `payload.can_id` | `int` | Sensörün trendeki CAN ağ adresi (ör. `3`). |
| `payload.ts` | `string` (ISO-8601 UTC) | Format: `yyyy-MM-ddTHH:mm:ss.fffZ`. 1 saniyelik pencerenin **başlangıç anı** (sensörün kendi saatiyle). |
| `payload.record_type` | `string` | Her zaman `"rail"`. |

#### `payload.rail_record` Alanları

Sensör 1000 Hz (saniyede 1000 örnek) ölçüm alır ve her 1 saniyeyi tek kayıtta özetler. Eksenler: **x** = hareket yönü, **y** = yanal, **z** = dikey (ray kusurları en çok **z** ekseninde görünür).

| Alan | Tip | Açıklama |
|---|---|---|
| `session_id` | `long` | Tren her istasyondan kalktığında yeni oturum başlar ve 1 artar. |
| `sequence` | `long` | Oturum içindeki kayıt sırası (`0, 1, 2, ...`). |
| `first_sample_index` | `long` | Sensör açıldığından beri alınan toplam örnek sayacı (her pencere +1000 artar). |
| `sample_count` | `int` | Penceredeki örnek sayısı; her zaman `1000` (1 sn). |
| `rms_x`, `rms_y`, `rms_z` | `double` | 1 saniyelik ortalama titreşim (`g` cinsinden). Tren hızı arttıkça yükselir. |
| `max_micro_rms_x`, `_y`, `_z` | `double` | Saniye içindeki en hareketli kısa dilimin titreşimi (`g` cinsinden). Kısa sert darbeler burada belirginleşir. |
| `peak_raw_x`, `peak_raw_y`, `peak_raw_z` | `int` | Saniyedeki en sert darbenin ham sensör değeri (`2048 sayım = 1 g`, üst sınır `32767`). |
| `peak_offset_x`, `peak_offset_y`, `peak_offset_z` | `int` | İlgili eksendeki en sert darbenin pencere başlangıcından kaç ms sonra geldiği (`0–999`). |
| `flags` | `int` | Durum bitleri. **Bit 0 (`flags & 1 == 1`)** ise en az bir eksende darbe `32767` sınırında kırpılmıştır (clipping). |

---

## 4. Backend'in Yönetmesi Gereken Saha Koşulları ve Kurallar

1. **Zaman Hızlandırma (`--hiz`):** Simülatör 1x–60x hızda çalıştırılabilir. Hız > 1 iken `payload.ts` gerçek duvar saatinin önüne geçer. Backend hiçbir zaman sunucu saatini (`UtcNow`) ölçüm zamanı olarak kullanmamalı, **her zaman kayıtlardaki `ts` değerlerini** esas almalıdır.
2. **Tekrar (Duplicate) ve Sırasız (Out-of-Order) Kayıtlar:**
   - Simülatör teslim edilen kayıtların yaklaşık **%1,5'ini bilerek tekrar** gönderir.
   - Hücresel bağlantı kopmaları (20–420 sn) sırasında kayıtlar cihazda birikir; bağlantı gelince 25'lik gruplar halinde **kısmen karıştırılmış sırada** ve canlı akışla dönüşümlü gönderilir.
   - Backend **`(routerId, msgId)`** ile idempotent kayıt/tekilleştirme yapmalı ve zaman sıralı analizde geç gelen kayıtları hesaba katmalıdır.
3. **GPS Gürültüsü ve Kesintileri:**
   - Normal GPS sapması ~4–5 m civarındadır; ancak yaklaşık **%2 olasılıkla 25–70 m'lik ani konum sıçramaları (outlier)** oluşur.
   - Tünellerde ve rastgele sinyal kayıplarında (5–900 sn) GPS kaydı hiç üretilmez. Konumlandırma için hat geometrisi üzerine iz düşüm (map matching) ve boşluklarda enterpolasyon gerekir.
4. **Saat Senkronizasyonu Yok (Offset + Drift):**
   - Titreşim sensörünün saati GPS saatiyle senkron **değildir**. Başlangıçta birkaç saniyelik sabit fark (offset, ör. ±1–4 sn) ve zamanla yavaş kayma (drift, ör. ±60 ppm) bulunur.
   - Durma/kalkma anları (RAIL'de `session_id` artışı ve 1 sn ↔ 10 sn gönderim sıklığı değişimi; GPS'te istasyon duruş/kalkışları) üzerinden saat farkı tahmin edilmelidir.
5. **Darbenin Tam Zamanı:**
   - Sensör saatindeki darbe anı: `darbe_ts = rail_payload.ts + (peak_offset_z / 1000.0)` saniye.
   - GPS zamanına çevrilerek o andaki tren konumu hesaplanmalıdır.
6. **Fiziksel Sensör Konum Farkı:**
   - Titreşim sensörü, GPS anteninden hat boyunca **47,5 m Halkalı tarafındadır**.
   - Tren yön değiştirirken dönmez (ters yöne sürülür); bu yüzden ofset **her iki yönde de Halkalı tarafına doğrudur**:
     `sensorChainageM = gpsChainageM - 47.5` (Halkalı = `0 m`, Gebze = `75650.6 m`).
7. **Kusur Sinyali ve Yanlış Pozitifler:**
   - Normal titreşim (`rms`) hızla birlikte artar; bu nedenle kusur tespitinde hıza duyarlı/göreceli metrikler (ör. `peak_raw_z / rms_z`, `max_micro_rms_z / rms_z` veya hıza göre normalize edilmiş eşik) kullanılmalıdır.
   - Arada tek seferlik rastgele (spurious) darbeler oluşabilir ve gerçek kusurların bir kısmında geçiş sırasında daha düşük genlik ölçülebilir. Bu yüzden tek darbe yerine **birden fazla geçişte (gidiş/dönüş) aynı hat metresi civarında kümelenen darbeler** gerçek ray kusuru olarak doğrulanmalıdır.

---

## 5. Hat Verisi (`data/marmaray.json`) Yapısı

Simülatörle aynı hat geometrisini kullanmak için `data/marmaray.json` dosyası backend'e dahil edilmelidir.

```json
{
  "name": "Marmaray: Halkalı - Gebze",
  "ref": "B1",
  "lengthM": 75650.6,
  "track": [[41.0184846, 28.7666865], ...],
  "stations": [{ "name": "Halkalı", "chainageM": 0.0 }, ...],
  "tunnels": [{ "fromM": 21200.0, "toM": 34800.0 }, ...]
}
```

- `track`: Halkalı'dan Gebze'ye sıralı `[lat, lon]` koordinatları (ardışık noktalar arası Haversine mesafesiyle chainage/metre hesabı yapılır).
- `stations`: 43 istasyonun adı ve Halkalı'dan metre cinsinden uzaklığı (`chainageM`).
- `tunnels`: Tünel kesimlerinin başlangıç ve bitiş metreleri (`fromM`, `toM`).

---

## 6. Önerilen Backend Bileşenleri

1. **SignalR Ingest Katmanı:** `/gps-telemetry` ve `/feature-telemetry` hub'ları + hızlı kuyruklama (`Channel<T>`).
2. **Kalıcı Depolama:** `(routerId, msgId)` unique constraint'li `gps_records` ve `rail_records` tabloları.
3. **Map Matching & Enterpolasyon:** `marmaray.json` üzerinden GPS → `chainageM` dönüşümü, outlier filtreleme ve tünel/kesinti enterpolasyonu.
4. **Saat Senkronizasyonu:** GPS hareket/duruş profili ile RAIL `session_id` / frekans değişimlerinden `clockOffset` (+ opsiyonel `drift`) tahmini.
5. **Kusur Tespiti & Kümeleme:** Hıza normalize darbe tespiti, `-47.5 m` sensör ofseti uygulaması ve konumsal kümeleme (clustering).
6. **REST / Canlı API:** Tespit edilen kusurlar, trenin anlık durumu ve cihaz bağlantı/backlog sağlığı için endpoint'ler.
