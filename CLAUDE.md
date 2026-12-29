# Akıllı Kiler ve Tarif Yönetim Sistemi

Nesne Tabanlı Programlama dersi bireysel dönem projesi. Ev kilerindeki malzemeleri son kullanma tarihleriyle takip eden, tarifleri yöneten ve yapay zeka ile stoktaki malzemelere göre tarif öneren bir masaüstü uygulaması.

## Kesinleşmiş teknoloji kararları

Bu kararlar değişmez; başka bir seçenek önerme veya kullanma.

| Konu | Karar |
|---|---|
| Dil / platform | C#, **.NET 8**, Windows Forms |
| IDE | **Visual Studio 2022** (kod VS Code'da Claude ile yazılır, formlar VS 2022'de tasarlanır) |
| Hedef framework | UI: `net8.0-windows`, diğer projeler: `net8.0` |
| Veritabanı | **PostgreSQL 16, Docker'da** (`docker-compose.yml`, konteyner adı `akillikiler-db`, port 5432) |
| ORM | **EF Core 8.x** + `Npgsql.EntityFrameworkCore.PostgreSQL` **8.x** (code-first, migration'lar) |
| Arayüz | **DevExpress** WinForms bileşenleri (GridControl, ChartControl, XtraReports, XtraMessageBox) |
| Yapay zeka | Varsayılan: **Ollama** (yerel, `http://localhost:11434`, model `qwen2.5:7b`, `/api/chat` + `format` JSON şeması). İsteğe bağlı: **Claude API** (anahtar gerekir). İkisi de `HttpClient` ile; hangisinin kullanılacağı `appsettings`'teki `YapayZeka:Saglayici` ayarından seçilir (`Ollama` / `Claude`). |

Kullanılmayanlar: LocalDB, SQL Server, SQLite, .NET 10, Visual Studio 2026. Bunları hiçbir dosyada referans verme.

## Gizli bilgiler

- Veritabanı kullanıcı adı, parolası ve API anahtarı **asla** repoya girmez.
- Docker ayarları `.env` dosyasından okunur; `.env` `.gitignore`'dadır, repoda yalnızca boş `.env.example` bulunur.
- Uygulamanın bağlantı dizesi, yapay zeka ayarları ve Claude API anahtarı `appsettings.Local.json` dosyasında tutulur (`.gitignore`'da); repoda yalnızca boş `appsettings.example.json` bulunur.

## Mimari (4 proje, tek solution: `AkilliKiler.sln`)

| Proje | Sorumluluk | Bağımlılık |
|---|---|---|
| `AkilliKiler.Entities` | Varlık sınıfları, enum'lar, özel istisnalar | — |
| `AkilliKiler.DataAccess` | `KilerDbContext`, entity yapılandırmaları, migration'lar, `IRepository<T>` / `Repository<T>` | Entities |
| `AkilliKiler.Business` | Servisler, iş kuralları, doğrulama, yapay zeka servisi | Entities, DataAccess |
| `AkilliKiler.UI` | WinForms + DevExpress formları | Business, Entities |

UI katmanı DataAccess'e doğrudan erişmez; her şey Business servisleri üzerinden geçer.

## Veritabanı tasarımı

- **Kategori**: Id, Ad
- **Malzeme**: Id, Ad, KategoriId, Birim, MinStok, Tür (TPH ayırıcı: `BozulabilirMalzeme` / `KuruGida`)
- **StokPartisi**: Id, MalzemeId, Miktar, EklenmeTarihi, SonKullanmaTarihi (nullable)
- **StokHareketi**: Id, MalzemeId, Tür (Giris / Tuketim / Atik), Miktar, Tarih, Aciklama
- **Tarif**: Id, Ad, Aciklama, HazirlamaSuresiDk, Porsiyon, Kaynak (Kullanici / YapayZeka)
- **TarifMalzeme**: TarifId, MalzemeId, Miktar (çoka-çok ara tablo, bileşik anahtar)
- **AlisverisKalemi**: Id, MalzemeId, Miktar, AlindiMi

Stok, malzeme üzerinde değil **parti** bazında tutulur (aynı malzemenin farklı SKT'li paketleri olabilir).

PostgreSQL notu: `DateTime` alanları UTC olarak saklanır (Npgsql `timestamp with time zone` için UTC ister); yalnızca tarih gereken SKT gibi alanlar için `DateOnly` kullanılabilir.

## Temel OOP tasarımı

- `abstract class BaseEntity` → Id, OlusturmaTarihi
- `abstract class Malzeme : BaseEntity` → `abstract StokDurumu DurumHesapla(IEnumerable<StokPartisi> partiler)`
  - `BozulabilirMalzeme` → SKT'ye göre: Taze / Yaklasiyor / Bozuk
  - `KuruGida` → MinStok'a göre: Yeterli / Azaliyor / Bitti
- `IRepository<T> where T : BaseEntity` ve generic `Repository<T>`
- `ITarifOneriServisi` → `abstract TarifOneriServisiTabani` (ortak talimat, JSON şeması, yanıt ayrıştırma) → `OllamaTarifServisi` (varsayılan) ve `ClaudeTarifServisi`
- Özel istisnalar: `YetersizStokException`, `DogrulamaException`
- Property'lerde doğrulama (negatif miktar, boş ad vb.) — kapsülleme örneği

## Önemli iş kuralları

- **Tarifi pişir**: tarifteki malzemeler stoktan düşülür, önce SKT'si en yakın partiden (FEFO). Stok yetmezse `YetersizStokException` fırlatılır ve hiçbir şey düşülmez (transaction).
- Geçmiş SKT ile stok eklenemez; miktarlar pozitif olmalıdır.
- Yapay zeka önerisi: stok listesi (SKT bilgisiyle) JSON olarak gönderilir, SKT'si yaklaşanlar önceliklendirilir, yanıt JSON olarak alınıp `Tarif` nesnelerine çevrilir. Eksik malzemeler tek tıkla alışveriş listesine eklenir.

## Kod kuralları

- Sınıf, property ve metot adları Türkçe ve PascalCase; Türkçe karakter kullanılmaz (`Malzeme`, `SonKullanmaTarihi`, `TarifiPisir`).
- `async`/`await` veritabanı ve HTTP çağrılarında kullanılır.
- Kullanıcıya gösterilen hata mesajları Türkçe ve anlaşılır olur.
- **Commit'leri kullanıcı atar.** Sen commit atma; her adımın sonunda Türkçe bir commit mesajı öner (`Malzeme sınıf hiyerarşisi eklendi`).

## "Bitti" tanımı

- Her adımın sonunda `dotnet build` hatasız geçmeli; o adımdaki özellik gerçekten çalışmalı.
- Boş metot, `throw new NotImplementedException()`, sahte veri dönen geçici kod veya "TODO" bırakılmaz. Bir şey yapılamıyorsa açıkça söylenir.
- Veritabanı migration'larla oluşturulur; uygulama ilk açılışta örnek verilerle (seed) dolu gelir.
- Repoyu sıfırdan klonlayan biri README'deki adımları (`.env` oluştur → `docker compose up -d` → uygulamayı çalıştır) izleyerek uygulamayı çalıştırabilmeli.
- Ollama çalışmıyorsa, model yüklü değilse, yanıt bozuk gelirse ya da zaman aşımı olursa uygulama çökmez; Türkçe, anlaşılır bir mesaj gösterilir. İstek sürerken arayüz donmaz ve bekleme göstergesi görünür.
- Claude API anahtarı yoksa Claude sağlayıcısı seçilemez; uyarı verilir ve Ollama kullanılır.
- Yanlış girdi (boş alan, negatif miktar, yetersiz stok) kullanıcıya Türkçe, anlaşılır bir mesajla bildirilir.

## Yol haritası

Bir adım bitince başındaki kutuyu `[x]` yap.

- [x] 1. Solution yapısı, 4 proje, referanslar, `.gitignore`, README taslağı
- [x] 2. Docker + PostgreSQL (`docker-compose.yml`, `.env`, `.env.example`)
- [x] 3. Varlık sınıfları, enum'lar ve özel istisnalar (Entities)
- [x] 4. `KilerDbContext`, entity yapılandırmaları, ilk migration ve seed verisi
- [x] 5. Repository'ler ve Business servisleri (doğrulama, Tarifi pişir)
- [x] 6. DevExpress kurulumu; kiler ve tarif ekranları
- [x] 7. Yapay zeka tarif önerisi ve alışveriş listesi
- [x] 8. Raporlar (ChartControl, PDF dışa aktarma), README'nin tamamlanması
