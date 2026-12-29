using AkilliKiler.Business;
using AkilliKiler.Entities;
using AkilliKiler.UI.Yardimcilar;

namespace AkilliKiler.UI.Formlar;

/// <summary>
/// Kategorileri ekleme, yeniden adlandırma ve silme penceresi.
/// </summary>
public partial class KategorilerFormu : DialogTabani
{
    private readonly KategoriServisi? _servis;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public KategorilerFormu()
    {
        InitializeComponent();
    }

    public KategorilerFormu(KategoriServisi servis) : this()
    {
        _servis = servis;
    }

    private Kategori? SeciliKategori => lstKategoriler.SelectedItem as Kategori;

    private async void KategorilerFormu_Shown(object? sender, EventArgs e) =>
        await CalistirAsync(() => YukleAsync(null));

    private async Task YukleAsync(int? seciliId)
    {
        if (_servis is null)
            return;

        var kategoriler = await _servis.TumunuGetirAsync();
        lstKategoriler.DataSource = kategoriler;

        var secilecek = kategoriler.FindIndex(k => k.Id == seciliId);
        lstKategoriler.SelectedIndex = secilecek;
        ButonlariGuncelle();
    }

    private void ButonlariGuncelle()
    {
        btnYenidenAdlandir.Enabled = SeciliKategori is not null;
        btnSil.Enabled = SeciliKategori is not null;
    }

    private void LstKategoriler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (SeciliKategori is { } kategori)
            txtAd.Text = kategori.Ad;
        ButonlariGuncelle();
    }

    private async void BtnEkle_Click(object sender, EventArgs e)
    {
        if (_servis is null)
            return;

        await CalistirAsync(async () =>
        {
            var yeni = await _servis.EkleAsync(txtAd.Text);
            await YukleAsync(yeni.Id);
        });
    }

    private async void BtnYenidenAdlandir_Click(object sender, EventArgs e)
    {
        if (_servis is null || SeciliKategori is not { } kategori)
            return;

        await CalistirAsync(async () =>
        {
            await _servis.GuncelleAsync(kategori.Id, txtAd.Text);
            await YukleAsync(kategori.Id);
        });
    }

    private async void BtnSil_Click(object sender, EventArgs e)
    {
        if (_servis is null || SeciliKategori is not { } kategori)
            return;

        if (!Mesaj.Onayla(this, $"'{kategori.Ad}' kategorisi silinsin mi?"))
            return;

        await CalistirAsync(async () =>
        {
            await _servis.SilAsync(kategori.Id);
            txtAd.Text = string.Empty;
            await YukleAsync(null);
        });
    }
}
