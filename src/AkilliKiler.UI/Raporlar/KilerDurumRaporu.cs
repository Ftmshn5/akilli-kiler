using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AkilliKiler.UI.Raporlar;

/// <summary>Kiler durum raporunda bir malzeme satırı (veri kaynağı öğesi).</summary>
public sealed record KilerRaporSatiri(
    string Rapor, string Kategori, string Malzeme, string Tur, string Stok, string MinStok, string Skt, string Durum, Vurgu Vurgu)
{
    public Color Zemin => Tema.AcikRenk(Vurgu);
    public Color Yazi => Tema.YaziRengi(Vurgu);
}

/// <summary>
/// Kilerdeki malzemeleri kategoriye göre gruplu listeler: stok, minimum stok, en yakın SKT ve
/// uygulamadaki renklerle durum (SKT geçti kiremit, yaklaşıyor/azalıyor bal sarısı, iyi zeytin yeşili, bitti gri).
/// Üstte rapor tarihi ve özet sayıları bulunur.
/// </summary>
public class KilerDurumRaporu : RaporTabani
{
    private static readonly (string Metin, float X, float Genislik, TextAlignment Hiza)[] Sutunlar =
    [
        ("Malzeme", 0, 190, TextAlignment.MiddleLeft),
        ("Tür", 190, 95, TextAlignment.MiddleLeft),
        ("Stok", 285, 105, TextAlignment.MiddleLeft),
        ("Min. stok", 390, 105, TextAlignment.MiddleLeft),
        ("En yakın SKT", 495, 105, TextAlignment.MiddleLeft),
        ("Durum", 600, 147, TextAlignment.MiddleCenter)
    ];

    public KilerDurumRaporu(IReadOnlyList<MalzemeOzeti> malzemeler, DateTime? raporTarihi = null)
        : base("Kiler Durum Raporu", raporTarihi)
    {
        DataSource = malzemeler
            .OrderBy(m => m.KategoriAdi, Siralayici)
            .ThenBy(m => m.Ad, Siralayici)
            .Select(m => new KilerRaporSatiri(
                "kiler", m.KategoriAdi, m.Ad, m.TurAdi, m.MiktarYazisi, m.MinStokYazisi,
                TarihYaz(m.EnYakinSkt), m.DurumMetni, VurguBul(m.Durum)))
            .ToList();

        // DevExpress'te en son eklenen grup başlığı en dıştaki olur: önce kategori, sonra (ilk sayfada
        // bir kez basılan) özet eklenir; böylece özet kategorilerden önce gelir.
        Bands.Add(KategoriBasligi());
        Bands.Add(OzetBandi(malzemeler));
        Bands.Add(SatirBandi());
        Bands.Add(new GroupFooterBand { HeightF = 14, Level = 0 });
    }

    private static readonly StringComparer Siralayici = StringComparer.Create(Turkce, ignoreCase: true);

    /// <summary>Uygulamadaki kural: iyi zeytin, uyarı bal, SKT geçti kiremit, bitti gri.</summary>
    internal static Vurgu VurguBul(StokDurumu durum) => durum switch
    {
        StokDurumu.Bozuk => Vurgu.Tehlike,
        StokDurumu.Yaklasiyor or StokDurumu.Azaliyor => Vurgu.Uyari,
        StokDurumu.Bitti => Vurgu.Notr,
        _ => Vurgu.Basari
    };

    private static GroupHeaderBand OzetBandi(IReadOnlyList<MalzemeOzeti> malzemeler)
    {
        var bant = IlkSayfaBolumu(nameof(KilerRaporSatiri.Rapor), 108);
        bant.Controls.Add(Etiket("Özet", 0, 0, 300, 22, Baslik(12f, FontStyle.Bold), Tema.AnaMetin));

        var kutular = new (string Baslik, int Sayi, Vurgu Vurgu)[]
        {
            ("Toplam malzeme", malzemeler.Count, Vurgu.Bilgi),
            ("SKT geçen", malzemeler.Count(m => m.Durum == StokDurumu.Bozuk), Vurgu.Tehlike),
            ("SKT yaklaşan", malzemeler.Count(m => m.Durum == StokDurumu.Yaklasiyor), Vurgu.Uyari),
            ("Azalan", malzemeler.Count(m => m.Durum == StokDurumu.Azaliyor), Vurgu.Uyari),
            ("Biten", malzemeler.Count(m => m.Durum == StokDurumu.Bitti), Vurgu.Notr)
        };

        const float bosluk = 8f;
        var genislik = (IcerikGenisligi - bosluk * (kutular.Length - 1)) / kutular.Length;
        for (var i = 0; i < kutular.Length; i++)
        {
            var (ad, sayi, vurgu) = kutular[i];
            var x = i * (genislik + bosluk);
            // "Toplam" kutusu nötr kalır; diğerleri 0 ise soluk, değilse durum renginde çizilir.
            var kutuVurgusu = i == 0 ? Vurgu.Notr : sayi == 0 ? Vurgu.Notr : vurgu;

            var deger = Etiket(sayi.ToString(), 0, 4, genislik, 34, Baslik(22f, FontStyle.Bold),
                i == 0 ? Tema.AnaMetin : Tema.YaziRengi(kutuVurgusu), TextAlignment.MiddleCenter);
            var aciklama = Etiket(ad, 0, 38, genislik, 20, Yazi(9f), Tema.IkincilMetin, TextAlignment.MiddleCenter);
            bant.Controls.Add(Kutu(x, 30, genislik, 64, i == 0 ? Tema.KenarCubugu : Tema.AcikRenk(kutuVurgusu), deger, aciklama));
        }

        // Bandın altı sonraki kategoriden ayrılsın.
        return bant;
    }

    private static GroupHeaderBand KategoriBasligi()
    {
        var bant = new GroupHeaderBand
        {
            HeightF = 56,
            RepeatEveryPage = true,
            GroupUnion = GroupUnion.WithFirstDetail,
            Level = 0
        };
        bant.GroupFields.Add(new GroupField(nameof(KilerRaporSatiri.Kategori), XRColumnSortOrder.None));
        bant.Controls.Add(BagliEtiket(nameof(KilerRaporSatiri.Kategori), 0, 0, IcerikGenisligi, 28,
            Baslik(13f, FontStyle.Bold), Tema.Kiremit));
        bant.Controls.AddRange(SutunBasliklari(30, 22, Sutunlar));
        return bant;
    }

    private DetailBand SatirBandi()
    {
        var bant = new DetailBand { HeightF = 26 };

        var durum = BagliEtiket(nameof(KilerRaporSatiri.Durum), 600 + 6, 3, 147 - 12, 20, Yazi(8.5f, FontStyle.Bold), Tema.AnaMetin);
        RozetBagla(durum);

        bant.Controls.AddRange(
        [
            BagliEtiket(nameof(KilerRaporSatiri.Malzeme), 0, 0, 190, 25, Yazi(9.5f, FontStyle.Bold), Tema.AnaMetin),
            BagliEtiket(nameof(KilerRaporSatiri.Tur), 190, 0, 95, 25, Yazi(9f), Tema.IkincilMetin),
            BagliEtiket(nameof(KilerRaporSatiri.Stok), 285, 0, 105, 25, Yazi(9f), Tema.AnaMetin),
            BagliEtiket(nameof(KilerRaporSatiri.MinStok), 390, 0, 105, 25, Yazi(9f), Tema.IkincilMetin),
            BagliEtiket(nameof(KilerRaporSatiri.Skt), 495, 0, 105, 25, Yazi(9f), Tema.AnaMetin),
            durum,
            SatirCizgisi(25)
        ]);
        return bant;
    }
}
