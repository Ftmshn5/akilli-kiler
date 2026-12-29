# Akıllı Kiler ve Tarif Yönetim Sistemi

Ev kilerindeki malzemeleri son kullanma tarihleriyle takip eden, tarifleri yöneten ve yapay zeka ile stoktaki malzemelere göre tarif öneren Windows Forms masaüstü uygulaması. Nesne Tabanlı Programlama dersi dönem projesidir.

> Proje geliştirme aşamasındadır.

## Teknolojiler

- C# / .NET 8, Windows Forms
- DevExpress (GridControl, ChartControl, XtraReports)
- PostgreSQL 16 (Docker) + Entity Framework Core 8 (code-first)
- Yapay zeka: yerel **Ollama** (`qwen2.5:7b`, varsayılan) ya da isteğe bağlı Anthropic Claude API; ikisi de HttpClient ile, JSON şemalı yanıt

## Özellikler

- **Kiler:** Malzemeler; toplam stok, en yakın son kullanma tarihi ve renkli durum (SKT yaklaşıyor / SKT geçti / azalıyor / bitti) ile listelenir. Stok parti bazında tutulur; stok ekleme, tüketme ve bozulan partiyi atığa ayırma yapılabilir.
- **Tarifler:** Her tarifin şu anki stokla pişirilebilir olup olmadığı ve eksik malzemeleri görünür. "Tarifi pişir" malzemeleri önce son kullanma tarihi en yakın paketten düşer; bir malzeme bile yetmezse hiçbir şey düşülmez.
- **Yapay zeka tarif önerisi:** Kilerdeki malzemeler son kullanma tarihleriyle birlikte yapay zekaya gönderilir; SKT'si yaklaşan malzemeleri kullanan tarifler öne çıkarılır. İsteğe bağlı tercih yazılabilir (ör. "vejetaryen, 30 dakikadan kısa"). Miktarları makul olmayan tarifler otomatik reddedilir ve ret sebebi modele geri verilerek en fazla 2 kez daha istenir. Önerilen tarif tek tıkla kaydedilir, eksik malzemeleri tek tıkla alışveriş listesine eklenir.
- **Alışveriş listesi:** Tariflerin eksik malzemeleri ("Eksikleri listeye ekle") ya da elle eklenen kalemler; alındı işaretleme ve alınanları temizleme.
- **PDF raporlar (DevExpress XtraReports):** Kiler ekranında "Rapor (PDF)" (kategoriye göre gruplu kiler durumu ve özet sayıları), Alışveriş ekranında "Listeyi yazdır (PDF)" (yalnızca alınacak kalemler, işaret kutulu), Tarifler ekranında "Tarif kartı (PDF)" (malzeme tablosu ve numaralı adımlar). Düğmeye basınca önce önizleme açılır; düğmenin yanındaki oktan "PDF olarak kaydet..." ile doğrudan dosya seçilebilir (varsayılan ad tarihlidir, ör. `Kiler_Raporu_2026-12-26.pdf`). Yazı tipleri PDF'e gömülür. Örnek çıktılar: [docs/ornek-ciktilar](docs/ornek-ciktilar).
- Hatalı girişler (boş ad, negatif miktar, geçmiş tarihli SKT, yetersiz stok) Türkçe mesajlarla bildirilir.

## Proje yapısı

| Proje | Sorumluluk |
|---|---|
| `AkilliKiler.Entities` | Varlık sınıfları, enum'lar, özel istisnalar |
| `AkilliKiler.DataAccess` | DbContext, migration'lar, repository'ler |
| `AkilliKiler.Business` | Servisler, iş kuralları, yapay zeka servisi |
| `AkilliKiler.UI` | WinForms + DevExpress formları |

## Kurulum ve çalıştırma

Gereksinimler: Visual Studio 2022 (17.8 veya üzeri), .NET 8 SDK, Docker Desktop, yapay zeka önerisi için Ollama (aşağıya bakın), lisanslı **DevExpress 25.1** kurulumu (DevExpress NuGet paketleri, kurulumla gelen yerel "DevExpress 25.1 Local" paket kaynağından yüklenir).

1. Docker ayarlarını oluşturun: `.env.example` dosyasını `.env` adıyla kopyalayıp `POSTGRES_USER`, `POSTGRES_PASSWORD` ve `POSTGRES_DB` değerlerini doldurun.
   ```
   copy .env.example .env
   ```
2. Uygulama ayarlarını oluşturun: `src/AkilliKiler.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.Local.json` adıyla kopyalayın ve bağlantı dizesine `.env` dosyasındaki veritabanı adı, kullanıcı adı ve parolayı yazın.
   ```
   copy src\AkilliKiler.UI\appsettings.example.json src\AkilliKiler.UI\appsettings.Local.json
   ```
3. Veritabanını başlatın (Docker Desktop açık olmalı):
   ```
   docker compose up -d
   ```
   `akillikiler-db` konteyneri 5432 portunda çalışır; veriler `akillikiler-pgdata` volume'unda kalıcıdır.
