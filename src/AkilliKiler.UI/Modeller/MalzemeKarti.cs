using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Yardimcilar;

namespace AkilliKiler.UI.Modeller;

/// <summary>
/// Kiler ekranındaki bir malzeme kartının (ve tablo satırının) gösterim bilgisi. Servisten gelen
/// <see cref="MalzemeOzeti"/>'ne, kartta gereken ilerleme oranını ve rozet metnini ekler.
/// </summary>
public sealed class MalzemeKarti
{
    private readonly int? _kalanGun;

    /// <param name="oran">İlerleme çubuğunun doluluğu (0-1): bozulabilirde SKT'ye kalan sürenin oranı,
    /// kuru gıdada stoğun minimum stoğa oranı.</param>
    /// <param name="kalanGun">En yakın SKT'ye kalan gün (bozulabilir, SKT'si olan malzemelerde).</param>
    public MalzemeKarti(MalzemeOzeti ozet, double oran, int? kalanGun)
    {
        Ozet = ozet;
        Oran = Math.Clamp(oran, 0, 1);
        _kalanGun = kalanGun;
    }

    public MalzemeOzeti Ozet { get; }

    // Tablo sütunları, arama ve süzgeçler için servis özetinin alanları.
    public int Id => Ozet.Id;
    public string Ad => Ozet.Ad;
    public int KategoriId => Ozet.KategoriId;
    public string KategoriAdi => Ozet.KategoriAdi;
    public string TurAdi => Ozet.TurAdi;
    public string MiktarYazisi => Ozet.MiktarYazisi;
    public string MinStokYazisi => Ozet.MinStokYazisi;
    public DateOnly? EnYakinSkt => Ozet.EnYakinSkt;
    public StokDurumu Durum => Ozet.Durum;
    public string DurumMetni => Ozet.DurumMetni;
    public bool BozulabilirMi => Ozet.BozulabilirMi;

    /// <summary>Kartta adın altındaki satır: "400 g · min 200 g".</summary>
    public string AltSatir => $"{MiktarYazisi} · min {MinStokYazisi}";

    public double Oran { get; }

    /// <summary>Karttaki durum rozeti: "21 gün kaldı", "SKT geçti", "Azalıyor", "Taze", "Bitti"...</summary>
    public string RozetMetni => Durum switch
    {
        StokDurumu.Bozuk => "SKT geçti",
        StokDurumu.Bitti => "Bitti",
        StokDurumu.Azaliyor => "Azalıyor",
        StokDurumu.Yeterli => "Yeterli",
        _ => _kalanGun switch
        {
            null => "Taze",
            0 => "Bugün son gün",
            int gun => $"{gun} gün kaldı"
        }
    };

    /// <summary>Rozet ve ilerleme çubuğunun rengi: iyi zeytin, uyarı bal, SKT geçti kiremit, bitti gri.</summary>
    public Vurgu Vurgu => Durum switch
    {
        StokDurumu.Bozuk => Vurgu.Tehlike,
        StokDurumu.Yaklasiyor or StokDurumu.Azaliyor => Vurgu.Uyari,
        StokDurumu.Bitti => Vurgu.Notr,
        _ => Vurgu.Basari
    };
}
