using AkilliKiler.Business;
using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraGrid.Views.Base;

namespace AkilliKiler.UI.Formlar;

/// <summary>
/// Bir malzemenin stok partileri (önce SKT'si en yakın olan tüketilir); bozulan partiyi atığa ayırma.
/// </summary>
public partial class PartilerFormu : DialogTabani
{
    private readonly MalzemeOzeti? _malzeme;
    private readonly StokServisi? _stok;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public PartilerFormu()
    {
        InitializeComponent();
        Tema.Tablo(gridViewPartiler, "Bu malzemenin stokta partisi yok.");
        Tema.Dugme(btnAtigaAyir, Ikon.Atik);
        btnAtigaAyir.Enabled = false;
    }

    public PartilerFormu(MalzemeOzeti malzeme, StokServisi stok) : this()
    {
        _malzeme = malzeme;
        _stok = stok;
        Text = $"{malzeme.Ad} – stok partileri";
    }

    /// <summary>Pencere açıkken stok değiştiyse true (kiler yenilenmeli).</summary>
    public bool StokDegisti { get; private set; }

    private PartiOzeti? SeciliParti => gridViewPartiler.GetFocusedRow() as PartiOzeti;

    private async void PartilerFormu_Shown(object? sender, EventArgs e) =>
        await CalistirAsync(YukleAsync);

    private async Task YukleAsync()
    {
        if (_malzeme is null || _stok is null)
            return;

        gridPartiler.DataSource = await _stok.PartileriGetirAsync(_malzeme.Id);
        btnAtigaAyir.Enabled = SeciliParti is not null;
    }

    private void GridViewPartiler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) =>
        btnAtigaAyir.Enabled = SeciliParti is not null;

    private async void BtnAtigaAyir_Click(object sender, EventArgs e)
    {
        if (_stok is null || SeciliParti is not { } parti)
            return;

        if (!Mesaj.Onayla(this, $"Bu partideki {parti.MiktarYazisi} atık olarak kaydedilip stoktan çıkarılacak.\n\nDevam edilsin mi?"))
            return;

        if (await CalistirAsync(async () =>
            {
                await _stok.AtigaAyirAsync(parti.Id);
                await YukleAsync();
            }))
            StokDegisti = true;
    }

    private void GridViewPartiler_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column != colDurum || gridViewPartiler.GetRow(e.RowHandle) is not PartiOzeti parti)
            return;

        var vurgu = parti.KalanGun switch
        {
            null => Vurgu.Notr,
            < 0 => Vurgu.Tehlike,
            <= BozulabilirMalzeme.YaklasmaGunSayisi => Vurgu.Uyari,
            _ => Vurgu.Basari
        };
        Tema.RozetCiz(e, parti.SktDurumu, vurgu);
    }
}
