# Oto Servis SaaS — Mimari ve Veri Modeli Taslağı

Durum: İlk taslak; açık kararlar tamamlanmadan üretime hazır bir tasarım değildir. Kaynaklar: `Oto_Servis_SaaS_Mimari_Sartnamesi.docx`, `Oto_Servis_SaaS_Mimari_Plani.xlsx` ve proje sahibinin 22 Kasım 2026 tarihli açıklamaları.

## 1. Kapsam ve alınan kararlar

- Bağımsız .NET 10 backend ve React frontend; JSON üzerinden sürümlü REST API. PostgreSQL ve EF Core.
- Her servis bir tenant'tır. Servis çalışanları aynı panelde aynı işlevleri kullanır. Randevu modülü ve müşteriye canlı iş takibi yoktur.
- Her e-posta adresi sistem genelinde yalnızca bir kullanıcı hesabına aittir. Her kullanıcı hesabı tek bir servise bağlıdır; girişte e-posta ve parola ile hesap bulunur ve servis bu hesaptan belirlenir. Aynı e-posta başka bir serviste ikinci hesap açmak için kullanılamaz.
- Her servisin müşteri ve araç kaydı kendisine aittir. VIN mevcutsa servis içinde normalize edilerek kontrol edilir. Başka serviste aynı VIN için bağımsız bir araç kaydı açılır. Mevcut yerel araç kaydındaki müşteri ve plaka güncellenebilir.
- Herkese açık VIN araması yalnızca tamamlanmış/teslim edilmiş işlerin tarihini, işletme adını ve yayımlanmaya uygun işlem açıklamalarını gösterir. QR aynı ekranın VIN içeren URL'sini açar. VIN gizleme veya hash gerekmiyor. Herkese açık sonuç, mevcut/önceki müşteriyi, plakayı, fiyatı, iletişim bilgilerini, özel notları ve fotoğrafları içermez.
- İş emri tamamlandığında ya da teslim edildiğinde borca ve genel geçmişe yansır; devam eden işler ayrı gösterilir. Tahsilat için vade tanımlanmaz; ödenmemiş tutar gösterilir, 'gecikmiş tahsilat' ifadesi kullanılmaz.
- Bakım kilometresi bilinen son kilometreden, aradan geçen süreden ve yıllık 12.000 km varsayılanından tahmin edilir; gerçek ölçüm gibi sunulmaz.

## 2. Açık kararlar ve öneriler

1. **Kayıt:** Herkesin servis hesabı açması mı, davet/onay mı? İlk sürümde açık kayıt varsayılmamıştır.
2. **İş emri:** İzin verilen durum geçişleri, tamamlanmış iş düzenleme/iptali, stoğa iade ve ön ödeme kuralları onaylanmalı. Öneri: `Completed`/`Delivered` kaydı sessizce değiştirilemez; düzeltme için açık, izlenebilir işlem gerekir.
3. **Tahsilat:** Bir müşterinin ödemesi iş emirlerine nasıl dağıtılır, fazla ödeme/iade kabul edilir mi? Kasa dağılımında kısmi ödemenin parça, işçilik ve KDV'ye nasıl ayrılacağı da belirlenmeli.
4. **Stok ve satın alma:** Negatif stok, alış faturası düzeltme/iptal, tedarikçi ödemesi ve KDV/yuvarlama kuralları belirlenmeli.
5. **Genel geçmiş:** Herkese açıklanacak işlem metninin nasıl oluşturulacağı ve yanlış/kişisel bilgi içeren kaydın nasıl düzeltileceği kararlaştırılmalı. Serbest iç notlar yayımlanmamalıdır.
6. **VIN:** VIN'in opsiyonel olup olmadığı, 17 karaktere uymayan eski araçların kabulü ve aynı serviste tekrarlı kayıtların birleştirilmesi kararlaştırılmalı. Taslakta VIN opsiyonel, varsa 17 karakter ve tenant içinde benzersizdir. VIN olmayan araçta genel geçmiş bulunmaz.
7. **Yıllık kilometre:** 12.000 km varsayılanı servis veya araç bazında değiştirilebilir mi? Güncel gerçek kilometre girilirse hesap yeni gözleme dayanmalı mı? Taslakta 12.000 sabit varsayılır.
8. **Operasyon:** Dosya saklama, yedekleme ve geri yükleme hedefleri, barındırma, saklama süreleri, erişilebilirlik hedefleri ve e-posta/SMS sağlayıcısı belirlenmeli. Yetkisiz genel kayıt ve hesap kurtarma akışları karar gerektirir.