4. Uygulamayı çalıştırın: Visual Studio 2022'de `AkilliKiler.sln` dosyasını açıp `AkilliKiler.UI` projesini başlatın ya da:
   ```
   dotnet run --project src/AkilliKiler.UI
   ```
   İlk açılışta tablolar migration'larla oluşturulur ve veritabanı örnek verilerle (kategoriler, malzemeler, stok partileri, tarifler) doldurulur.

Veritabanını durdurmak için `docker compose down` (veriler korunur); tamamen sıfırlamak için `docker compose down -v`.

### Veritabanını sıfırlama (örnek verileri yeniden oluşturma)

Örnek veriler (seed) yalnızca **boş** veritabanına eklenir ve tarihleri o günün tarihine göre hesaplanır (çoğu malzeme taze, 2'sinin SKT'si 1-3 gün içinde yaklaşıyor, 1'inin SKT'si geçmiş, 1 kuru gıda azalıyor, 1'i bitmiş). Veritabanını silip güncel tarihlerle yeniden oluşturmak için uygulamayı kapatıp şu komutları çalıştırın, sonra uygulamayı yeniden başlatın:

```
docker compose down -v
docker compose up -d
```

Konteyneri silmeden, yalnızca uygulamanın veritabanını sıfırlamak için (Docker açık ve `akillikiler-db` çalışıyorken):

```
powershell -ExecutionPolicy Bypass -File scripts/veritabani-sifirla.ps1
```

Betik veritabanını siler, migration'ları uygular ve örnek verileri bugünün tarihine göre yeniden ekler. Aynı işi uygulamanın kendisi de yapar: `dotnet run --project src/AkilliKiler.UI -- --sifirla` (onay sorar; `--evet` onay sormaz, `--cik` sıfırladıktan sonra pencereyi açmadan kapanır).

`down -v` veritabanı volume'unu siler: eklediğiniz **bütün malzeme, stok ve tarifler gider**. Uygulama ilk açılışta tabloları migration'larla yeniden oluşturur ve örnek verileri ekler.

Bağlantı dizesinde `localhost` yerine `127.0.0.1` kullanılır: WSL kurulu bilgisayarlarda `localhost` IPv6 üzerinden başka bir servise gidip bağlantıyı yavaşlatabilir.

`.env` ve `appsettings.Local.json` dosyaları gizli bilgi içerir ve repoya eklenmez.

### Yapay zeka önerisi: Ollama kurulumu

Tarif önerileri varsayılan olarak bilgisayarınızda yerel çalışan **Ollama** ile üretilir; internet bağlantısı ve API anahtarı gerekmez.

1. Ollama'yı [ollama.com/download](https://ollama.com/download) adresinden indirip kurun. Kurulumdan sonra Ollama arka planda çalışır (görev çubuğunun sağında simgesi görünür) ve `http://localhost:11434` adresinden hizmet verir.
2. Modeli indirin (yaklaşık 4.7 GB, bir kez yapılır):
   ```
   ollama pull qwen2.5:7b
   ```
3. Kurulumu kontrol edin; listede `qwen2.5:7b` görünmelidir:
   ```
   ollama list
   ```
4. Uygulamada **Yapay zeka önerisi**'ni açıp "Öneri al"a basın. İlk istekte model belleğe yüklendiği için yanıt biraz daha uzun sürebilir; işlemci hızına göre bir-iki dakika normaldir.

Ayarlar `appsettings.Local.json` dosyasındaki `YapayZeka` bölümündedir:

```json
"YapayZeka": {
  "Saglayici": "Ollama",
  "Ollama": { "Adres": "http://localhost:11434", "Model": "qwen2.5:7b" },
  "Claude": { "ApiAnahtari": "", "Model": "claude-opus-5-5" }
}
```

- Ollama çalışmıyorsa ya da model indirilmemişse uygulama çökmez; ne yapılması gerektiğini Türkçe bir mesajla söyler.
- Daha zayıf bir bilgisayarda `"Model": "qwen2.5:3b"` gibi daha küçük bir model kullanılabilir (önce `ollama pull qwen2.5:3b`).

**İsteğe bağlı: Claude API.** Anthropic API anahtarınız varsa ([console.anthropic.com](https://console.anthropic.com)) `Claude:ApiAnahtari` alanına yazın. Ardından ya `Saglayici` değerini `Claude` yapın ya da öneri penceresindeki "Yapay zeka" listesinden Claude'u seçin. Anahtar girilmemişse Claude seçilemez ve uygulama uyarıp Ollama'yı kullanır. Claude istekleri API hesabınızdan ücretlendirilir.

### Geliştiriciler için: yeni migration

```
dotnet tool restore
dotnet ef migrations add <MigrationAdi> --project src/AkilliKiler.DataAccess --startup-project src/AkilliKiler.DataAccess --output-dir Migrations
```
