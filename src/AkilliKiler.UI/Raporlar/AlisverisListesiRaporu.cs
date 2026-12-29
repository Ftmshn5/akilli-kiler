using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AkilliKiler.UI.Raporlar;

/// <summary>Alışveriş listesi raporunda bir kalem (veri kaynağı öğesi).</summary>
public sealed record AlisverisRaporSatiri(string Rapor, string Kategori, string Malzeme, string Miktar, string Birim);

/// <summary>
/// Yalnızca alınacak (henüz alınmamış) kalemleri kategoriye göre gruplu yazdırır. Her satırın başında
/// market alışverişinde işaretlenebilecek boş bir kutu, ardından malzeme, miktar ve birim bulunur.
/// </summary>
public class AlisverisListesiRaporu : RaporTabani
{
    private const float KutuX = 4f;
    private const float AdX = 30f;
    private const float MiktarX = 430f;
    private const float BirimX = 590f;

    public AlisverisListesiRaporu(IReadOnlyList<AlisverisKalemiOzeti> kalemler, DateTime? raporTarihi = null)
        : base("Alışveriş Listesi", raporTarihi)
    {
        var alinacaklar = kalemler.Where(k => !k.AlindiMi).ToList();
        var siralayici = StringComparer.Create(Turkce, ignoreCase: true);

        DataSource = alinacaklar
            .OrderBy(k => k.KategoriAdi, siralayici)
            .ThenBy(k => k.MalzemeAdi, siralayici)
            .Select(k => new AlisverisRaporSatiri(
                "liste", k.KategoriAdi, k.MalzemeAdi, k.Miktar.ToString("0.###", Turkce), k.Birim.Kisaltma()))
            .ToList();

        var kategoriSayisi = alinacaklar.Select(k => k.KategoriAdi).Distinct().Count();
        var ozet = IlkSayfaBolumu(nameof(AlisverisRaporSatiri.Rapor), 40);
        ozet.Controls.Add(Etiket($"{alinacaklar.Count} kalem · {kategoriSayisi} kategori", 0, 0, IcerikGenisligi, 24,
            Yazi(10f), Tema.IkincilMetin));

        var baslik = new GroupHeaderBand { HeightF = 58, RepeatEveryPage = true, GroupUnion = GroupUnion.WithFirstDetail, Level = 0 };
        baslik.GroupFields.Add(new GroupField(nameof(AlisverisRaporSatiri.Kategori), XRColumnSortOrder.None));
        baslik.Controls.Add(BagliEtiket(nameof(AlisverisRaporSatiri.Kategori), 0, 0, IcerikGenisligi, 28,
            Baslik(13f, FontStyle.Bold), Tema.Kiremit));
        baslik.Controls.AddRange(SutunBasliklari(30, 22,
            ("", 0, AdX, TextAlignment.MiddleLeft),
            ("Malzeme", AdX, MiktarX - AdX, TextAlignment.MiddleLeft),
            ("Miktar", MiktarX, BirimX - MiktarX - 6, TextAlignment.MiddleRight),
            ("Birim", BirimX + 6, IcerikGenisligi - BirimX - 6, TextAlignment.MiddleLeft)));

        var satir = new DetailBand { HeightF = 30 };
        var kutu = new XRLabel
        {
            BoundsF = new RectangleF(KutuX + 2, 7, 14, 14),
            Borders = BorderSide.All,
            BorderColor = Tema.IkincilMetin,
            BorderWidth = 1.5f
        };
        satir.Controls.AddRange(
        [
            kutu,
            BagliEtiket(nameof(AlisverisRaporSatiri.Malzeme), AdX, 0, MiktarX - AdX, 29, Yazi(11f), Tema.AnaMetin),
            BagliEtiket(nameof(AlisverisRaporSatiri.Miktar), MiktarX, 0, BirimX - MiktarX - 6, 29,
                Yazi(11f, FontStyle.Bold), Tema.AnaMetin, TextAlignment.MiddleRight),
            BagliEtiket(nameof(AlisverisRaporSatiri.Birim), BirimX + 6, 0, IcerikGenisligi - BirimX - 6, 29, Yazi(11f), Tema.IkincilMetin),
            SatirCizgisi(29)
        ]);

        Bands.AddRange([baslik, ozet, satir, new GroupFooterBand { HeightF = 14, Level = 0 }]);
    }
}
