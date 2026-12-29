using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using AkilliKiler.UI.Yardimcilar;

namespace AkilliKiler.UI.Kontroller;

/// <summary>
/// Yan yana dizilmiş, tek seçimli filtre çipleri (ör. "Tümü", "Süt Ürünleri", ...).
/// Seçili çip koyu zeminli, diğerleri beyaz zemin + ince kenarlıdır. Genişliği içeriğe göre ayarlanır.
/// </summary>
[ToolboxItem(true)]
public class CipGrubu : Control
{
    private const int Yukseklik = 32;
    private const int YatayIcBosluk = 14;
    private const int Aralik = 8;

    private readonly List<(string Metin, object? Deger)> _cipler = new();
    private readonly List<Rectangle> _alanlar = new();
    private int _secili;
    private int _uzerindeki = -1;

    public CipGrubu()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(400, Yukseklik + 4);
    }

    /// <summary>Seçili çip değişince (tıklama ile ya da koddan) tetiklenir.</summary>
    public event EventHandler? SecimDegisti;

    /// <summary>Seçili çipin değeri ("Tümü" için null).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object? SeciliDeger => _secili < _cipler.Count ? _cipler[_secili].Deger : null;

    /// <summary>Çipleri baştan kurar. Önceki seçili değer listede hâlâ varsa seçili kalır.</summary>
    public void Doldur(IEnumerable<(string Metin, object? Deger)> cipler)
    {
        var onceki = SeciliDeger;
        _cipler.Clear();
        _cipler.AddRange(cipler);
        var bulunan = _cipler.FindIndex(c => Equals(c.Deger, onceki));
        _secili = bulunan >= 0 ? bulunan : 0;
        BoyutuAyarla();
        Invalidate();
    }

    /// <summary>İlk çipi ("Tümü") seçer.</summary>
    public void IlkiniSec() => Sec(0);

    private void Sec(int indeks)
    {
        if (indeks < 0 || indeks >= _cipler.Count)
            return;
        var degisti = indeks != _secili;
        _secili = indeks;
        Invalidate();
        if (degisti)
            SecimDegisti?.Invoke(this, EventArgs.Empty);
    }

    private void BoyutuAyarla()
    {
        _alanlar.Clear();
        var olcek = DeviceDpi / 96f;
        int O(float d) => (int)Math.Round(d * olcek);

        using var g = CreateGraphics();
        using var yazi = new Font(Tema.YaziTipi, 9F);
        var x = 0;
        foreach (var (metin, _) in _cipler)
        {
            var genislik = (int)Math.Ceiling(g.MeasureString(metin, yazi).Width) + 2 * O(YatayIcBosluk);
            _alanlar.Add(new Rectangle(x, O(2), genislik, O(Yukseklik)));
            x += genislik + O(Aralik);
        }
        Width = Math.Max(O(10), x - O(Aralik) + 2);
        Height = O(Yukseklik) + O(4);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        BoyutuAyarla();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        var indeks = _alanlar.FindIndex(a => a.Contains(e.Location));
        if (indeks != _uzerindeki)
        {
            _uzerindeki = indeks;
            Cursor = indeks >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _uzerindeki = -1;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            Sec(_alanlar.FindIndex(a => a.Contains(e.Location)));
        base.OnMouseClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        using var yazi = new Font(Tema.YaziTipi, 9F);
        var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        for (var i = 0; i < _cipler.Count && i < _alanlar.Count; i++)
        {
            var alan = _alanlar[i];
            var secili = i == _secili;
            var zemin = secili ? Tema.AnaMetin : i == _uzerindeki ? Tema.KenarCubugu : Tema.KartZemini;
            using var yol = Tema.YuvarlakDikdortgen(Rectangle.Inflate(alan, 0, -1), alan.Height / 2);
            using (var firca = new SolidBrush(zemin))
                g.FillPath(firca, yol);
            if (!secili)
            {
                using var kalem = new Pen(Tema.KartKenari);
                g.DrawPath(kalem, yol);
            }
            using var yaziFircasi = new SolidBrush(secili ? Tema.KartZemini : Tema.AnaMetin);
            g.DrawString(_cipler[i].Metin, yazi, yaziFircasi, alan, bicim);
        }
    }
}
