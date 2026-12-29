using AkilliKiler.Business.Modeller;
using AkilliKiler.UI.Formlar;
using AkilliKiler.UI.Kontroller;
using AkilliKiler.UI.Raporlar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.Data.Filtering;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKiler.UI.Paneller;

/// <summary>
/// Alışveriş listesi sayfası: tariflerden ya da elle eklenen kalemler, alındı işaretleme ve temizleme.
/// </summary>
public partial class AlisverisPaneli : PanelTabani
{
    private OzetKarti? _seciliKart;

    public AlisverisPaneli()
    {
        InitializeComponent();

        Tema.Dugme(btnEkle, Ikon.Ekle, birincil: true);
        Tema.Dugme(btnAlindi, Ikon.Onay);
        Tema.Dugme(btnSil, Ikon.Sil);
        Tema.Dugme(btnAlinanlariTemizle, Ikon.Temizle);
        Tema.IkonDugme(btnYenile, Ikon.Yenile, "Listeyi yenile");
        Tema.Dugme(btnYazdir, Ikon.Yazdir);
        RaporYardimcisi.DugmeyiHazirla(btnYazdir, (_, _) => ListeRaporuAc(pdfOlarakKaydet: false), (_, _) => ListeRaporuAc(pdfOlarakKaydet: true));
        btnAlindi.Appearance.Options.UseFont = false;
        Tema.Tablo(gridViewKalemler,
            "Liste boş.\nTarifler sayfasındaki \"Eksikleri listeye ekle\" düğmesiyle ya da yapay zeka önerisiyle eksik malzemeleri ekleyebilirsiniz.");
        gridViewKalemler.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;

        ButonlariGuncelle();
    }

    private AlisverisKalemiOzeti? SeciliKalem => gridViewKalemler.GetFocusedRow() as AlisverisKalemiOzeti;

    protected override async Task VerileriYukleAsync()
    {
        var seciliId = SeciliKalem?.Id;
        var kalemler = await Servisler.Alisveris.TumunuGetirAsync();

        gridKalemler.DataSource = kalemler;
        if (seciliId is int id)
            GridYardimcisi.Odaklan<AlisverisKalemiOzeti>(gridViewKalemler, k => k.Id == id);

        var alinacak = kalemler.Count(k => !k.AlindiMi);
        kartToplam.Deger = kalemler.Count.ToString();
        kartAlinacak.Deger = alinacak.ToString();
        kartAlindi.Deger = (kalemler.Count - alinacak).ToString();

        // Başlığın altındaki tek satırlık özet.
        sayfaBasligi.Aciklama = kalemler.Count == 0
            ? "Liste boş"
            : $"{kalemler.Count} ürün · {alinacak} tanesi alınacak · {kalemler.Count - alinacak} tanesi alındı";

        ButonlariGuncelle();
    }

    private void ButonlariGuncelle()
    {
        var kalem = SeciliKalem;
        btnAlindi.Enabled = kalem is not null;
        btnSil.Enabled = kalem is not null;
        btnAlindi.Text = kalem is { AlindiMi: true } ? "Alınmadı olarak işaretle" : "Alındı olarak işaretle";
        panelUst.PerformLayout();
    }

    /// <summary>Karta tıklanınca liste süzülür; aynı karta tekrar tıklamak süzgeci kaldırır.</summary>
    private void Kart_Click(object? sender, EventArgs e)
    {
        if (sender is not OzetKarti kart)
            return;

        _seciliKart = kart == _seciliKart || kart == kartToplam ? null : kart;
        foreach (var k in new[] { kartToplam, kartAlinacak, kartAlindi })
            k.Secili = k == _seciliKart;

        gridViewKalemler.ActiveFilterCriteria =
            _seciliKart == kartAlinacak ? new BinaryOperator(nameof(AlisverisKalemiOzeti.AlindiMi), false)
            : _seciliKart == kartAlindi ? new BinaryOperator(nameof(AlisverisKalemiOzeti.AlindiMi), true)
            : null;

        ButonlariGuncelle();
    }

    private void GridViewKalemler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) =>
        ButonlariGuncelle();

    private void GridViewKalemler_DoubleClick(object sender, EventArgs e) =>
        BtnAlindi_Click(sender, e);

    private async void BtnEkle_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            var malzemeler = await Servisler.Malzeme.TumunuGetirAsync();
            if (malzemeler.Count == 0)
            {
                Mesaj.Bilgi(FindForm(), "Listeye eklemeden önce Kiler sayfasından malzeme ekleyin.");
                return;
            }

            using var form = new AlisverisKalemiFormu(malzemeler, Servisler.Alisveris.EkleAsync);
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                await VerileriYukleAsync();
        });

    private async void BtnAlindi_Click(object? sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            if (SeciliKalem is not { } kalem)
                return;

            await Servisler.Alisveris.AlindiOlarakIsaretleAsync(kalem.Id, !kalem.AlindiMi);
            await VerileriYukleAsync();
        });

    private async void BtnSil_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            if (SeciliKalem is not { } kalem)
                return;

            if (!Mesaj.Onayla(FindForm(), $"'{kalem.MalzemeAdi}' ({kalem.MiktarYazisi}) listeden silinsin mi?"))
                return;

            await Servisler.Alisveris.SilAsync(kalem.Id);
            await VerileriYukleAsync();
        });

    private async void BtnAlinanlariTemizle_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            if (!Mesaj.Onayla(FindForm(), "Alındı olarak işaretlenen tüm kalemler listeden silinsin mi?"))
                return;

            var silinen = await Servisler.Alisveris.AlinanlariTemizleAsync();
            await VerileriYukleAsync();
            if (silinen == 0)
                Mesaj.Bilgi(FindForm(), "Listede alındı olarak işaretlenmiş kalem yok.");
            else
                Tema.Bildirim(FindForm(), "Alışveriş listesi", $"{silinen} alınan kalem listeden temizlendi.");
        });

    /// <summary>Alınacak kalemlerin listesini önizler ya da doğrudan PDF olarak kaydeder.</summary>
    private async void ListeRaporuAc(bool pdfOlarakKaydet) =>
        await GuvenliAsync(async () =>
        {
            var kalemler = await Servisler.Alisveris.TumunuGetirAsync();
            if (kalemler.All(k => k.AlindiMi))
            {
                Mesaj.Bilgi(FindForm(), "Yazdırılacak kalem yok: alışveriş listesinde alınacak ürün bulunmuyor.");
                return;
            }

            using var rapor = new AlisverisListesiRaporu(kalemler);
            if (pdfOlarakKaydet)
                RaporYardimcisi.PdfKaydet(FindForm(), rapor, RaporYardimcisi.VarsayilanDosyaAdi("Alisveris_Listesi"));
            else
                RaporYardimcisi.Onizle(FindForm(), rapor);
        });

    private async void BtnYenile_Click(object sender, EventArgs e) =>
        await YenileAsync();

    /// <summary>Alınan kalemler soluk ve üstü çizili gösterilir.</summary>
    private void GridViewKalemler_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridViewKalemler.GetRow(e.RowHandle) is not AlisverisKalemiOzeti { AlindiMi: true })
            return;

        e.Appearance.ForeColor = Tema.Gri;
        e.Appearance.FontStyleDelta = FontStyle.Strikeout;
    }

    private void GridViewKalemler_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column != colDurum || gridViewKalemler.GetRow(e.RowHandle) is not AlisverisKalemiOzeti kalem)
            return;

        Tema.RozetCiz(e, kalem.DurumMetni, kalem.AlindiMi ? Vurgu.Basari : Vurgu.Uyari);
    }
}