## 3. Önerilen çalışma alanı

Backend ve frontend için başlangıç projeleri oluşturulmuştur. Bu taslakta gösterilen tüm dizinler, Dockerfile'lar ve test projeleri henüz uygulanmamıştır; mevcut durum için kökteki README dosyasına bakın. Uygulamalar ayrı deploy edilir ve birbirlerinin kaynak kodunu import etmezler. `contracts/` sürümlü ortak referanstır.

```text
backend/
  src/
    OtoServis.Domain/          # Varlıklar, değer nesneleri, iş kuralları
    OtoServis.Application/     # Kullanım senaryoları, doğrulama, portlar
    OtoServis.Infrastructure/  # EF Core, entegrasyonlar, dosya saklama
    OtoServis.Api/             # HTTP, kimlik, middleware, OpenAPI
  tests/
    OtoServis.Domain.Tests/
    OtoServis.Application.Tests/
    OtoServis.Api.IntegrationTests/
  Dockerfile
  .env.example
frontend/
  src/
    app/                       # Router, uygulama sağlayıcıları
    features/                  # customers, vehicles, work-orders, stock, cash...
    shared/                    # API istemcisi, ortak UI, yardımcılar
    pages/                     # Sayfa bileşimi
  tests/                       # Bileşen ve API entegrasyon testleri
  public/
  Dockerfile
  .env.example
contracts/
  openapi.yaml
docs/
  mimari-taslak.md
```

Bağımlılık yönü: Domain dış katmanları bilmez; Application Domain'e, Infrastructure ve API Application'a bağımlıdır. EF entity'lerini doğrudan dışarı açmayız. Frontend'de özellik bazlı modüller API sözleşmesindeki DTO'ları kullanır. Gerekli repo/CI tercihleri belirlendiğinde solution, React projesi, testler ve pipeline gerçek çalışır biçimde oluşturulmalıdır.

## 4. Veri modeli

UUID birincil anahtarlar; tenant kapsamındaki kayıtlar için zorunlu `tenant_id`. `Tenants` kök tablodur ve kendisine ayrıca `tenant_id` gerekmez. Tarih/saat UTC `timestamptz`, yalnız tarih gereken yerde `date`, para ve miktar için uygun ölçekli `numeric` kullanılır; para birimi ve yuvarlama politikası belirlenmelidir. Aşağıdaki model mantıksaldır; migration veya nihai DDL değildir.

```mermaid
erDiagram
  TENANTS ||--o{ USERS : has
  TENANTS ||--o{ CUSTOMERS : owns
  TENANTS ||--o{ VEHICLES : owns
  CUSTOMERS ||--o{ VEHICLES : owns_locally
  CUSTOMERS ||--o{ WORK_ORDERS : requests
  VEHICLES ||--o{ WORK_ORDERS : has
  WORK_ORDERS ||--o{ WORK_ORDER_ITEMS : contains
  WORK_ORDERS ||--o{ WORK_ORDER_PHOTOS : contains
  PARTS o|--o{ WORK_ORDER_ITEMS : references
  PARTS ||--o{ STOCK_MOVEMENTS : tracks
  SUPPLIERS o|--o{ STOCK_MOVEMENTS : supplies
  WORK_ORDERS o|--o{ STOCK_MOVEMENTS : uses
  CUSTOMERS ||--o{ QUOTES : receives
  VEHICLES o|--o{ QUOTES : concerns
  QUOTES ||--o{ QUOTE_ITEMS : contains
  PARTS o|--o{ QUOTE_ITEMS : references
  WORK_ORDERS o|--o| QUOTES : converted_from
  CUSTOMERS ||--o{ MAINTENANCE_REMINDERS : has
  VEHICLES ||--o{ MAINTENANCE_REMINDERS : has
  WORK_ORDERS o|--o{ MAINTENANCE_REMINDERS : source
  CUSTOMERS o|--o{ CASH_TRANSACTIONS : pays
  WORK_ORDERS o|--o{ CASH_TRANSACTIONS : allocated_to
  SUPPLIERS o|--o{ CASH_TRANSACTIONS : paid
```

