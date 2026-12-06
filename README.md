# OtoServisApp

Oto servisler için müşteri ve araç servis yönetimi uygulaması. Geliştirme ortamında Docker Compose, Next.js arayüzünü, .NET 10 API’yi ve PostgreSQL veritabanını birlikte çalıştırır.

## Windows’ta ilk kurulum

1. Git ve Docker Desktop’ı kurun. Docker Desktop’ı açın ve Linux container motorunun çalışmasını bekleyin.
2. Repoyu klonlayın. PowerShell’de `compose.yaml` ve `dev.ps1` dosyalarının bulunduğu `OtoServisApp` ana klasörünü açın.
3. Aşağıdaki komutu çalıştırın ve geliştirme boyunca terminali açık tutun.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\dev.ps1
```

İlk açılışta script, bu bilgisayara özel PostgreSQL parolasını ve JWT imzalama anahtarını üretip kökteki `.env` dosyasına yazar. Docker imajları indirir ve proje bağımlılıklarını kurar. PostgreSQL hazır olduğunda API bekleyen EF Core migration’larını uygular. Docker ile çalışırken ayrıca .NET SDK, Node.js veya PostgreSQL kurmanız, `npm install` ya da `Update-Database` çalıştırmanız gerekmez.

4. [Kayıt ekranını](http://localhost:5173/register) açıp kendi test servis hesabınızı oluşturun. Sonraki açılışlarda [giriş ekranını](http://localhost:5173/login) kullanın. [API sağlık kontrolü](http://localhost:5080/health) hazır olduğunda `Healthy` döner.

## Günlük kullanım

- **Başlatmak için** Docker Desktop’ı açın ve ana klasörde aynı `dev.ps1` komutunu çalıştırın. Script mevcut `.env` dosyasını tekrar kullanır.
- **Geliştirirken** frontend kaynak dosyalarındaki değişiklikler çalışan Next.js uygulamasına aktarılır. Backend kaynak dosyaları değiştiğinde Compose API imajını yeniden derler.
- **Durdurmak için** çalışan terminalde `Ctrl+C` kullanın. Container’ları ve geliştirme ağını kaldırmak isterseniz ana klasörde `docker compose down` çalıştırın. PostgreSQL kayıtları Docker volume’ünde bir sonraki açılış için saklanır.
- **Ekipten güncelleme almak için** çalışan ortamı `Ctrl+C` ile durdurun. Çalıştığınız dalda `git pull` çalıştırıp aynı `dev.ps1` komutuyla yeniden başlatın. Yeni bağımlılıklar derlemeye, bekleyen migration’lar da veritabanına uygulanır.

Her geliştiricinin kendi veritabanı ve test hesapları vardır. `.env` dosyasını yerel veritabanınızla birlikte saklayın. Bu dosya Git tarafından yok sayılır.

## Bağlantılar ve sorun giderme

- **Port kullanımda** hatası alırsanız `5173` portunu kullanan yerel frontend’i veya `5080` portunu kullanan yerel API’yi durdurup başlatma komutunu tekrar çalıştırın.
- **Docker motoruna bağlanılamıyorsa** Docker Desktop’ın çalıştığını kontrol edin. `docker version` çıktısında hem `Client` hem `Server` bölümleri görünmelidir.
- **Sayfa açılmıyorsa** ana klasörde ikinci bir terminal açıp `docker compose ps -a` ile servis durumlarına bakın. API veya migration hatası için `docker compose logs --tail=80 api db`, arayüz için `docker compose logs --tail=80 frontend` kullanın.

Tarayıcı ve Postman API’ye `http://localhost:5080/api/v1` üzerinden erişir. API ise PostgreSQL’e Compose ağı içindeki `db:5432` adresinden bağlanır. Bu adresleri ve CORS ayarını [compose.yaml](compose.yaml) sağlar.

## Proje dizinleri

- [backend/](backend/) — .NET 10 API, Application, Domain, Infrastructure ve test projeleri. Visual Studio’da [OtoServis.slnx](backend/OtoServis.slnx) çözümünü açabilirsiniz.
- [frontend/](frontend/) — Next.js, React ve TypeScript arayüzü.
- [contracts/](contracts/) — API sözleşme dokümanları.
