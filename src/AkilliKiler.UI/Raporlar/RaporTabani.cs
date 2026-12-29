using System.Drawing.Printing;
using System.Globalization;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AkilliKiler.UI.Raporlar;

/// <summary>
/// Bütün PDF raporların ortak atası: A4 sayfa, her sayfanın üstünde uygulama adı, serif rapor başlığı
/// ve rapor tarihi; altında "Sayfa 1 / 2" sayfa numarası. Alt sınıflar yalnızca kendi gövde bantlarını
/// (rapor başlığı, grup, detay...) <see cref="XtraReport.Bands"/>'a ekler.
/// Renkler ve yazı tipleri arayüzdeki <see cref="Tema"/>'dan alınır; böylece rapor uygulamayla aynı görünür.
/// </summary>
public abstract class RaporTabani : XtraReport
{
    /// <summary>Sayfanın yazdırılabilir genişliği (A4 = 827, iki yan kenar boşluğu 40'ar; yüzde bir inç).</summary>
    protected const float IcerikGenisligi = 747f;

    protected static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    protected RaporTabani(string baslik, DateTime? raporTarihi = null)
    {
        DisplayName = baslik;
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Landscape = false;
        Margins = new Margins(40, 40, 40, 40);
        Font = Yazi(9f);
        RaporTarihi = raporTarihi ?? DateTime.Today;

        Bands.AddRange(
        [
            new TopMarginBand { HeightF = 40 },
            UstBilgiOlustur(baslik),
            AltBilgiOlustur(),
            new BottomMarginBand { HeightF = 40 }
        ]);

        // Başlık ve yazar bilgisi PDF'in özelliklerine yazılır; dosya yöneticisinde okunur görünür.
        ExportOptions.Pdf.DocumentOptions.Title = $"Akıllı Kiler – {baslik}";
        ExportOptions.Pdf.DocumentOptions.Author = "Akıllı Kiler";
    }

    public DateTime RaporTarihi { get; }

    public string RaporTarihiMetni => RaporTarihi.ToString("dd.MM.yyyy", Turkce);

    // ------------------------------------------------------------------ Ortak bantlar

    private PageHeaderBand UstBilgiOlustur(string baslik)
    {
        var bant = new PageHeaderBand { HeightF = 84 };
        bant.Controls.AddRange(
        [
            Etiket("Akıllı Kiler", 0, 0, 300, 22, Baslik(11f, FontStyle.Bold), Tema.Kiremit),
            Etiket($"Rapor tarihi: {RaporTarihiMetni}", 447, 0, 300, 22, Yazi(9f), Tema.IkincilMetin, TextAlignment.MiddleRight),
            Etiket(baslik, 0, 24, IcerikGenisligi, 40, Baslik(22f, FontStyle.Bold), Tema.AnaMetin),
            new XRLine { BoundsF = new RectangleF(0, 68, IcerikGenisligi, 4), ForeColor = Tema.Kiremit, LineWidth = 2 }
        ]);
        return bant;
    }

    private static PageFooterBand AltBilgiOlustur()
    {
        var bant = new PageFooterBand { HeightF = 30 };
        var sayfaNo = new XRPageInfo
        {
            BoundsF = new RectangleF(447, 6, 300, 20),
            PageInfo = PageInfo.NumberOfTotal,
            Format = "Sayfa {0} / {1}",
            Font = Yazi(9f),
            ForeColor = Tema.IkincilMetin,
            TextAlignment = TextAlignment.MiddleRight
        };
        bant.Controls.AddRange(
        [
            new XRLine { BoundsF = new RectangleF(0, 2, IcerikGenisligi, 2), ForeColor = Tema.KartKenari, LineWidth = 1 },
            Etiket("Akıllı Kiler · Ev kileri ve tarif yönetimi", 0, 6, 400, 20, Yazi(8.5f), Tema.IkincilMetin),
            sayfaNo
        ]);
        return bant;
    }

    // ------------------------------------------------------------------ Gövde için yardımcılar

    protected static Font Yazi(float punto, FontStyle stil = FontStyle.Regular) => new(Tema.YaziTipi, punto, stil);

