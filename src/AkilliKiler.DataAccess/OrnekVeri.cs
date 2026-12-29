using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.DataAccess;

/// <summary>
/// İlk açılışta boş veritabanına eklenen örnek kiler ve tarifler.
/// Bütün SKT ve eklenme tarihleri sabit değil, bugüne (<see cref="DateTime.Today"/>) göre göreli hesaplanır;
/// böylece veriler uygulama ne zaman ilk kez açılırsa açılsın aynı dağılımla görünür:
/// çoğu malzeme taze, 2'sinin SKT'si 1-3 gün içinde yaklaşıyor, 1'inin SKT'si geçmiş,
/// 1 kuru gıda azalıyor, 1 kuru gıda bitmiş.
/// </summary>
internal static class OrnekVeri
{
    public static void Ekle(KilerDbContext db)
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);

        // Kategoriler
        var sut = new Kategori { Ad = "Süt Ürünleri" };
        var sebze = new Kategori { Ad = "Sebze ve Meyve" };
        var et = new Kategori { Ad = "Et ve Tavuk" };
        var bakliyat = new Kategori { Ad = "Bakliyat ve Tahıl" };
        var temel = new Kategori { Ad = "Temel Gıda" };
        db.Kategoriler.AddRange(sut, sebze, et, bakliyat, temel);

        // Bozulabilir malzemeler
        var sutMalzeme = new BozulabilirMalzeme { Ad = "Süt", Kategori = sut, Birim = Birim.Litre, MinStok = 1 };
        var yumurta = new BozulabilirMalzeme { Ad = "Yumurta", Kategori = sut, Birim = Birim.Adet, MinStok = 6 };
        var peynir = new BozulabilirMalzeme { Ad = "Beyaz Peynir", Kategori = sut, Birim = Birim.Gram, MinStok = 200 };
        var yogurt = new BozulabilirMalzeme { Ad = "Yoğurt", Kategori = sut, Birim = Birim.Gram, MinStok = 500 };
        var domates = new BozulabilirMalzeme { Ad = "Domates", Kategori = sebze, Birim = Birim.Kilogram, MinStok = 0.5m };
        var biber = new BozulabilirMalzeme { Ad = "Sivri Biber", Kategori = sebze, Birim = Birim.Adet, MinStok = 3 };
        var sogan = new BozulabilirMalzeme { Ad = "Soğan", Kategori = sebze, Birim = Birim.Adet, MinStok = 2 };
        var tavuk = new BozulabilirMalzeme { Ad = "Tavuk Göğsü", Kategori = et, Birim = Birim.Gram, MinStok = 250 };

        // Kuru gıdalar
        var un = new KuruGida { Ad = "Un", Kategori = temel, Birim = Birim.Kilogram, MinStok = 1 };
        var seker = new KuruGida { Ad = "Toz Şeker", Kategori = temel, Birim = Birim.Kilogram, MinStok = 0.5m };
        var tuz = new KuruGida { Ad = "Tuz", Kategori = temel, Birim = Birim.Gram, MinStok = 100 };
        var zeytinyagi = new KuruGida { Ad = "Zeytinyağı", Kategori = temel, Birim = Birim.Litre, MinStok = 0.5m };
        var pirinc = new KuruGida { Ad = "Pirinç", Kategori = bakliyat, Birim = Birim.Kilogram, MinStok = 1 };
        var mercimek = new KuruGida { Ad = "Kırmızı Mercimek", Kategori = bakliyat, Birim = Birim.Gram, MinStok = 250 };
        var makarna = new KuruGida { Ad = "Makarna", Kategori = bakliyat, Birim = Birim.Paket, MinStok = 1 };

        db.Malzemeler.AddRange(
            sutMalzeme, yumurta, peynir, yogurt, domates, biber, sogan, tavuk,
            un, seker, tuz, zeytinyagi, pirinc, mercimek, makarna);

        // Stok partileri: (malzeme, miktar, kaç gün önce eklendi, SKT'ye kalan gün; eksi değer: SKT geçmiş)
        PartiEkle(db, bugun, sutMalzeme, 1, 3, 2);       // Yaklaşıyor (2 gün)
        PartiEkle(db, bugun, domates, 1.5m, 2, 1);       // Yaklaşıyor (1 gün)
        PartiEkle(db, bugun, yumurta, 4, 9, -2);         // SKT geçmiş (2 gün önce)
        PartiEkle(db, bugun, peynir, 400, 5, 25);
        PartiEkle(db, bugun, yogurt, 750, 1, 8);
        PartiEkle(db, bugun, biber, 6, 2, 7);
        PartiEkle(db, bugun, sogan, 3, 7, 20);
        PartiEkle(db, bugun, sogan, 4, 1, 30);           // Aynı malzemenin ikinci partisi
        PartiEkle(db, bugun, tavuk, 600, 1, 9);
        PartiEkle(db, bugun, un, 2, 30, 240);
        PartiEkle(db, bugun, seker, 1, 30, null);
        PartiEkle(db, bugun, tuz, 750, 60, null);
        PartiEkle(db, bugun, zeytinyagi, 1, 20, 365);
        PartiEkle(db, bugun, pirinc, 0.8m, 15, 300);     // Azalıyor (minimum 1 kg)
        PartiEkle(db, bugun, mercimek, 500, 10, 200);
        // Makarna bitmiş: alınmış ve tamamı tüketilmiş, stokta parti kalmamış.
        HareketEkle(db, makarna, HareketTuru.Giris, 2, 30);
        HareketEkle(db, makarna, HareketTuru.Tuketim, 2, 4);

        // Tarifler
        db.Tarifler.AddRange(
            TarifOlustur("Menemen", "Biber ve soğanı zeytinyağında kavurun.\nDomatesi ekleyip suyunu çekene kadar pişirin.\nYumurtaları kırıp karıştırarak pişirin.", 20, 2,
                (yumurta, 3), (domates, 0.3m), (biber, 2), (sogan, 1), (zeytinyagi, 0.02m), (tuz, 3)),
            TarifOlustur("Mercimek Çorbası", "Soğanı zeytinyağında kavurun.\nUnu ekleyip kokusu çıkana kadar çevirin.\nYıkanmış mercimeği ve suyu ekleyip yumuşayana kadar pişirin.\nBlenderdan geçirip tuzunu ayarlayın.", 40, 4,
                (mercimek, 250), (sogan, 1), (un, 0.02m), (zeytinyagi, 0.03m), (tuz, 10)),
            TarifOlustur("Pirinç Pilavı", "Pirinci yıkayıp süzün.\nZeytinyağında kavurun.\nSıcak su ve tuzu ekleyip kısık ateşte suyunu çekene kadar pişirin.\n10 dakika demlendirip servis edin.", 30, 4,
                (pirinc, 0.4m), (zeytinyagi, 0.03m), (tuz, 8)),
            TarifOlustur("Tavuk Sote", "Kuşbaşı doğranmış tavuğu zeytinyağında suyunu salıp çekene kadar pişirin.\nSoğan ve biberi ekleyip kavurun.\nDomatesi ekleyip 10 dakika daha pişirin.", 35, 3,
                (tavuk, 500), (sogan, 1), (biber, 2), (domates, 0.3m), (zeytinyagi, 0.03m), (tuz, 5)),
            TarifOlustur("Peynirli Omlet", "Yumurtaları tuzla çırpın.\nUfalanmış peyniri ekleyin.\nZeytinyağı kızdırılmış tavada iki yüzü de pişene kadar pişirin.", 10, 1,
                (yumurta, 2), (peynir, 50), (zeytinyagi, 0.01m), (tuz, 2)));

        // Alışveriş listesi
        db.AlisverisKalemleri.AddRange(
            new AlisverisKalemi { Malzeme = sutMalzeme, Miktar = 2 },
            new AlisverisKalemi { Malzeme = pirinc, Miktar = 1 },
            new AlisverisKalemi { Malzeme = makarna, Miktar = 2 });
    }

    private static void PartiEkle(KilerDbContext db, DateOnly bugun, Malzeme malzeme,
        decimal miktar, int kacGunOnce, int? sktyeKalanGun)
    {
        db.StokPartileri.Add(new StokPartisi
        {
            Malzeme = malzeme,
            Miktar = miktar,
            EklenmeTarihi = GunOnce(kacGunOnce),
            SonKullanmaTarihi = sktyeKalanGun is int gun ? bugun.AddDays(gun) : null
        });

        HareketEkle(db, malzeme, HareketTuru.Giris, miktar, kacGunOnce);
    }

    private static void HareketEkle(KilerDbContext db, Malzeme malzeme, HareketTuru tur, decimal miktar, int kacGunOnce) =>
        db.StokHareketleri.Add(new StokHareketi
        {
            Malzeme = malzeme,
            Tur = tur,
            Miktar = miktar,
            Tarih = GunOnce(kacGunOnce),
            Aciklama = "Örnek veri"
        });

    /// <summary>Bugünün başlangıcından (yerel saat) verilen gün kadar öncesi, UTC olarak.</summary>
    private static DateTime GunOnce(int gun) => DateTime.Today.AddDays(-gun).AddHours(10).ToUniversalTime();

    private static Tarif TarifOlustur(string ad, string aciklama, int sureDk, int porsiyon,
        params (Malzeme Malzeme, decimal Miktar)[] malzemeler)
    {
        var tarif = new Tarif
        {
            Ad = ad,
            Aciklama = aciklama,
            HazirlamaSuresiDk = sureDk,
            Porsiyon = porsiyon,
            Kaynak = TarifKaynagi.Kullanici
        };

        foreach (var (malzeme, miktar) in malzemeler)
            tarif.Malzemeler.Add(new TarifMalzeme { Malzeme = malzeme, Miktar = miktar });

        return tarif;
    }
}
