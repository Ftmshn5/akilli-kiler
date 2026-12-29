using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using AkilliKiler.UI.Yardimcilar;

namespace AkilliKiler.UI.Kontroller;

/// <summary>
/// Sayfanın üstündeki özet kartı: renkli ikon, büyük bir sayı ve kısa açıklama.
/// Tıklanabilir; seçiliyken çerçevesi vurgu rengiyle çizilir (liste süzgeci olarak kullanılır).
/// </summary>
[ToolboxItem(true)]
public class OzetKarti : Control
{
    private string _baslik = "Başlık";
    private string _deger = "0";
    private string _ikonAdi = Ikon.Kiler;
    private Vurgu _vurgu = Vurgu.Bilgi;
    private bool _secili;
    private bool _uzerinde;

    public OzetKarti()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Size = new Size(220, 76);
    }

    [Category("Kart"), DefaultValue("Başlık")]
    public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }

    [Category("Kart"), DefaultValue("0")]
    public string Deger { get => _deger; set { _deger = value; Invalidate(); } }

    [Category("Kart"), DefaultValue(Ikon.Kiler)]
    public string IkonAdi { get => _ikonAdi; set { _ikonAdi = value; Invalidate(); } }

    [Category("Kart"), DefaultValue(Vurgu.Bilgi)]
    public Vurgu Vurgu { get => _vurgu; set { _vurgu = value; Invalidate(); } }

    [Category("Kart"), DefaultValue(false)]
    public bool Secili { get => _secili; set { _secili = value; Invalidate(); } }

    protected override void OnMouseEnter(EventArgs e)
    {
        _uzerinde = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _uzerinde = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        var olcek = DeviceDpi / 96f;
        int O(float deger) => (int)Math.Round(deger * olcek);

        var pencere = Tema.PencereRengi;
        var metin = Tema.MetinRengi;
        var vurgu = Tema.DolguRengi(_vurgu);

        // Kart zemini ve çerçevesi
        var alan = new Rectangle(1, 1, Width - 3, Height - 3);
        using (var yol = Tema.YuvarlakDikdortgen(alan, O(12)))
        {
            var zemin = _secili ? Tema.Karistir(pencere, Tema.AcikRenk(_vurgu), 0.5) : pencere;
            using var firca = new SolidBrush(zemin);
            g.FillPath(firca, yol);

            var cerceve = _secili ? vurgu : _uzerinde ? Tema.Karistir(Tema.KartKenari, Tema.IkincilMetin, 0.35) : Tema.KartKenari;
            using var kalem = new Pen(cerceve, _secili ? O(2) : 1);
            g.DrawPath(kalem, yol);
        }

        // İkon dairesi
        var cap = O(42);
        var daire = new Rectangle(O(16), (Height - cap) / 2, cap, cap);
        using (var firca = new SolidBrush(Tema.AcikRenk(_vurgu)))
            g.FillEllipse(firca, daire);

        var ikonBoyutu = O(22);
        using (var ikon = Tema.IkonResmi(_ikonAdi, vurgu, new Size(ikonBoyutu, ikonBoyutu)))
        {
            if (ikon is not null)
                g.DrawImage(ikon, daire.X + (cap - ikonBoyutu) / 2, daire.Y + (cap - ikonBoyutu) / 2, ikonBoyutu, ikonBoyutu);
        }

        // Sayı ve açıklama
        var yaziX = daire.Right + O(14);
        var yaziGenisligi = Math.Max(0, Width - yaziX - O(10));
        using var degerYazisi = new Font(Tema.KalinYaziTipi, 17F);
        using var baslikYazisi = new Font(Tema.YaziTipi, 9F);
        var tekSatir = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

        var degerYuksekligi = (int)g.MeasureString(_deger, degerYazisi).Height;
        var baslikYuksekligi = (int)g.MeasureString(_baslik, baslikYazisi).Height;
        var ust = (Height - degerYuksekligi - baslikYuksekligi + O(2)) / 2;

        using (var firca = new SolidBrush(metin))
            g.DrawString(_deger, degerYazisi, firca, new RectangleF(yaziX, ust, yaziGenisligi, degerYuksekligi), tekSatir);
        using (var firca = new SolidBrush(Tema.SolukMetinRengi))
            g.DrawString(_baslik, baslikYazisi, firca,
                new RectangleF(yaziX, ust + degerYuksekligi - O(2), yaziGenisligi, baslikYuksekligi), tekSatir);
    }
}
