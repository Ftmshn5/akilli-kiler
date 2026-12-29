using System.IO;
using AkilliKiler.Business;
using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Formlar;
using AkilliKiler.UI.Kontroller;
using AkilliKiler.UI.Raporlar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.Data.Filtering;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Tile;

namespace AkilliKiler.UI.Paneller;

/// <summary>
/// Tarifler sayfası: tarif listesi, seçili tarifin hazırlanışı ve malzemelerinin stok durumu.
/// </summary>
public partial class TarifPaneli : PanelTabani
{
    private bool _yukleniyor;
    private OzetKarti? _seciliKart;

    public TarifPaneli()
    {
        InitializeComponent();

        Tema.Dugme(btnYeniTarif, Ikon.Ekle, birincil: true);
        Tema.Dugme(btnDuzenle, Ikon.Duzenle);
        Tema.Dugme(btnSil, Ikon.Sil);
        Tema.Dugme(btnPisir, Ikon.Pisir);
        Tema.Dugme(btnEksikleriListeyeEkle, Ikon.Sepet);
        Tema.Dugme(btnYapayZeka, Ikon.YapayZeka);
        Tema.IkonDugme(btnYenile, Ikon.Yenile, "Listeyi yenile");
        Tema.Dugme(btnTarifKarti, Ikon.Tarif);
        RaporYardimcisi.DugmeyiHazirla(btnTarifKarti, (_, _) => TarifKartiAc(pdfOlarakKaydet: false), (_, _) => TarifKartiAc(pdfOlarakKaydet: true));
        btnPisir.Appearance.Options.UseFont = false;
        btnYapayZeka.Appearance.Options.UseFont = false;
        Tema.Kartlar(tarifKartlari, KartYuksekligi, "Henüz tarif yok. \"Yeni tarif\" ile ekleyebilir ya da yapay zekadan öneri alabilirsiniz.");
        Tema.Tablo(gridViewTarifMalzemeleri);
        tarifKartlari.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;

        DetayiGoster();
    }

    private TarifOzeti? SeciliTarif => tarifKartlari.GetFocusedRow() as TarifOzeti;

    protected override async Task VerileriYukleAsync()
    {
        var seciliId = SeciliTarif?.Id;

        // API anahtarı yoksa düğme kapalı olduğunu belli eder; tıklanınca nasıl açılacağı anlatılır.
        btnYapayZeka.Text = Servisler.Oneri.KullanilabilirMi ? "Ne pişirsem?" : "Ne pişirsem? (kapalı)";

        _yukleniyor = true;
        try
        {
            var tarifler = await Servisler.Tarif.OzetleriGetirAsync();
            KartlariGuncelle(tarifler);
            gridTarifler.DataSource = tarifler;
            if (seciliId is int id)
                GridYardimcisi.Odaklan<TarifOzeti>(tarifKartlari, t => t.Id == id);
            else
                tarifKartlari.MoveFirst();
        }
        finally
        {
            _yukleniyor = false;
        }

        DetayiGoster();
    }

    private void KartlariGuncelle(IReadOnlyCollection<TarifOzeti> tarifler)
    {
        kartToplam.Deger = tarifler.Count.ToString();
        kartPisirilebilir.Deger = tarifler.Count(t => t.PisirilebilirMi).ToString();
        kartEksik.Deger = tarifler.Count(t => !t.PisirilebilirMi).ToString();
        kartYapayZeka.Deger = tarifler.Count(t => t.Kaynak == TarifKaynagi.YapayZeka).ToString();

        // Başlığın altındaki tek satırlık özet.
        var pisirilebilir = tarifler.Count(t => t.PisirilebilirMi);
        sayfaBasligi.Aciklama = tarifler.Count == 0
            ? "Henüz tarif yok"
            : $"{tarifler.Count} tarif · {pisirilebilir} tanesi şu anki stokla hemen pişirilebilir" +
              (tarifler.Count > pisirilebilir ? $" · {tarifler.Count - pisirilebilir} tanesinde eksik malzeme var" : string.Empty);
    }

