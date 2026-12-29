using AkilliKiler.Business.YapayZeka;
using AkilliKiler.DataAccess;

namespace AkilliKiler.Business;

/// <summary>
/// Arayüzün kullandığı tüm servisleri tek yerden sağlar. Arayüz katmanı veri erişim
/// sınıflarını tanımadan servislere bu sınıf üzerinden ulaşır.
/// </summary>
public class KilerServisleri
{
    public KilerServisleri(IVeriBirimiFabrikasi fabrika, SaglayiciSecenekleri yapayZeka)
    {
        Kategori = new KategoriServisi(fabrika);
        Malzeme = new MalzemeServisi(fabrika);
        Stok = new StokServisi(fabrika);
        Tarif = new TarifServisi(fabrika);
        Alisveris = new AlisverisServisi(fabrika);
        Oneri = new OneriServisi(fabrika, yapayZeka);
    }

    /// <summary>Ayar dosyasındaki veritabanına ve yapay zeka ayarlarına göre servisleri oluşturur.</summary>
    public static KilerServisleri Olustur() =>
        new(new VeriBirimiFabrikasi(), YapayZekaYapilandirmasi.AyarlardanOlustur());

    public KategoriServisi Kategori { get; }
    public MalzemeServisi Malzeme { get; }
    public StokServisi Stok { get; }
    public TarifServisi Tarif { get; }
    public AlisverisServisi Alisveris { get; }
    public OneriServisi Oneri { get; }
}
