using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKiler.UI.Kontroller;

/// <summary>
/// Kiler sayfasının altındaki yapay zeka kartı: SKT'si en yakın ürünü hatırlatır ve
/// "Tarif öner" düğmesiyle "Ne pişirsem?" ekranını açar.
/// </summary>
[ToolboxItem(true)]
public class YapayZekaKarti : PanelControl
{
    private readonly SimpleButton? _dugme;
    private string _baslik = "Ne pişirsem?";
    private string _aciklama = string.Empty;

    public YapayZekaKarti()
    {
        BorderStyle = BorderStyles.NoBorder;
        Size = new Size(1100, 84);
        Padding = new Padding(16, 8, 16, 12);
        SetStyle(ControlStyles.ResizeRedraw, true);

        _dugme = new SimpleButton
        {
            Text = "Tarif öner",
            Anchor = AnchorStyles.Right,
            Size = new Size(130, 34)
        };
        Tema.Dugme(_dugme, Ikon.YapayZeka, birincil: true);
        _dugme.Click += (_, _) => TarifOnerTiklandi?.Invoke(this, EventArgs.Empty);
        Controls.Add(_dugme);
    }

    /// <summary>"Tarif öner" düğmesine tıklanınca tetiklenir.</summary>
    public event EventHandler? TarifOnerTiklandi;

    [Category("Kart"), DefaultValue("Ne pişirsem?")]
    public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }

    [Category("Kart"), DefaultValue("")]
    public string Aciklama { get => _aciklama; set { _aciklama = value; Invalidate(); } }

    private Rectangle KartAlani => new(
        Padding.Left, Padding.Top,
        Math.Max(0, Width - Padding.Horizontal), Math.Max(0, Height - Padding.Vertical));

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        // Temel sınıfın kurucusu da yerleşim çağırır; o anda düğme henüz oluşturulmamıştır.
        if (_dugme is null)
            return;

        var olcek = DeviceDpi / 96f;
        var kart = KartAlani;
        _dugme.Size = new Size((int)(130 * olcek), (int)(34 * olcek));
        _dugme.Location = new Point(kart.Right - _dugme.Width - (int)(16 * olcek), kart.Y + (kart.Height - _dugme.Height) / 2);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        var olcek = DeviceDpi / 96f;
        int O(float d) => (int)Math.Round(d * olcek);

        var kart = KartAlani;
        if (kart.Width <= 0 || kart.Height <= 0)
            return;

        using (var yol = Tema.YuvarlakDikdortgen(kart, O(12)))
        {
            using var firca = new SolidBrush(Tema.KartZemini);
            g.FillPath(firca, yol);
            using var kalem = new Pen(Tema.KartKenari);
            g.DrawPath(kalem, yol);
        }

        var cap = O(42);
        var daire = new Rectangle(kart.X + O(16), kart.Y + (kart.Height - cap) / 2, cap, cap);
        using (var firca = new SolidBrush(Tema.BalAcik))
            g.FillEllipse(firca, daire);
        var ikonBoyutu = O(22);
        if (Tema.OnbellekliIkon(Ikon.YapayZeka, Tema.Bal, ikonBoyutu) is { } ikon)
            g.DrawImage(ikon, daire.X + (cap - ikonBoyutu) / 2, daire.Y + (cap - ikonBoyutu) / 2, ikonBoyutu, ikonBoyutu);

        var x = daire.Right + O(14);
        var genislik = Math.Max(0, (_dugme?.Left ?? kart.Right) - O(16) - x);
        var tekSatir = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        using var baslikYazisi = new Font(Tema.KalinYaziTipi, 10.5F);
        using var aciklamaYazisi = new Font(Tema.YaziTipi, 9F);
        var baslikY = g.MeasureString(_baslik, baslikYazisi).Height;
        var aciklamaY = string.IsNullOrEmpty(_aciklama) ? 0 : g.MeasureString(_aciklama, aciklamaYazisi).Height;
        var ust = kart.Y + (kart.Height - baslikY - aciklamaY) / 2;

        using (var firca = new SolidBrush(Tema.AnaMetin))
            g.DrawString(_baslik, baslikYazisi, firca, new RectangleF(x, ust, genislik, baslikY), tekSatir);
        if (aciklamaY > 0)
        {
            using var firca = new SolidBrush(Tema.IkincilMetin);
            g.DrawString(_aciklama, aciklamaYazisi, firca, new RectangleF(x, ust + baslikY, genislik, aciklamaY), tekSatir);
        }
    }
}