    /// <summary>Karta tıklanınca liste süzülür; aynı karta tekrar tıklamak süzgeci kaldırır.</summary>
    private void Kart_Click(object? sender, EventArgs e)
    {
        if (sender is not OzetKarti kart)
            return;

        _seciliKart = kart == _seciliKart || kart == kartToplam ? null : kart;
        foreach (var k in new[] { kartToplam, kartPisirilebilir, kartEksik, kartYapayZeka })
            k.Secili = k == _seciliKart;

        const string pisirilebilir = "Pişirilebilir";
        tarifKartlari.ActiveFilterCriteria =
            _seciliKart == kartPisirilebilir ? new BinaryOperator(colTarifDurum.FieldName, pisirilebilir)
            : _seciliKart == kartEksik ? new BinaryOperator(colTarifDurum.FieldName, pisirilebilir, BinaryOperatorType.NotEqual)
            : _seciliKart == kartYapayZeka ? new BinaryOperator(colKaynak.FieldName, TarifKaynagi.YapayZeka.Metin())
            : null;

        DetayiGoster();
    }

    private void DetayiGoster()
    {
        var tarif = SeciliTarif;

        memoHazirlanis.Text = HazirlanisBicimleyici.Numarala(tarif?.Aciklama);
        gridTarifMalzemeleri.DataSource = tarif?.Malzemeler;
        gridViewTarifMalzemeleri.BestFitColumns(); // "Stokta" sütunundaki SKT geçmiş notu kesilmesin.
        grpMalzemeler.Text = tarif is null
            ? "Malzemeler"
            : $"Malzemeler – {tarif.Porsiyon} porsiyon, {tarif.HazirlamaSuresiDk} dakika";

        btnDuzenle.Enabled = tarif is not null;
        btnSil.Enabled = tarif is not null;
        btnPisir.Enabled = tarif is not null;
        btnEksikleriListeyeEkle.Enabled = tarif is { PisirilebilirMi: false };
    }

    private void TarifKartlari_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
    {
        if (!_yukleniyor)
            DetayiGoster();
    }

    private void TarifKartlari_ItemDoubleClick(object sender, TileViewItemClickEventArgs e) =>
        BtnDuzenle_Click(sender, e);

    private async void BtnYeniTarif_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            var malzemeler = await Servisler.Malzeme.TumunuGetirAsync();
            if (malzemeler.Count == 0)
            {
                Mesaj.Bilgi(FindForm(), "Tarif eklemeden önce Kiler sayfasından malzeme ekleyin.");
                return;
            }

