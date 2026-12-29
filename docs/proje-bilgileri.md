# Proje bilgileri (final raporu için özet)

Bu belge koddan derlenmiştir; sayılar `src/` altındaki gerçek dosyalardan sayılmıştır.

## 1. Genel bilgiler

| | |
|---|---|
| Ad | Akıllı Kiler ve Tarif Yönetim Sistemi |
| Ders | Nesne Tabanlı Programlama dönem projesi |
| Platform | C#, .NET 8, Windows Forms (UI: `net8.0-windows`, diğer projeler `net8.0`) |
| Veritabanı | PostgreSQL 16 (Docker, `akillikiler-db`, port 5432), EF Core 8 code-first |
| Arayüz | DevExpress 25.1 WinForms (GridControl, XtraReports, XtraMessageBox, SVG ikonlar) |
| Yapay zeka | Ollama (`qwen2.5:7b`, varsayılan) veya Claude API (isteğe bağlı), `HttpClient` ile |
| Mimari | 4 proje, tek solution (`AkilliKiler.sln`): Entities → DataAccess → Business → UI |

## 2. Sayısal özet

| Ölçü | Değer |
|---|---|
| Proje sayısı | 4 |
| C# dosyası (Migrations hariç) | 115 (Entities 25, DataAccess 20, Business 27, UI 43) |
| Toplam satır, Migrations hariç | 10.805 (Entities 541, DataAccess 767, Business 2.335, UI 7.162) |
| Toplam satır, Designer dosyaları ve Migrations hariç (elle yazılan kod) | 7.890 (UI'da 4.247) |
| Migration dosyaları | 3 dosya, 926 satır (1 migration: `IlkOlusturma`, otomatik üretilmiş) |
| Sınıf sayısı (`class`, Migrations hariç) | 104 (Entities 20, DataAccess 19, Business 20, UI 45) |
| Arayüz (`interface`) | 8 |
| Enum | 7 |
| Tüm tür bildirimleri (class + interface + record + enum + struct) | 142 |
| Veritabanı tablosu | 7 (+ `__EFMigrationsHistory`) |

> Sınıf sayısına, designer dosyalarındaki `partial` form sınıfları dahildir; her form tek sınıf olarak sayılır (kodu iki dosyaya bölünmüştür).
> Satır sayıları boş satır ve yorum satırlarını da içerir.

## 3. Commit bilgileri

**Bu bölüm doldurulamadı:** proje klasörü bir git deposu değil (`git log` "not a git repository" hatası veriyor).
Toplam commit sayısı ile ilk ve son commit tarihleri, depo oluşturulup commit'ler atıldıktan sonra şu komutlarla alınabilir:

```
git rev-list --count HEAD
git log --reverse --date=short --pretty=format:"%ad %s" | head -1
git log --date=short --pretty=format:"%ad %s" | head -1
```

## 4. Formlar ve sayfalar (`src/AkilliKiler.UI`)

Ana pencere üç sayfa (panel) barındırır; diğer pencereler iletişim kutusu olarak açılır. Hepsi DevExpress bileşenleriyle çizilir.

| Form / sayfa | Dosya | Ne yapar |
|---|---|---|
| **AnaForm** | `Formlar/AnaForm.cs` | Ana pencere (`FluentDesignForm`). Solda sayı rozetli kenar menüsü, sağda Kiler / Tarifler / Alışveriş sayfaları. Açılışta SKT'si geçen/yaklaşan ürünler için bildirim gösterir; bildirime tıklayınca Kiler sayfası ilgili süzgeçle açılır. |
| **KilerPaneli** | `Paneller/KilerPaneli.cs` | "Kilerim" sayfası: malzemeler kart veya tablo olarak; kategori çipleri ve arama ile süzme; özet kartları; sağ tıkla stok ekle / tüket / düzenle / sil / partiler; SKT'si en yakın ürün için yapay zeka kartı; **"Rapor (PDF)"**. |
| **TarifPaneli** | `Paneller/TarifPaneli.cs` | Tarif listesi (kartlar), seçili tarifin numaralı hazırlanışı ve malzemelerinin stok durumu ("0 adet (4 adet SKT geçmiş)" gibi); yeni/düzenle/sil, **Tarifi pişir**, eksikleri listeye ekle, **Ne pişirsem?**, **"Tarif kartı (PDF)"**. |
| **AlisverisPaneli** | `Paneller/AlisverisPaneli.cs` | Alışveriş listesi: malzeme ekle, alındı işaretle, sil, alınanları temizle; özet kartlarıyla süzme; **"Listeyi yazdır (PDF)"**. |
| **MalzemeDuzenleFormu** | `Formlar/MalzemeDuzenleFormu.cs` | Yeni malzeme ekleme / düzenleme: ad, kategori, birim, minimum stok, tür (bozulabilir / kuru gıda; tür sonradan değiştirilemez). |
| **StokIslemFormu** | `Formlar/StokIslemFormu.cs` | Seçili malzemeye stok ekleme (miktar, SKT, açıklama) veya stoktan tüketme (`StokIslemTuru.Ekle / Tuket`). |
| **PartilerFormu** | `Formlar/PartilerFormu.cs` | Malzemenin stok partilerini SKT sırasıyla gösterir; bozulan partiyi atığa ayırır. |
| **KategorilerFormu** | `Formlar/KategorilerFormu.cs` | Kategori ekleme, yeniden adlandırma ve silme. |
| **TarifDuzenleFormu** | `Formlar/TarifDuzenleFormu.cs` | Tarif ekleme / düzenleme: ad, süre, porsiyon, hazırlanış, malzeme tablosu (`TarifSatiri`). |
| **TarifOneriFormu** | `Formlar/TarifOneriFormu.cs` | "Ne pişirsem?": yapay zeka sağlayıcısı seçimi, tarif sayısı ve tercih; tarifler yazıldıkça listeye düşer; beklerken ilerleme ve "Vazgeç"; öneriyi kaydetme, eksikleri alışveriş listesine ekleme. |
| **AlisverisKalemiFormu** | `Formlar/AlisverisKalemiFormu.cs` | Alışveriş listesine elle malzeme + miktar ekleme. |
| **Rapor önizleme penceresi** | DevExpress `ReportPrintTool` (`Raporlar/RaporYardimcisi.cs`) | Üç PDF raporun önizlemesi; buradan PDF'e aktarma ve yazdırma. "PDF olarak kaydet" doğrudan `SaveFileDialog` açar. |
| *(Ortak ata)* **DialogTabani** | `Formlar/DialogTabani.cs` | İletişim kutularının ortak atası: kaydetme hatasını Türkçe gösterir, pencereyi açık bırakır. |
| *(Ortak ata)* **PanelTabani** | `Paneller/PanelTabani.cs` | Sayfaların ortak atası: servis erişimi, yenileme, hata yakalama (`GuvenliAsync`). |

Özel kontroller (`Kontroller/`): `AracCubugu`, `AracAyirici`, `CipGrubu`, `OzetKarti`, `OzetKartlari`, `SayfaBasligi`, `YapayZekaKarti`. Yardımcılar (`Yardimcilar/`): `Tema` (tüm renk ve yazı tipleri), `Mesaj` (XtraMessageBox), `Ikon`, `GridYardimcisi`, `SayiEki`, `TurkceArayuzMetinleri`.

Raporlar (`Raporlar/`): `RaporTabani`, `KilerDurumRaporu`, `AlisverisListesiRaporu`, `TarifKartiRaporu`, `RaporYardimcisi`.

## 5. OOP kavramlarının kodda kullanımı

| Kavram | Nerede | Açıklama |
|---|---|---|
| **Soyut sınıf (abstraction)** | `Entities/BaseEntity.cs`, `Entities/Malzeme.cs`, `Entities/Istisnalar/KilerException.cs`, `Business/ServisTabani.cs`, `Business/YapayZeka/TarifOneriServisiTabani.cs`, `UI/Raporlar/RaporTabani.cs` | Ortak yapıyı tek yerde toplar; `Malzeme.DurumHesapla` ve `KilerException.Baslik` soyut üyelerdir. |
| **Kalıtım (inheritance)** | `BaseEntity` → `Malzeme` → `BozulabilirMalzeme` / `KuruGida`; `BaseEntity` → `Kategori`, `StokPartisi`, `StokHareketi`, `Tarif`, `AlisverisKalemi`; `KilerException` → 6 özel istisna; `ServisTabani` → 6 servis; `Repository<T>` → 4 repository; `TarifOneriServisiTabani` → `OllamaTarifServisi`, `ClaudeTarifServisi`; `DialogTabani : XtraForm`, `PanelTabani : XtraUserControl`, `RaporTabani : XtraReport` → 3 rapor | |
| **Çok biçimlilik (polymorphism)** | `Malzeme.DurumHesapla` (`BozulabilirMalzeme.cs`: SKT'ye göre Taze/Yaklaşıyor/Bozuk; `KuruGida.cs`: MinStok'a göre Yeterli/Azalıyor/Bitti); çağrı yeri `Business/Modeller/MalzemeOzeti.cs` (`malzeme.DurumHesapla(...)`). `OneriServisi` yalnızca `ITarifOneriServisi`'ni bilir; Ollama/Claude çalışma anında değişir (`SaglayiciSec`). `override ToString()` (`Malzeme`, `Kategori`, `Tarif`, sağlayıcılar). | |
| **Kapsülleme (encapsulation)** | Özel alanlı, doğrulamalı özellikler: `Malzeme.Ad/MinStok`, `StokPartisi.Miktar`, `Tarif.Ad/HazirlamaSuresiDk/Porsiyon`, `StokHareketi.Miktar`, `AlisverisKalemi.Miktar`, `TarifMalzeme.Miktar`, `BaseEntity.OlusturmaTarihi`; doğrulama `Entities/Dogrula.cs` (`BosOlamaz`, `Pozitif`, `NegatifOlamaz`, `Utc`) ve geçersizse `DogrulamaException`. `StokDusumu` (internal) iç ayrıntıyı gizler. | |
| **Arayüz (interface)** | `IRepository<T>`, `IMalzemeRepository`, `IStokPartisiRepository`, `ITarifRepository`, `IAlisverisRepository`, `IVeriBirimi`, `IVeriBirimiFabrikasi` (`DataAccess/`), `ITarifOneriServisi` (`Business/YapayZeka/ITarifOneriServisi.cs`) | Katmanlar birbirini arayüz üzerinden tanır. |
| **Genel tür (generics)** | `Repository<T> : IRepository<T> where T : BaseEntity` (`DataAccess/Repositoryler/Repository.cs`); `Dogrula.Pozitif<T>`, `NegatifOlamaz<T>`; `IProgress<T>`, `Func<..., Task>` temsilcileri | |
| **Özel istisnalar** | `Entities/Istisnalar/`: `DogrulamaException`, `YetersizStokException`, `KayitBulunamadiException`, `VeritabaniException`, `YapayZekaException`, `YapilandirmaException` | Hepsi `KilerException`'dan türer; `Mesaj.Hata` Türkçe mesajla gösterir. |
| **Şablon metot (Template Method)** | `TarifOneriServisiTabani.OnerileriAlAsync` iskeleti (talimat, şema, ayrıştırma) sabit; `JsonYanitAlAsync` alt sınıfta (`OllamaTarifServisi`, `ClaudeTarifServisi`) | |
| **Fabrika (Factory)** | `VeriBirimiFabrikasi` (`DataAccess/VeriBirimi.cs`), `KilerServisleri.Olustur()`, `YapayZekaYapilandirmasi.AyarlardanOlustur()`, `KilerDbContextFabrikasi` | |
| **Unit of Work + Repository** | `VeriBirimi` (`IVeriBirimi`: `KaydetAsync`, `IslemIcindeCalistirAsync` = transaction); repository'ler `DataAccess/Repositoryler/` | "Tarifi pişir" bu transaction içinde çalışır. |
| **Bağımlılık enjeksiyonu (constructor)** | Servisler `IVeriBirimiFabrikasi` alır (`ServisTabani` ctor); `OneriServisi(IVeriBirimiFabrikasi, SaglayiciSecenekleri)`; paneller `KilerServisleri` ile başlatılır (`PanelTabani.BaslatAsync`) | |
| **Kompozisyon / ilişkiler** | `Kategori` 1—* `Malzeme`, `Malzeme` 1—* `StokPartisi`/`StokHareketi`, `Tarif` *—* `Malzeme` (`TarifMalzeme`), `KilerServisleri` altı servisi barındırır | |
| **Kayıt türleri (record)** | `EksikMalzeme`, `MalzemeOzeti`, `TarifOzeti`, `TarifMalzemeOzeti`, `AlisverisKalemiOzeti`, `HamTarifOnerisi`, `KilerKalemi`, `OneriIstegi` | Değişmez veri taşıyıcıları. |
| **Eklenti (extension) metotları** | `Entities/Enumlar/BirimUzantilari.cs` (`Kisaltma`, `Yaz`), `EnumMetinleri.cs` (`Metin`) | |
| **Enum** | `Birim`, `StokDurumu`, `HareketTuru`, `TarifKaynagi`, `YapayZekaSaglayici`, `StokIslemTuru`, `Vurgu` | |
| **Olaylar ve temsilciler** | Form olayları (`Click`, `FocusedRowChanged`, `AlertClick`), `AracCubugu`/`OzetKarti` özel olayları (`SecimDegisti`, `NePisirsemIstendi`), formlara geçirilen `Func<..., Task>` kaydet temsilcileri | |
| **Soyutlama ile kod tekrarının azaltılması** | `DialogTabani`, `PanelTabani`, `RaporTabani` | Ortak davranış tek yerde. |
| **Statik yardımcı sınıflar** | `Dogrula`, `TarifDogrulayici`, `HazirlanisBicimleyici`, `MetinDenetimi`, `Tema`, `Mesaj`, `Ikon` | |
| **Asenkron programlama** | `async`/`await` tüm veritabanı ve HTTP çağrılarında; `OllamaTarifServisi` akışlı (`HttpCompletionOption.ResponseHeadersRead`), `CancellationToken` ile iptal | |
| **LINQ ve lambda** | Repository sorguları (`StokPartisiRepository`), servis dönüşümleri (`TarifOzeti.Olustur`) | |
| **ORM ilişkisi: TPH kalıtım eşlemesi** | `Yapilandirmalar/MalzemeYapilandirmasi.cs` | Kalıtım hiyerarşisi tek tabloda (`Tur` ayırıcı). |

## 6. İş kuralları (kodda yeri)

| Kural | Yer |
|---|---|
| Tarifi pişir: FEFO düşme, yetersizse hiçbir şey düşülmez (transaction) | `TarifServisi.TarifiPisirAsync`, `StokDusumu`, `VeriBirimi.IslemIcindeCalistirAsync` |
| Geçmiş SKT ile stok eklenemez, miktar pozitif olmalı | `StokServisi.StokEkleAsync` |
| Yapay zeka çıktısı doğrulama (porsiyon başına miktar üst sınırı) | `Business/YapayZeka/TarifDogrulayici.cs`, çağrı: `OneriServisi.Donustur` |
| Claude anahtarı yoksa seçilemez, Ollama kullanılır | `ClaudeTarifServisi.HazirMi`, `OneriServisi.SaglayiciSec`, `YapayZekaYapilandirmasi` |

## 7. NuGet paketleri ve sürümleri

| Paket | Sürüm | Proje |
|---|---|---|
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.11 | AkilliKiler.DataAccess |
| Microsoft.EntityFrameworkCore.Design | 8.0.11 | AkilliKiler.DataAccess |
| Microsoft.Extensions.Configuration.Json | 8.0.1 | AkilliKiler.DataAccess |
| DevExpress.Win.Grid | 25.1.5 | AkilliKiler.UI |
| DevExpress.Win.Design | 25.1.5 | AkilliKiler.UI |
| DevExpress.Win.Reporting | 25.1.5 | AkilliKiler.UI |
| dotnet-ef (yerel araç, `.config/dotnet-tools.json`) | 8.0.11 | geliştirme aracı |

`AkilliKiler.Entities` ve `AkilliKiler.Business` doğrudan NuGet paketi kullanmaz (Business, DataAccess üzerinden EF Core'u dolaylı alır).
DevExpress paketleri kurulumla gelen yerel "DevExpress 25.1 Local" kaynağından yüklenir (lisans gerekir). Docker imajı: `postgres:16`.
Yapay zeka çağrıları ek paket olmadan `HttpClient` + `System.Text.Json` ile yapılır.

## 8. Yazılım ve araçlar

Visual Studio 2022 (formlar), VS Code + Claude (kod), Docker Desktop (PostgreSQL 16), Ollama (`qwen2.5:7b`), DevExpress 25.1, Mermaid (diyagramlar, `docs/diyagramlar`).
