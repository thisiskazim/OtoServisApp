# OtoServisApp

Bağımsız backend ve frontend başlangıç yapısı. API yalnızca `/health` kontrolünü içerir. Domain katmanındaki `Tenant` ve `User` varlıkları ile bunların birim testleri hazırdır; işlevsel servis API'leri, kimlik doğrulama, yetkilendirme ve veritabanı henüz uygulanmamıştır. Bu yapı üretim ortamına hazır değildir. Varlıklar, test komutu ve sıradaki adımlar için [backend rehberine](backend/README.md) bakın.

## Gereksinimler

- .NET 10 SDK (yalnızca runtime yeterli değildir). `backend/global.json` 10.0.100 veya daha yeni 10.0 SDK özellik sürümünü seçer.
- Node.js 20.19+ veya 22.12+; frontend sürümü Node 22 üzerinde geliştirilmek üzere hazırlanmıştır.

## Çalıştırma

```powershell
cd backend
dotnet restore OtoServis.slnx
dotnet run --project src/OtoServis.Api --launch-profile http
```

API sağlık kontrolü: http://localhost:5080/health

Başka bir terminalde:

```powershell
cd frontend
npm install
npm run dev
```

Kayıt ekranı: http://localhost:5173/register. IIS Express için örnek API adresini, yukarıdaki http profili için http://localhost:5080/api/v1 kullanın. Frontend API adresini değiştirmek için `.env.example` dosyasını `.env.local` olarak kopyalayın. `NEXT_PUBLIC_` değişkenleri tarayıcıya açıktır, gizli bilgi içermez.

Üretimde TLS, ters proxy ve güvenilir proxy/IP ayarları ayrıca yapılandırılmalıdır. Bu başlangıçtaki IP bazlı limit, proxy arkasında doğru istemci IP'si güvenli biçimde yapılandırılana kadar istemcileri doğru ayıramayabilir. CORS ve AllowedHosts üretimde açıkça ayarlanmalıdır. `.env.example` belgeler; .NET tarafından otomatik okunmaz.
