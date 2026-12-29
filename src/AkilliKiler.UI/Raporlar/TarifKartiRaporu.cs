using AkilliKiler.Business;
using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AkilliKiler.UI.Raporlar;

/// <summary>Tarif kartındaki malzeme satırı (veri kaynağı öğesi).</summary>
public sealed record TarifRaporMalzemesi(string Malzeme, string Gereken, string Stokta, string Durum, Vurgu Vurgu)
{
    public Color Zemin => Tema.AcikRenk(Vurgu);
    public Color Yazi => Tema.YaziRengi(Vurgu);
}

/// <summary>Tarif kartının ana (tek satırlık) veri kaynağı.</summary>
public sealed record TarifRaporKaynagi(string Rapor);

/// <summary>Tarif kartındaki numaralı hazırlanış adımı (veri kaynağı öğesi).</summary>
public sealed record TarifRaporAdimi(string No, string Metin);

/// <summary>
/// Tek bir tarifin kartı: ad, süre, porsiyon, kaynak, malzeme tablosu (stok durumuyla) ve her biri
/// ayrı satırda numaralı hazırlanış adımları.
/// </summary>
public class TarifKartiRaporu : RaporTabani
{
    private static readonly (string Metin, float X, float Genislik, TextAlignment Hiza)[] Sutunlar =
    [
        ("Malzeme", 0, 210, TextAlignment.MiddleLeft),
        ("Gereken", 210, 110, TextAlignment.MiddleLeft),
        ("Stokta", 320, 260, TextAlignment.MiddleLeft),
        ("Durum", 580, 167, TextAlignment.MiddleCenter)
    ];

    public TarifKartiRaporu(TarifOzeti tarif, DateTime? raporTarihi = null) : base("Tarif Kartı", raporTarihi)
    {
        // Ana rapor tek satırlık boş bir kaynakla çalışır; asıl içerik aşağıdaki iki alt raporda
        // (malzemeler ve adımlar) kendi veri kaynaklarından gelir.
        DataSource = new List<TarifRaporKaynagi> { new("tarif") };
        Bands.Add(new DetailBand { HeightF = 0 });
        Bands.Add(TarifBasligi(tarif));
        Bands.Add(MalzemeBolumu(tarif));
        Bands.Add(AdimBolumu(tarif));
    }

    /// <summary>Tarif adı ve süre / porsiyon / kaynak bilgisi.</summary>
    private static GroupHeaderBand TarifBasligi(TarifOzeti tarif)
    {
        var bant = IlkSayfaBolumu(nameof(TarifRaporKaynagi.Rapor), 104);
        bant.Controls.Add(new XRLabel
        {
            Text = tarif.Ad,
            BoundsF = new RectangleF(0, 0, IcerikGenisligi, 42),
            Font = Baslik(20f, FontStyle.Bold),
            ForeColor = Tema.AnaMetin,
            TextAlignment = TextAlignment.MiddleLeft,
            CanGrow = true,
            WordWrap = true,
            Padding = new PaddingInfo(2, 2, 0, 0)
        });

        var bilgiler = new (string Baslik, string Deger)[]
        {
            ("Hazırlama süresi", $"{tarif.HazirlamaSuresiDk} dk"),
            ("Porsiyon", $"{tarif.Porsiyon} kişilik"),
            ("Kaynak", tarif.KaynakMetni)
        };
        const float genislik = 180f;
        for (var i = 0; i < bilgiler.Length; i++)
        {
            var x = i * (genislik + 10);
            bant.Controls.Add(Kutu(x, 52, genislik, 46, Tema.KenarCubugu,
                Etiket(bilgiler[i].Baslik, 6, 3, genislik - 12, 16, Yazi(8.5f), Tema.IkincilMetin),
                Etiket(bilgiler[i].Deger, 6, 19, genislik - 12, 24, Yazi(12f, FontStyle.Bold), Tema.AnaMetin)));
        }
        return bant;
    }

    private static DetailReportBand MalzemeBolumu(TarifOzeti tarif)
    {
        var rapor = new DetailReportBand
        {
            Level = 0,
            DataSource = tarif.Malzemeler
                .Select(m => new TarifRaporMalzemesi(
                    m.MalzemeAdi, m.GerekenYazisi, m.MevcutYazisi, m.DurumMetni,
                    m.YeterliMi ? Vurgu.Basari : Vurgu.Tehlike))
                .ToList()
        };

        var baslik = new ReportHeaderBand { HeightF = 62 };
        baslik.Controls.Add(Etiket("Malzemeler", 0, 8, IcerikGenisligi, 28, Baslik(14f, FontStyle.Bold), Tema.Kiremit));
        baslik.Controls.AddRange(SutunBasliklari(38, 22, Sutunlar));

        var satir = new DetailBand { HeightF = 26 };
        var durum = BagliEtiket(nameof(TarifRaporMalzemesi.Durum), 586, 3, 155, 20, Yazi(8.5f, FontStyle.Bold), Tema.AnaMetin);
        RozetBagla(durum);
        satir.Controls.AddRange(
        [
            BagliEtiket(nameof(TarifRaporMalzemesi.Malzeme), 0, 0, 210, 25, Yazi(9.5f, FontStyle.Bold), Tema.AnaMetin),
            BagliEtiket(nameof(TarifRaporMalzemesi.Gereken), 210, 0, 110, 25, Yazi(9.5f), Tema.AnaMetin),
            BagliEtiket(nameof(TarifRaporMalzemesi.Stokta), 320, 0, 260, 25, Yazi(9f), Tema.IkincilMetin),
            durum,
            SatirCizgisi(25)
        ]);

        rapor.Bands.AddRange([baslik, satir]);
        return rapor;
    }

    private static DetailReportBand AdimBolumu(TarifOzeti tarif)
    {
        var adimlar = HazirlanisBicimleyici.Adimlar(tarif.Aciklama);
        var rapor = new DetailReportBand
        {
            Level = 1,
            DataSource = adimlar.Select((metin, i) => new TarifRaporAdimi($"{i + 1}.", metin)).ToList()
        };

        var baslik = new ReportHeaderBand { HeightF = 52 };
        baslik.Controls.Add(Etiket("Hazırlanış", 0, 20, IcerikGenisligi, 28, Baslik(14f, FontStyle.Bold), Tema.Kiremit));

        var satir = new DetailBand { HeightF = 28 };
        var metin = BagliEtiket(nameof(TarifRaporAdimi.Metin), 36, 4, IcerikGenisligi - 36, 20, Yazi(10.5f), Tema.AnaMetin);
        metin.CanGrow = true;
        satir.Controls.AddRange(
        [
            BagliEtiket(nameof(TarifRaporAdimi.No), 0, 4, 32, 20, Yazi(10.5f, FontStyle.Bold), Tema.Kiremit, TextAlignment.TopRight),
            metin
        ]);

        rapor.Bands.AddRange([baslik, satir]);
        return rapor;
    }
}