| Tablo | Temel alanlar ve ilişkiler |
|---|---|
| Tenants | id, company_name, subdomain, work_order_prefix, next_work_order_seq, settings, is_active |
| Users | id, tenant_id, email, full_name, password_hash, is_active; normalize edilmiş email sistem genelinde unique |
| Customers | id, tenant_id, customer_type, full_name, phone, address, notes |
| Vehicles | id, tenant_id, customer_id, plate_number, vin_normalized nullable, brand, model, model_year, current_km; tenant + normalize plaka ve dolu VIN için ayrı unique |
| WorkOrders | id, tenant_id, customer_id, vehicle_id, work_order_no, status, entry_date, entry_km, estimated_delivery_date, completed_at, delivered_at, complaint, internal_note, public_work_description, totals, version; tenant + work_order_no unique |
| WorkOrderItems | id, tenant_id, work_order_id, type, part_id nullable, description, quantity, unit_price, discount_amount, vat_rate, total_amount; fiyat/KDV anlık kopyası |
| WorkOrderPhotos | id, tenant_id, work_order_id, storage_key, caption; özel nesne deposu |
| Parts | id, tenant_id, sku_code, name, unit, sale_price, vat_rate, stock_quantity, critical_stock_limit; tenant + SKU unique |
| Suppliers | id, tenant_id, company_name, contact bilgileri |
| StockMovements | id, tenant_id, part_id, supplier_id nullable, work_order_id nullable, work_order_item_id nullable, movement_type, quantity, unit_price, occurred_at; düzeltmeler ayrı ters hareket |
| Quotes | id, tenant_id, customer_id, vehicle_id nullable, quote_no, status, valid_until, converted_work_order_id nullable, totals; tenant + quote_no unique |
| QuoteItems | id, tenant_id, quote_id, part_id nullable, type, description, quantity, unit_price, discount_amount, vat_rate, total_amount |
| MaintenanceReminders | id, tenant_id, customer_id, vehicle_id, source_work_order_id nullable, last_service_date, last_service_km, interval_months/km, target_date/km, status |
| CashTransactions | id, tenant_id, type, category, payment_method, amount, occurred_at, customer_id/work_order_id/supplier_id nullable, description; düzeltme için ters hareket |

**Bütünlük:** Yalnız `tenant_id` filtresi yeterli değildir. Tenant'a ait tüm referanslar için `(tenant_id, id)` üzerinden bileşik foreign key veya eşdeğer DB kısıtı kullanılır; böylece başka servisin müşteri/araç/parçasına bağlanma engellenir. İş emrindeki müşteri ile aracın yerel müşteri bağlantısının o anda tutarlı olması doğrulanır. Kaydın müşteri/plakası sonradan değişse de iş emrindeki müşteri referansı korunur; geçmiş plaka gereksinimi kaldırılmıştır. Tarih alanları ve durum koşulları veritabanında uygun kısıtlarla desteklenir.

**14 tablo sınırı:** Bu liste kaynak belgedeki çekirdek modeldir. Çoklu ödemeyi iş emirlerine dağıtmak, satın alma faturası satırlarını, token oturumlarını, denetim kayıtlarını ve idempotency anahtarlarını güvenilir tutmak gerekirse ek tablolar gerekir. Bu ihtiyaçları 14 tabloya zorla sığdırmak yerine iş kuralları netleşince ayrı migration ile ekleyin. `PaidAmount`, `StockQuantity` ve tedarikçi bakiyesi tutulacaksa hareket kayıtlarıyla aynı transaction içinde güncellenen türetilmiş değerler olarak ele alınır; uzlaştırma yapılır.

## 5. İş kuralları ve güvenlik

