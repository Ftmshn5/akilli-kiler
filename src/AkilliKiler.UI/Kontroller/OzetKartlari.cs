using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKiler.UI.Kontroller;

/// <summary>
/// İçindeki özet kartlarını (sekme sırasına göre) yan yana, eşit genişlikte dizer.
/// </summary>
[ToolboxItem(true)]
public class OzetKartlari : PanelControl
{
    private const int Bosluk = 12;
    private const int YatayKenar = 16;
    private const int DikeyKenar = 6;

    public OzetKartlari()
    {
        BorderStyle = BorderStyles.NoBorder;
        Size = new Size(1100, 92);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);

        var kartlar = Controls.Cast<Control>().Where(c => c.Visible).OrderBy(c => c.TabIndex).ToList();
        if (kartlar.Count == 0)
            return;

        var olcek = DeviceDpi / 96f;
        var bosluk = (int)(Bosluk * olcek);
        var kenar = (int)(YatayKenar * olcek);
        var dikey = (int)(DikeyKenar * olcek);
        var genislik = (Width - 2 * kenar - bosluk * (kartlar.Count - 1)) / kartlar.Count;
        var yukseklik = Height - 2 * dikey;

        for (var i = 0; i < kartlar.Count; i++)
            kartlar[i].SetBounds(kenar + i * (genislik + bosluk), dikey, Math.Max(0, genislik), Math.Max(0, yukseklik));
    }
}
