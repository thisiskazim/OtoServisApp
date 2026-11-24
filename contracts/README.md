# API sözleşmesi

Giriş dosyası openapi.yaml dosyasıdır. API adresi /api/v1 ve ortak kimlik doğrulama burada tanımlıdır. Sözleşme taslaktır; tanımlı endpoint backend'de uygulanmış anlamına gelmez.

## Dosyalar nasıl okunur

- paths/: HTTP işlemleri, parametreler ve yanıt kodları.
- schemas/: gönderilen ve dönen alanlar, tipler ve zorunluluklar.
- shared/errors.yaml: hata modeli ve ortak hata yanıtları.
- shared/pagination.yaml: sayfalama parametreleri.
- shared/parameters.yaml: kayıt ID ve tekrarlı istek anahtarı.
- shared/security.yaml: Bearer token tanımı.

Araç ekleme örneği: paths/vehicles.yaml içindeki collection.post bölümüne bakın. VehicleInput referansı schemas/vehicle.yaml dosyasına gider. required zorunlu alanları, properties tip ve sınırları gösterir. Başarılı yanıt modeli Vehicle tanımıdır. $ref, dosya ve #/ sonrasındaki tanım anahtarını belirtir; HTTP isteği yapmaz.

## Modüllerin durumu

Giriş, müşteriler, araçlar, iş emirleri, tahsilat ve herkese açık VIN geçmişi önceki taslaktan taşındı. Bu modüllerin kapsamı henüz tam değildir.

Parça/stok, tedarikçi/satın alma, teklif, kasa, bakım, panel, ayarlar ve arama dosyaları tasarım bekler. Boş YAML nesneleri bilinçlidir. İş kuralları netleşince modeller ilgili schema dosyasına, işlemler ilgili path dosyasına eklenir. Yeni endpoint ana giriş dosyasına bağlanmalıdır.

## İki geliştirici için çalışma

Önce istek/yanıt alanları ve hata davranışında anlaşın. Adres, alan adı, zorunluluk ve tip değişiklikleri frontend'i etkileyebilir; birlikte gözden geçirin. Tenant bilgisi istemciden yetki kaynağı olarak alınmaz. Herkese açık geçmiş doğrudan VIN kullanır; plaka, müşteri, fiyat ve özel notlar yayımlanmaz. Vade ve faiz hesabı bulunmaz.

Swagger UI veya başka bir görüntüleyiciye ana dosyayı verin. Görüntüleyici dış dosya referanslarını çözebilmeli ve tüm contracts klasörüne erişebilmelidir. Tek dosya kabul eden araçlar için önce referansları birleştiren OpenAPI bundle işlemi gerekir. YAML dosyasını tarayıcıda açmak tek başına API ekranı oluşturmaz.

## Otomatik üretime geçiş

Hedef backend endpoint ve DTO'larından OpenAPI, sözleşmeden frontend TypeScript istemcisi üretmektir. Bu değişiklik yalnızca sözleşme dosyalarını düzenler; Swagger ekranı, otomatik üretim ve istemci üretimi henüz kurulmamıştır. Üretim devreye alındığında tek doğruluk kaynağı backend olmalı ve üretilen dosyalar elle değiştirilmemelidir.
