# Backend

Projeleri `OtoServis.slnx` üzerinden açın. `src` altında Domain, Application, Infrastructure ve Api katmanları bulunur. Uygulama .NET 10 hedefler. Bağımlılıklar ve çalıştırma talimatları için kökteki README dosyasını okuyun.

API'de sağlık kontrolü, hata yanıtı altyapısı, açıkça yapılandırılmış CORS ve temel istek sınırı bulunur. Domain katmanında `Entities/Tenant.cs` ve `Entities/User.cs` ile ilk hesap varlıkları ve bunların birim testleri oluşturulmuştur.

## Hesap varlıkları

- `Tenant`: `Id`, `CompanyName`, `CreatedAt`, `IsActive`.
- `User`: `Id`, `TenantId`, `FullName`, `Email`, `NormalizedEmail`, `PasswordHash`, `CreatedAt`, `IsActive`.
- Oluşturma sırasında adlar/e-posta kırpılır, zorunlu alanlar ve uzunluk sınırları doğrulanır. `Guid.Empty` servis kimliği kabul edilmez. Kimlikler uygulamada oluşturulur, tarihler UTC'dir. Etkinlik durumu `Activate()` ve `Deactivate()` ile değiştirilir.
- `User.NormalizeEmail` hem kayıt hem giriş için ortak karşılaştırma anahtarı üretir. Büyük/küçük harf farkı kültürden bağımsız kaldırılır. E-posta biçimi kontrolü adresin gerçek olduğunu veya sahipliğini doğrulamaz.
- Global e-posta benzersizliği sonraki adımda `NormalizedEmail` üzerinde unique index ile veritabanında uygulanacaktır. Varlık sınıfı tek başına başka kullanıcıların e-postalarını kontrol etmez.
- `PasswordHash` alanına ileride güvenli parola servisinin ürettiği özet verilir. Domain parola özetleme veya JWT üretme işlemi yapmaz. Alanın dolu olması, içeriğin geçerli bir özet olduğunu kanıtlamaz; bunu uygulama akışı sağlayacaktır. Entity'ler HTTP yanıtı olarak doğrudan kullanılmamalıdır.

## Testler

Backend klasöründe:

```powershell
dotnet test tests/OtoServis.Domain.Tests/OtoServis.Domain.Tests.csproj
```

Testler servis bağlantısının zorunluluğunu, ad/e-posta/parola özeti kontrollerini, Türkçe/İngilizce kültürlerde aynı e-posta anahtarının üretilmesini ve hesabın pasifleştirilirken kimliğini korumasını kapsar. [xUnit v3](https://xunit.net/docs/getting-started/v3/getting-started) ve Visual Studio test çalıştırıcısı kullanılır.

## Sonraki adımlar

1. Infrastructure içinde PostgreSQL, EF Core, `DbContext`, foreign key ve unique index yapılandırmaları.
2. İlk migration ile fiziksel tabloların oluşturulması.
3. Kullanıcı oluşturma ve giriş akışı, güvenli parola özeti, JWT üretimi/doğrulaması ve aktif kullanıcı/servis kontrolü.
4. Tenant kapsamlı veri erişimi ve izolasyon entegrasyon testleri.

Henüz fiziksel veritabanı tabloları, JWT, giriş endpoint'i veya tenant izolasyonu uygulanmamıştır. İşletmenin iletişim, abonelik ve iş emri ayarları ilgili kullanım senaryolarıyla birlikte eklenecektir.
