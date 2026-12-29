using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.UI.Formlar;

/// <summary>Malzeme penceresinde girilen bilgiler.</summary>
public record MalzemeBilgisi(string Ad, int KategoriId, Birim Birim, decimal MinStok, bool BozulabilirMi);

/// <summary>
/// Yeni malzeme ekleme ya da mevcut malzemeyi düzenleme penceresi.
/// </summary>
public partial class MalzemeDuzenleFormu : DialogTabani
{
    private readonly Func<MalzemeBilgisi, Task>? _kaydet;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public MalzemeDuzenleFormu()
    {
        InitializeComponent();
    }

    /// <param name="mevcut">Düzenlenecek malzeme; yeni malzeme için null.</param>
    public MalzemeDuzenleFormu(IReadOnlyList<Kategori> kategoriler, MalzemeOzeti? mevcut, Func<MalzemeBilgisi, Task> kaydet) : this()
    {
        _kaydet = kaydet;
        lkpKategori.Properties.DataSource = kategoriler;
        cmbBirim.Properties.Items.AddEnum(typeof(Birim));

        if (mevcut is null)
        {
            Text = "Yeni malzeme";
            cmbBirim.EditValue = Birim.Adet;
            rdgTur.EditValue = true;
        }
        else
        {
            Text = "Malzemeyi düzenle";
            txtAd.Text = mevcut.Ad;
            lkpKategori.EditValue = mevcut.KategoriId;
            cmbBirim.EditValue = mevcut.Birim;
            spnMinStok.Value = mevcut.MinStok;
            rdgTur.EditValue = mevcut.BozulabilirMi;
            rdgTur.Enabled = false; // Tür sonradan değiştirilemez.
        }
    }

    private async void BtnTamam_Click(object sender, EventArgs e)
    {
        if (_kaydet is null)
            return;

        var bilgi = new MalzemeBilgisi(
            txtAd.Text,
            lkpKategori.EditValue is int kategoriId ? kategoriId : 0,
            cmbBirim.EditValue is Birim birim ? birim : Birim.Adet,
            spnMinStok.Value,
            rdgTur.EditValue is true);

        await KaydetVeKapatAsync(() => _kaydet(bilgi));
    }
}