            var yeniId = 0;
            using var form = new TarifDuzenleFormu(malzemeler, null, async tarif =>
                yeniId = await Servisler.Tarif.EkleAsync(tarif));

            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            await VerileriYukleAsync();
            GridYardimcisi.Odaklan<TarifOzeti>(tarifKartlari, t => t.Id == yeniId);
        });

    private async void BtnDuzenle_Click(object? sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            if (SeciliTarif is not { } secili)
                return;

            var tarif = await Servisler.Tarif.GetirAsync(secili.Id);
            var malzemeler = await Servisler.Malzeme.TumunuGetirAsync();
            using var form = new TarifDuzenleFormu(malzemeler, tarif, Servisler.Tarif.GuncelleAsync);

            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                await VerileriYukleAsync();
        });

    private async void BtnSil_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            if (SeciliTarif is not { } tarif)
                return;

            if (!Mesaj.Onayla(FindForm(), $"'{tarif.Ad}' tarifi silinsin mi?"))
                return;

            await Servisler.Tarif.SilAsync(tarif.Id);
            await VerileriYukleAsync();
        });

    private async void BtnPisir_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            if (SeciliTarif is not { } tarif)
                return;

            // Stok yetersizse onay sormadan eksikler gösterilir ve alışveriş listesine eklenmesi önerilir.
            // (Ekrandaki durum eskimiş olabilir; eksikler veritabanından güncel hâliyle alınır.)
            var eksikler = await Servisler.Tarif.EksikleriGetirAsync(tarif.Id);
            if (eksikler.Count > 0)
            {
                if (Mesaj.EksikStokUyarisi(FindForm(), tarif.Ad, eksikler))
                {
                    var sonuc = await Servisler.Alisveris.EksikleriEkleAsync(eksikler);
                    Tema.Bildirim(FindForm(), "Alışveriş listesi", $"'{tarif.Ad}' için {sonuc.Metin}.");
                }
                await VerileriYukleAsync();
                return;
            }

            if (!Mesaj.Onayla(FindForm(),
                    $"'{tarif.Ad}' pişirilecek ve malzemeleri stoktan düşülecek " +
                    "(her malzeme için önce son kullanma tarihi en yakın olan paketten).\n\nDevam edilsin mi?"))
                return;

            try
            {
                await Servisler.Tarif.TarifiPisirAsync(tarif.Id);
                Tema.Bildirim(FindForm(), "Afiyet olsun!", $"'{tarif.Ad}' pişirildi, malzemeler stoktan düşüldü.");
            }
            finally
            {
                // Pişirme başarısız olsa da stok bu arada değişmiş olabilir; durumları güncelle.
                await VerileriYukleAsync();
            }
        });

    /// <summary>Seçili tarifte stokta yetmeyen malzemeleri, eksik miktarlarıyla alışveriş listesine ekler.</summary>
    private async void BtnEksikleriListeyeEkle_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            if (SeciliTarif is not { } secili)
                return;

            // Ekrandaki stok bilgisi eskimiş olabilir; eksikler veritabanından güncel hâliyle alınır.
            var eksikler = await Servisler.Tarif.EksikleriGetirAsync(secili.Id);
            if (eksikler.Count == 0)
            {
                Mesaj.Bilgi(FindForm(), $"'{secili.Ad}' tarifinin tüm malzemeleri stokta var.");
                await VerileriYukleAsync();
                return;
            }

            var sonuc = await Servisler.Alisveris.EksikleriEkleAsync(eksikler);
            Tema.Bildirim(FindForm(), "Alışveriş listesi", $"'{secili.Ad}' için {sonuc.Metin}.");
        });

    private async void BtnYapayZeka_Click(object sender, EventArgs e) =>
        await YapayZekaOnerisiAcAsync();

    /// <summary>
    /// Yapay zeka öneri penceresini açar. Yapay zeka kapalıysa nasıl açılacağını anlatır.
    /// </summary>
    /// <returns>Pencerede en az bir tarif kaydedildiyse true.</returns>
    public async Task<bool> YapayZekaOnerisiAcAsync()
    {
        var kaydedildi = false;
        await GuvenliAsync(async () =>
        {
            if (!Servisler.Oneri.KullanilabilirMi)
            {
                Mesaj.Uyari(FindForm(), Servisler.Oneri.KullanilamamaNedeni, "Yapay zeka kapalı");
                return;
            }

            using var form = new TarifOneriFormu(Servisler);
            form.ShowDialog(FindForm());

            kaydedildi = form.TarifKaydedildi;
            if (kaydedildi)
                await VerileriYukleAsync();
        });
        return kaydedildi;
    }

    /// <summary>Seçili tarifin kartını önizler ya da doğrudan PDF olarak kaydeder.</summary>
    private void TarifKartiAc(bool pdfOlarakKaydet)
    {
        if (SeciliTarif is not { } tarif)
        {
            XtraMessageBox.Show(FindForm(), "Tarif kartı için önce listeden bir tarif seçin.", "Tarif seçilmedi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var rapor = new TarifKartiRaporu(tarif);
        if (pdfOlarakKaydet)
            RaporYardimcisi.PdfKaydet(FindForm(), rapor, RaporYardimcisi.VarsayilanDosyaAdi($"Tarif_{DosyaAdinaUygun(tarif.Ad)}"));
        else
            RaporYardimcisi.Onizle(FindForm(), rapor);
    }

    /// <summary>Tarif adını dosya adında kullanılabilir hâle getirir ("Mercimek Çorbası" → "Mercimek_Çorbası").</summary>
    private static string DosyaAdinaUygun(string ad)
    {
        var gecersiz = Path.GetInvalidFileNameChars();
        var temiz = new string(ad.Select(c => gecersiz.Contains(c) ? ' ' : c).ToArray());
        return string.Join('_', temiz.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private async void BtnYenile_Click(object sender, EventArgs e) =>
        await YenileAsync();

    /// <summary>Tarif kartının yüksekliği (100% ölçekte).</summary>
    private const int KartYuksekligi = 96;

    /// <summary>
    /// Tarif kartını çizer: solda ikon (yapay zeka tarifinde ampul), başlık, süre/porsiyon/kaynak,
    /// sağ üstte durum rozeti ve altta eksik malzemeler (yoksa malzeme listesi).
    /// </summary>
    private void TarifKartlari_CustomDrawTile(object? sender, TileViewItemCustomDrawEventArgs e)
    {
        if (tarifKartlari.GetRow(e.RowHandle) is not TarifOzeti tarif)
            return;

        e.Handled = true;
        var c = e.Cache;
        var olcek = Tema.Olcek(c);
        int O(float deger) => (int)Math.Round(deger * olcek);

        var pencere = Tema.PencereRengi;
        var metin = Tema.MetinRengi;
        var soluk = Tema.SolukMetinRengi;
        var ana = Tema.DolguRengi(Vurgu.Bilgi);

        // Kart zemini: köşelerin dışı görünümün arka planıyla doldurulur.
        var arka = e.TileViewEmptySpaceBackColor;
        c.FillRectangle(arka.IsEmpty ? Tema.Zemin : arka, e.Bounds);
        var kart = Rectangle.Inflate(e.Bounds, -1, -1);
        var cerceve = e.IsFocused ? ana : e.IsHovered ? Tema.Karistir(Tema.KartKenari, Tema.IkincilMetin, 0.35) : Tema.KartKenari;
        Tema.YuvarlakDoldur(c, kart, O(12), pencere,
            cerceve, e.IsFocused ? O(2) : 1);

        // İkon
        var yapayZeka = tarif.Kaynak == TarifKaynagi.YapayZeka;
        var ikonVurgusu = yapayZeka ? Vurgu.Uyari : Vurgu.Bilgi;
        var ikonRengi = Tema.DolguRengi(ikonVurgusu);
        var kare = O(46);
        var ikonAlani = new Rectangle(kart.X + O(14), kart.Y + (kart.Height - kare) / 2, kare, kare);
        Tema.YuvarlakDoldur(c, ikonAlani, O(10), Tema.AcikRenk(ikonVurgusu));
        var ikonBoyutu = O(24);
        if (Tema.OnbellekliIkon(yapayZeka ? Ikon.YapayZeka : Ikon.Tarif, ikonRengi, ikonBoyutu) is { } ikon)
            c.DrawImage(ikon, new Rectangle(ikonAlani.X + (kare - ikonBoyutu) / 2, ikonAlani.Y + (kare - ikonBoyutu) / 2, ikonBoyutu, ikonBoyutu));

        // Sağ üstte durum rozeti
        var sag = kart.Right - O(14);
        var rozet = Tema.RozetCiz(c, new Rectangle(sag - O(180), kart.Y + O(12), O(180), O(26)),
            tarif.DurumMetni, tarif.PisirilebilirMi ? Vurgu.Basari : Vurgu.Uyari, sagaYasla: true);

        var x = ikonAlani.Right + O(14);
        var tekSatir = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

        using var baslikYazisi = new Font(Tema.KalinYaziTipi, 11F);
        using var kucukYazi = new Font(Tema.YaziTipi, 9F);
        c.DrawString(tarif.Ad, baslikYazisi, c.GetSolidBrush(metin), new Rectangle(x, kart.Y + O(12), rozet.Left - O(10) - x, O(26)), tekSatir);

        var bilgi = $"{tarif.HazirlamaSuresiDk} dk   •   {tarif.Porsiyon} kişilik   •   {tarif.KaynakMetni}";
        c.DrawString(bilgi, kucukYazi, c.GetSolidBrush(soluk), new Rectangle(x, kart.Y + O(39), sag - x, O(20)), tekSatir);

        var (malzemeSatiri, renk) = tarif.Eksikler.Count > 0
            ? ("Eksik: " + string.Join(", ", tarif.Eksikler.Select(m => m.MalzemeAdi)), Tema.YaziRengi(Vurgu.Uyari))
            : ("Malzemeler: " + string.Join(", ", tarif.Malzemeler.Select(m => m.MalzemeAdi)), soluk);
        c.DrawString(malzemeSatiri, kucukYazi, c.GetSolidBrush(renk), new Rectangle(x, kart.Y + O(61), sag - x, O(20)), tekSatir);
    }

    private void GridViewTarifMalzemeleri_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column != colMalzemeDurum || gridViewTarifMalzemeleri.GetRow(e.RowHandle) is not TarifMalzemeOzeti malzeme)
            return;

        Tema.RozetCiz(e, malzeme.DurumMetni, malzeme.YeterliMi ? Vurgu.Basari : Vurgu.Tehlike);
    }
}