    /// <summary>Başlıklarda kullanılan serif yazı tipi (uygulamadaki gibi).</summary>
    protected static Font Baslik(float punto, FontStyle stil = FontStyle.Regular) => new(Tema.BaslikYaziTipi, punto, stil);

    protected static XRLabel Etiket(
        string metin, float x, float y, float genislik, float yukseklik, Font yaziTipi, Color renk,
        TextAlignment hiza = TextAlignment.MiddleLeft) =>
        new()
        {
            Text = metin,
            BoundsF = new RectangleF(x, y, genislik, yukseklik),
            Font = yaziTipi,
            ForeColor = renk,
            TextAlignment = hiza,
            Padding = new PaddingInfo(2, 2, 0, 0),
            WordWrap = true
        };

    /// <summary>Alanı veri kaynağındaki bir özelliğe bağlayan etiket (detay bantlarında kullanılır).</summary>
    protected static XRLabel BagliEtiket(
        string alan, float x, float y, float genislik, float yukseklik, Font yaziTipi, Color renk,
        TextAlignment hiza = TextAlignment.MiddleLeft)
    {
        var etiket = Etiket(string.Empty, x, y, genislik, yukseklik, yaziTipi, renk, hiza);
        etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{alan}]"));
        return etiket;
    }

    /// <summary>Zemin rengi olan kutu; içine konan etiketlerin konumu kutuya göredir.</summary>
    protected static XRPanel Kutu(float x, float y, float genislik, float yukseklik, Color zemin, params XRControl[] icerik)
    {
        var kutu = new XRPanel { BoundsF = new RectangleF(x, y, genislik, yukseklik), BackColor = zemin, Borders = BorderSide.None };
        kutu.Controls.AddRange(icerik);
        return kutu;
    }

    /// <summary>
    /// Raporun ilk sayfasında, sayfa üst bilgisinin hemen altında bir kez yazdırılan bölüm.
    /// (DevExpress'te "rapor başlığı" bandı sayfa üst bilgisinin ÜSTÜNE basıldığı için, ortak üst bilginin
    /// altında kalması gereken içerik, hep aynı değeri taşıyan bir alana göre gruplanan bir grup başlığına konur.)
    /// </summary>
    protected static GroupHeaderBand IlkSayfaBolumu(string sabitAlan, float yukseklik, int seviye = 1)
    {
        var bant = new GroupHeaderBand { HeightF = yukseklik, Level = seviye, GroupUnion = GroupUnion.WithFirstDetail };
        bant.GroupFields.Add(new GroupField(sabitAlan, XRColumnSortOrder.None));
        return bant;
    }

    /// <summary>
    /// Etiketi uygulamadaki durum rozeti gibi (açık zemin, renkli yazı, ortalı) çizer. Renkler veri
    /// satırındaki <c>Zemin</c> ve <c>Yazi</c> özelliklerinden okunur.
    /// </summary>
    protected static void RozetBagla(XRLabel etiket)
    {
        etiket.TextAlignment = TextAlignment.MiddleCenter;
        etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "BackColor", "[Zemin]"));
        etiket.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "ForeColor", "[Yazi]"));
    }

    /// <summary>Tablo sütun başlıkları satırı: soluk zeminli, kalın küçük yazı.</summary>
    protected static XRLabel[] SutunBasliklari(float y, float yukseklik, params (string Metin, float X, float Genislik, TextAlignment Hiza)[] sutunlar) =>
        sutunlar.Select(s =>
        {
            var etiket = Etiket(s.Metin, s.X, y, s.Genislik, yukseklik, Yazi(8.5f, FontStyle.Bold), Tema.IkincilMetin, s.Hiza);
            etiket.BackColor = Tema.KenarCubugu;
            return etiket;
        }).ToArray();

    /// <summary>Satırın altına ince ayırıcı çizgi.</summary>
    protected static XRLine SatirCizgisi(float y) =>
        new() { BoundsF = new RectangleF(0, y, IcerikGenisligi, 1), ForeColor = Tema.KartKenari, LineWidth = 1 };

    protected static string TarihYaz(DateOnly? tarih) =>
        tarih is { } t ? t.ToString("dd.MM.yyyy", Turkce) : "–";
}
