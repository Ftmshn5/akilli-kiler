using System.ComponentModel;
using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.Entities.Istisnalar;
using DevExpress.XtraGrid.Views.Base;

namespace AkilliKiler.UI.Formlar;

/// <summary>Tarif penceresindeki malzeme tablosunun bir satırı.</summary>
public class TarifSatiri
{
    public int MalzemeId { get; set; }
    public decimal Miktar { get; set; }
}

/// <summary>
/// Yeni tarif ekleme ya da mevcut tarifi (bilgileri ve malzeme listesiyle) düzenleme penceresi.
/// </summary>
public partial class TarifDuzenleFormu : DialogTabani
{
    private readonly BindingList<TarifSatiri> _satirlar = new();
    private readonly Dictionary<int, MalzemeOzeti> _malzemeler = new();
    private readonly Func<Tarif, Task>? _kaydet;
    private readonly int _tarifId;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public TarifDuzenleFormu()
    {
        InitializeComponent();
        gridSatirlar.DataSource = _satirlar;
    }

    /// <param name="mevcut">Düzenlenecek tarif (malzemeleriyle); yeni tarif için null.</param>
    public TarifDuzenleFormu(IReadOnlyList<MalzemeOzeti> malzemeler, Tarif? mevcut, Func<Tarif, Task> kaydet) : this()
    {
        _kaydet = kaydet;
        repoMalzeme.DataSource = malzemeler;
        foreach (var malzeme in malzemeler)
            _malzemeler[malzeme.Id] = malzeme;

        if (mevcut is null)
        {
            Text = "Yeni tarif";
            spnSure.Value = 30;
            spnPorsiyon.Value = 2;
            return;
        }

        Text = "Tarifi düzenle";
        _tarifId = mevcut.Id;
        txtAd.Text = mevcut.Ad;
        memoAciklama.Text = mevcut.Aciklama;
        spnSure.Value = mevcut.HazirlamaSuresiDk;
        spnPorsiyon.Value = mevcut.Porsiyon;
        foreach (var satir in mevcut.Malzemeler.OrderBy(m => m.Malzeme.Ad))
            _satirlar.Add(new TarifSatiri { MalzemeId = satir.MalzemeId, Miktar = satir.Miktar });
    }

    /// <summary>Birim sütunu, satırda seçili malzemenin biriminden doldurulur.</summary>
    private void GridViewSatirlar_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
    {
        if (e.Column == colSatirBirim && e.IsGetData && e.Row is TarifSatiri satir)
            e.Value = _malzemeler.TryGetValue(satir.MalzemeId, out var malzeme) ? malzeme.Birim.Kisaltma() : string.Empty;
    }

    private void BtnSatirSil_Click(object sender, EventArgs e)
    {
        if (gridViewSatirlar.GetFocusedRow() is TarifSatiri satir)
            _satirlar.Remove(satir);
    }

    private async void BtnTamam_Click(object sender, EventArgs e)
    {
        if (_kaydet is null)
            return;

        // Düzenlenmekte olan hücredeki değer de listeye yazılsın.
        gridViewSatirlar.CloseEditor();
        gridViewSatirlar.UpdateCurrentRow();

        await KaydetVeKapatAsync(() => _kaydet(TarifOlustur()));
    }

    private Tarif TarifOlustur()
    {
        if (_satirlar.Any(s => s.MalzemeId == 0))
            throw new DogrulamaException("Malzemeler", "Malzemesi seçilmemiş satırlar var. Malzeme seçin ya da satırı silin.");

        var miktarsiz = _satirlar.FirstOrDefault(s => s.Miktar <= 0);
        if (miktarsiz is not null)
            throw new DogrulamaException("Miktar",
                $"'{_malzemeler[miktarsiz.MalzemeId].Ad}' için miktar sıfırdan büyük olmalıdır.");

        var tarif = new Tarif
        {
            Id = _tarifId,
            Ad = txtAd.Text,
            Aciklama = string.IsNullOrWhiteSpace(memoAciklama.Text) ? null : memoAciklama.Text.Trim(),
            HazirlamaSuresiDk = (int)spnSure.Value,
            Porsiyon = (int)spnPorsiyon.Value
        };
        foreach (var satir in _satirlar)
            tarif.Malzemeler.Add(new TarifMalzeme { MalzemeId = satir.MalzemeId, Miktar = satir.Miktar });

        return tarif;
    }
}