- JWT doğrulamasında imza, issuer, audience ve süre kontrol edilir; tenant ve kullanıcı doğrulanmış kimlikten alınır, istemcinin gönderdiği tenant ID yetki kaynağı olmaz. Pasif kullanıcı/tenant oturumuna ilişkin kontrol politikası belirlenmelidir. Tek panel, güvenlik ve oturum denetiminden vazgeçmek anlamına gelmez.
- Uygulama sorguları tenant kapsamlıdır. Genel VIN geçmişi ayrı ve dar bir okuma yoludur: normalize edilmiş VIN, izin verilen durumlar ve yalnız beyaz listedeki alanlar seçilir. Filtreleri genel amaçlı kaldırmak veya entity döndürmek yerine özel projection kullanılır. VIN tahmin edilebilir olduğundan bu uç nokta erişim kontrolü sağlamaz; rate limiting, izleme ve minimize edilmiş veri şarttır. Kimlik bilgileri ve VIN dahil hassas değerler loglara gelişigüzel yazılmaz.
- VIN büyük harfe çevrilir ve çevre boşlukları temizlenir. Format standardı ürün kararıdır; lookup eşleşmesi yazma ve okumada aynı kuralla yapılır. QR'da `https://<frontend-host>/arac-gecmisi/<vin>` bulunur. İşlemin genel açıklaması özel notlardan ayrı tutulur.
- `estimatedKm = lastServiceKm + floor(max(0, elapsedDays) * 12000 / 365.2425)` önerilen tahmindir. `targetKm - estimatedKm <= 1000` veya `targetDate <= today + 15 gün` yaklaşan; hedef aşılmışsa geciken olarak ele alınabilir. Tarih ve KM eşiklerinin önceliği, negatif farklar ve gün sınırı test edilir. Sonuç tahmini olarak etiketlenir; iş kuralı onayı bekler.
- Kalem stok hareketi, iş emri ve hesaplanan toplamlar tek DB transaction içinde korunur; tekrarlı istekler idempotency anahtarı ve eşzamanlı güncellemeler optimistic concurrency ile ele alınır. İptal/düzeltmede ters hareket yazılması önerilir. Tahsilat ve kasa kaydı aynı transaction içinde tutulur.
- Parametreli EF sorguları, sunucu tarafı şema doğrulaması, React'in güvenli varsayılanları, HTML sanitizasyonu gerektiğinde izinli liste, uygun CORS origin listesi ve HTTPS kullanılır. Sırlar kaynak kodu ve frontend bundle'ına konmaz; ortam değişkenleri veya secret manager ile verilir. Dosyalara MIME/boyut sınırı ve erişim kontrolü uygulanır.
- Kayıtlarda audit izleri; yapılandırılmış ve kişisel veri azaltılmış log, health check, metrik/uyarı, yedekleme ve geri yükleme testi gerekir. Tek ortak kullanıcı hesabı kişi bazlı denetimi azaltır; mümkünse çalışanlara ayrı kullanıcı verilir, arayüz ve yetkiler ortak kalır.

## 6. API ve ekip akışı

Makine tarafından okunabilir ilk sözleşme [`../contracts/openapi.yaml`](../contracts/openapi.yaml) dosyasındadır. Bu sürüm temel akışlar için örnek istek/yanıt ve hata sözleşmesi içerir; diğer modüllerin ayrıntılı şemaları kararlardan sonra tamamlanacaktır. `api/v1` öneki önceki kaynak belgedeki `/api` yollarının önerilen sürümlü uyarlamasıdır.

Önerilen ek kaynaklar: `GET/POST /parts`, `GET/POST /suppliers`, `POST /suppliers/{id}/purchases`, `GET/POST /quotes`, `POST /quotes/{id}/convert`, `GET /maintenance-reminders`, `GET /customers/balance-summary`, `GET /cash/summary`, `POST /cash/transactions`, `GET/PUT /settings/tenant`, `GET /dashboard/summary`, `GET /dashboard/stats`, `GET /search`, iş emri fotoğraf/imza ve PDF uç noktaları. Bu liste henüz ayrıntılı OpenAPI sözleşmesi değildir.

Finans, stok ve çok kiracılı güvenlik dahil kritik alanlar için birim testleri; PostgreSQL ile gerçek tenant izolasyonu, aynı anda işlem, idempotency, stok/ödeme geri alma ve genel geçmiş veri sızıntısı testleri; frontend için form ve hata durumu entegrasyon testleri yazılmalıdır. CI derleme, test, sözleşme doğrulaması ve container build çalıştırır; dağıtım/geri alma stratejisi ortam hedefleriyle birlikte belirlenir.
