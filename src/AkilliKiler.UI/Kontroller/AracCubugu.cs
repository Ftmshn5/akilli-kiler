using System.ComponentModel;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKiler.UI.Kontroller;

/// <summary>
/// Düğmeleri sekme sırasına göre soldan sağa, metinlerine yetecek genişlikte dizer.
/// Yalnızca sağa sabitlenmiş (Anchor = Right) düğmeler sağ kenara yerleşir.
/// <see cref="AracAyirici"/> düğme grupları arasına boşluk ve ince bir çizgi koyar.
/// </summary>
[ToolboxItem(true)]
public class AracCubugu : PanelControl
{
    private const int Kenar = 16;
    private const int Bosluk = 6;
    private const int DugmeYuksekligi = 34;
    private const int EnKucukGenislik = 80;
    private bool _diziliyor;

    public AracCubugu()
    {
        BorderStyle = BorderStyles.NoBorder;
        Size = new Size(1100, 52);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (_diziliyor)
            return;

        _diziliyor = true;
        try
        {
            Diz();
        }
        finally
        {
            _diziliyor = false;
        }
    }

    private void Diz()
    {
        var olcek = DeviceDpi / 96f;
        int O(float deger) => (int)Math.Round(deger * olcek);

        var ogeler = Controls.Cast<Control>().Where(c => c.Visible).OrderBy(c => c.TabIndex).ToList();
        var sagdakiler = ogeler.Where(c => (c.Anchor & AnchorStyles.Right) != 0 && (c.Anchor & AnchorStyles.Left) == 0).ToList();

        var x = O(Kenar);
        foreach (var oge in ogeler.Except(sagdakiler))
        {
            Yerlestir(oge, x);
            x += oge.Width + O(Bosluk);
        }

        x = Width - O(Kenar);
        foreach (var oge in Enumerable.Reverse(sagdakiler))
        {
            Boyutlandir(oge);
            x -= oge.Width;
            Yerlestir(oge, x);
            x -= O(Bosluk);
        }

        void Yerlestir(Control oge, int sol)
        {
            Boyutlandir(oge);
            oge.Location = new Point(sol, (Height - oge.Height) / 2);
        }

        void Boyutlandir(Control oge)
        {
            if (oge is AracAyirici)
            {
                oge.Size = new Size(O(AracAyirici.Genislik), O(DugmeYuksekligi - 8));
            }
            else if (oge is SimpleButton { Text.Length: 0 } ikonDugmesi)
            {
                ikonDugmesi.Size = new Size(O(DugmeYuksekligi + 4), O(DugmeYuksekligi));
            }
            else if (oge is SimpleButton dugme)
            {
                var genislik = dugme.CalcBestSize().Width + O(20);
                dugme.Size = new Size(Math.Max(genislik, O(EnKucukGenislik)), O(DugmeYuksekligi));
            }
        }
    }
}

/// <summary>Araç çubuğunda iki düğme grubunu ayıran ince dikey çizgi.</summary>
[ToolboxItem(true)]
public class AracAyirici : Control
{
    public const int Genislik = 21;

    public AracAyirici()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Size = new Size(Genislik, 26);
        TabStop = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        using var kalem = new Pen(Tema.Karistir(Tema.PencereRengi, Tema.MetinRengi, 0.18));
        var x = Width / 2;
        e.Graphics.DrawLine(kalem, x, 2, x, Height - 3);
    }
}
