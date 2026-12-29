using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Yardimcilar;

namespace AkilliKiler.UI.Formlar;

/// <summary>
/// Alışveriş listesine elle malzeme ekleme penceresi.
/// </summary>
public partial class AlisverisKalemiFormu : DialogTabani
{
    private readonly Func<int, decimal, Task>? _kaydet;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public AlisverisKalemiFormu()
    {
        InitializeComponent();
    }

    /// <param name="kaydet">Seçilen malzemenin Id'si ve miktarla listeye ekleme işlemi.</param>
    public AlisverisKalemiFormu(IReadOnlyList<MalzemeOzeti> malzemeler, Func<int, decimal, Task> kaydet) : this()
    {
        _kaydet = kaydet;
        lkpMalzeme.Properties.DataSource = malzemeler;
    }

    private MalzemeOzeti? SeciliMalzeme =>
        lkpMalzeme.GetSelectedDataRow() as MalzemeOzeti;

    private void LkpMalzeme_EditValueChanged(object? sender, EventArgs e) =>
        lblBirim.Text = SeciliMalzeme?.Birim.Kisaltma() ?? string.Empty;

    private async void BtnTamam_Click(object sender, EventArgs e)
    {
        if (_kaydet is null)
            return;

        if (SeciliMalzeme is not { } malzeme)
        {
            Mesaj.Uyari(this, "Lütfen listeye eklenecek malzemeyi seçin.");
            lkpMalzeme.Focus();
            return;
        }

        var miktar = spnMiktar.Value;
        await KaydetVeKapatAsync(() => _kaydet(malzeme.Id, miktar));
    }
}
