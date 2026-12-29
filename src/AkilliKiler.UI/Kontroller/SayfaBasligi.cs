using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKiler.UI.Kontroller;

/// <summary>
/// Sayfanın en üstündeki başlık: serif (Georgia) büyük başlık ve altında tek satırlık özet.
/// İsteğe bağlı olarak solunda ikon gösterilir. Sağ tarafa arama kutusu, düğme gibi kontroller
/// yerleştirilebilir (Anchor = Right).
/// </summary>
[ToolboxItem(true)]
public class SayfaBasligi : PanelControl
{
    private string _baslik = "Başlık";
    private string _aciklama = string.Empty;
    private string _ikonAdi = string.Empty;

    public SayfaBasligi()
    {
        BorderStyle = BorderStyles.NoBorder;
        Size = new Size(1100, 76);
        SetStyle(ControlStyles.ResizeRedraw, true);
    }

    [Category("Başlık"), DefaultValue("Başlık")]
    public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }

    /// <summary>Başlığın altındaki tek satırlık açıklama ya da özet.</summary>
    [Category("Başlık"), DefaultValue("")]
    public string Aciklama { get => _aciklama; set { _aciklama = value; Invalidate(); } }

    /// <summary>Boşsa ikon çizilmez.</summary>
    [Category("Başlık"), DefaultValue("")]
    public string IkonAdi { get => _ikonAdi; set { _ikonAdi = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        var olcek = DeviceDpi / 96f;
        int O(float deger) => (int)Math.Round(deger * olcek);

        var x = O(20);
        if (!string.IsNullOrEmpty(_ikonAdi))
        {
            var kare = O(40);
            var ikonAlani = new Rectangle(x, (Height - kare) / 2, kare, kare);
            using (var yol = Tema.YuvarlakDikdortgen(ikonAlani, O(10)))
            using (var firca = new SolidBrush(Tema.Kiremit))
                g.FillPath(firca, yol);

            var ikonBoyutu = O(22);
            if (Tema.OnbellekliIkon(_ikonAdi, Tema.KartZemini, ikonBoyutu) is { } ikon)
                g.DrawImage(ikon, ikonAlani.X + (kare - ikonBoyutu) / 2, ikonAlani.Y + (kare - ikonBoyutu) / 2, ikonBoyutu, ikonBoyutu);
            x = ikonAlani.Right + O(14);
        }

        using var baslikYazisi = new Font(Tema.BaslikYaziTipi, 20F);
        using var aciklamaYazisi = new Font(Tema.YaziTipi, 9.75F);
        var baslikYuksekligi = g.MeasureString(_baslik, baslikYazisi).Height;
        var aciklamaYuksekligi = string.IsNullOrEmpty(_aciklama) ? 0 : g.MeasureString(_aciklama, aciklamaYazisi).Height;
        var ust = (Height - baslikYuksekligi - aciklamaYuksekligi) / 2 + O(2);

        // Sağdaki kontrollerin (arama, düğmeler) altına yazı taşmasın.
        var sagSinir = Controls.Cast<Control>().Where(c => c.Visible).Select(c => c.Left).DefaultIfEmpty(Width).Min() - O(12);
        var yazilabilir = new RectangleF(x, ust, Math.Max(0, sagSinir - x), baslikYuksekligi);
        var tekSatir = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

        using (var firca = new SolidBrush(Tema.AnaMetin))
            g.DrawString(_baslik, baslikYazisi, firca, yazilabilir, tekSatir);
        if (aciklamaYuksekligi > 0)
        {
            using var firca = new SolidBrush(Tema.IkincilMetin);
            g.DrawString(_aciklama, aciklamaYazisi, firca,
                new RectangleF(x + O(1), ust + baslikYuksekligi - O(2), yazilabilir.Width, aciklamaYuksekligi), tekSatir);
        }
    }
}
