using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Formlar;
using AkilliKiler.UI.Modeller;
using AkilliKiler.UI.Raporlar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.Data.Filtering;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile;

namespace AkilliKiler.UI.Paneller;

/// <summary>
/// "Kilerim" sayfası: malzemeler kart (ya da tablo) olarak; kategori çipleri ve arama ile süzme,
/// karta sağ tıklayınca stok işlemleri, altta SKT'si en yakın ürünü hatırlatan yapay zeka kartı.
/// </summary>
public partial class KilerPaneli : PanelTabani
{
    private const int KartYuksekligi = 150;
    private const int SatirdakiKartSayisi = 4;

    private List<MalzemeKarti> _kartlar = new();
    private bool _tabloGorunumu;

    /// <summary>Açılış bildiriminden gelinince uygulanan durum süzgeci (ör. yalnızca SKT'si geçenler).</summary>
    private StokDurumu[]? _durumFiltresi;

    public KilerPaneli()
    {
        InitializeComponent();

        Tema.Dugme(btnYeniMalzeme, Ikon.Ekle, birincil: true);
        Tema.Dugme(btnKategoriler, Ikon.Kategori);
        Tema.IkonDugme(btnYenile, Ikon.Yenile, "Listeyi yenile");
        Tema.Dugme(btnRapor, Ikon.Rapor);
        RaporYardimcisi.DugmeyiHazirla(btnRapor, (_, _) => RaporAc(pdfOlarakKaydet: false), (_, _) => RaporAc(pdfOlarakKaydet: true));
        GorunumDugmesiniGuncelle();

        txtAra.Properties.ContextImageOptions.SvgImage = Ikon.Al(Ikon.Ara);
        txtAra.Properties.ContextImageOptions.SvgImageSize = new Size(16, 16);

        KartGorunumunuHazirla();
        TabloGorunumunuHazirla();
    }

    /// <summary>Yapay zeka kartındaki "Tarif öner" ile "Ne pişirsem?" ekranı istenince tetiklenir.</summary>
    public event EventHandler? NePisirsemIstendi;

    private ColumnView EtkinGorunum => (ColumnView)gridMalzemeler.MainView;
    private MalzemeKarti? SeciliKart => EtkinGorunum.GetFocusedRow() as MalzemeKarti;

    /// <summary>Kiler durum raporunu önizler ya da doğrudan PDF olarak kaydeder.</summary>
    private async void RaporAc(bool pdfOlarakKaydet) =>
        await GuvenliAsync(async () =>
        {
            var malzemeler = await Servisler.Malzeme.TumunuGetirAsync();
            if (malzemeler.Count == 0)
            {
                Mesaj.Bilgi(FindForm(), "Kilerde malzeme yok; rapor oluşturulamadı. Önce malzeme ekleyin.");
                return;
            }

            using var rapor = new KilerDurumRaporu(malzemeler);
            if (pdfOlarakKaydet)
                RaporYardimcisi.PdfKaydet(FindForm(), rapor, RaporYardimcisi.VarsayilanDosyaAdi("Kiler_Raporu"));
            else
                RaporYardimcisi.Onizle(FindForm(), rapor);
        });

    // ------------------------------------------------------------------ Veri

    protected override async Task VerileriYukleAsync()
    {
        var seciliId = SeciliKart?.Id;

        var malzemeler = await Servisler.Malzeme.TumunuGetirAsync();
        var kategoriler = await Servisler.Kategori.TumunuGetirAsync();
        var bugun = DateOnly.FromDateTime(DateTime.Today);

        var kartlar = new List<MalzemeKarti>(malzemeler.Count);
        foreach (var malzeme in malzemeler)
            kartlar.Add(await KartOlusturAsync(malzeme, bugun));
        _kartlar = kartlar;

        cipKategoriler.Doldur(new (string, object?)[] { ("Tümü", null) }
            .Concat(kategoriler.Select(k => (k.Ad, (object?)k.Id))));
        panelFiltre.PerformLayout();

        gridMalzemeler.DataSource = _kartlar;
        FiltreyiUygula();
        if (seciliId is int id)
            GridYardimcisi.Odaklan<MalzemeKarti>(EtkinGorunum, k => k.Id == id);

        OzetiGuncelle();
        YapayZekaKartiniGuncelle();
    }

    /// <summary>
    /// Kartın ilerleme oranını hesaplar. Bozulabilirde: en yakın SKT'li partinin raf ömründen kalan
    /// kısmın oranı (eklendiği günden SKT'sine). Kuru gıdada: stok / (2 × minimum stok); yani
    /// minimum stok seviyesi çubuğun yarısıdır.
    /// </summary>
    private async Task<MalzemeKarti> KartOlusturAsync(MalzemeOzeti malzeme, DateOnly bugun)
    {
        if (!malzeme.BozulabilirMi)
        {
            var oran = malzeme.MinStok > 0
                ? (double)(malzeme.ToplamMiktar / (2 * malzeme.MinStok))
                : malzeme.ToplamMiktar > 0 ? 1 : 0;
            return new MalzemeKarti(malzeme, oran, null);
        }

        switch (malzeme.Durum)
        {
            case StokDurumu.Bitti:
                return new MalzemeKarti(malzeme, 0, null);
            case StokDurumu.Bozuk:
                // Kalan süre yok; çubukta yalnızca kiremit bir uç görünsün.
                return new MalzemeKarti(malzeme, 0.04, null);
        }

        if (malzeme.EnYakinSkt is null)
            return new MalzemeKarti(malzeme, 1, null);

        var partiler = await Servisler.Stok.PartileriGetirAsync(malzeme.Id);
        var parti = partiler
            .Where(p => p.SonKullanmaTarihi >= bugun)
            .OrderBy(p => p.SonKullanmaTarihi)
            .FirstOrDefault();
        if (parti?.SonKullanmaTarihi is not { } skt)
            return new MalzemeKarti(malzeme, 1, null);

        var kalan = skt.DayNumber - bugun.DayNumber;
        var omur = skt.DayNumber - DateOnly.FromDateTime(parti.EklenmeTarihi).DayNumber;
        return new MalzemeKarti(malzeme, omur <= 0 ? 1 : (double)kalan / omur, kalan);
    }

    /// <summary>Başlığın altındaki tek satırlık özet: "12 malzeme · 3'ünün SKT'si geçti · 1 tanesi azalıyor".</summary>
    private void OzetiGuncelle()
    {
        var gecen = _kartlar.Count(k => k.Durum == StokDurumu.Bozuk);
        var yaklasan = _kartlar.Count(k => k.Durum == StokDurumu.Yaklasiyor);
        var azalan = _kartlar.Count(k => k.Durum == StokDurumu.Azaliyor);

        var parcalar = new List<string> { $"{_kartlar.Count} malzeme" };
        if (gecen > 0) parcalar.Add($"{SayiEki.Iyelik(gecen)} SKT'si geçti");
        if (yaklasan > 0) parcalar.Add($"{yaklasan} tanesinin SKT'si yaklaşıyor");
        if (azalan > 0) parcalar.Add($"{azalan} tanesi azalıyor");
        if (parcalar.Count == 1 && _kartlar.Count > 0) parcalar.Add("her şey yolunda");

        var ozet = string.Join(" · ", parcalar);
        if (_durumFiltresi is not null)
            ozet += "   —   yalnızca SKT'si sorunlu olanlar gösteriliyor (hepsi için \"Tümü\")";
        sayfaBasligi.Aciklama = ozet;
    }

    /// <summary>Yapay zeka kartı SKT'si en yakın (geçmemiş) ürünü hatırlatır.</summary>
    private void YapayZekaKartiniGuncelle()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var enYakin = _kartlar
            .Where(k => k.BozulabilirMi && k.Durum is StokDurumu.Taze or StokDurumu.Yaklasiyor && k.EnYakinSkt >= bugun)
            .OrderBy(k => k.EnYakinSkt)
            .FirstOrDefault();

        if (enYakin?.EnYakinSkt is { } skt)
        {
            var gun = skt.DayNumber - bugun.DayNumber;
            yapayZekaKarti.Baslik = gun == 0
                ? $"{enYakin.Ad}: son kullanma tarihi bugün doluyor"
                : $"{enYakin.Ad}: son kullanma tarihine {gun} gün kaldı";
            yapayZekaKarti.Aciklama = "Bozulmadan değerlendirmek için onu kullanan bir tarif önerelim mi?";
        }
        else
        {
            yapayZekaKarti.Baslik = "Bugün ne pişirsem?";
            yapayZekaKarti.Aciklama = "Yapay zeka kilerindeki malzemelere göre tarif önersin.";
        }
    }

    // ------------------------------------------------------------------ Süzme

    private void FiltreyiUygula()
    {
        var kosullar = new List<CriteriaOperator>();
        if (cipKategoriler.SeciliDeger is int kategoriId)
            kosullar.Add(new BinaryOperator(nameof(MalzemeKarti.KategoriId), kategoriId));
        if (_durumFiltresi is { Length: > 0 } durumlar)
            kosullar.Add(new InOperator(nameof(MalzemeKarti.Durum), durumlar.Cast<object>().ToArray()));

        EtkinGorunum.ActiveFilterCriteria = kosullar.Count == 0 ? null : CriteriaOperator.And(kosullar);
        EtkinGorunum.ApplyFindFilter(txtAra.Text);
    }

    private void CipKategoriler_SecimDegisti(object? sender, EventArgs e)
    {
        _durumFiltresi = null;
        FiltreyiUygula();
        OzetiGuncelle();
    }

    private void TxtAra_EditValueChanged(object? sender, EventArgs e) => FiltreyiUygula();

    /// <summary>
    /// Listeyi son kullanma tarihi sorunlu malzemelere göre süzer: SKT'si geçen varsa onlar,
    /// yoksa SKT'si yaklaşanlar (açılış bildirimine tıklanınca kullanılır).
    /// </summary>
    public void SktSorunlulariGoster(bool sktsiGecenVar)
    {
        cipKategoriler.IlkiniSec();
        txtAra.Text = string.Empty;
        _durumFiltresi = sktsiGecenVar ? [StokDurumu.Bozuk] : [StokDurumu.Yaklasiyor];
        FiltreyiUygula();
        OzetiGuncelle();
    }

    // ------------------------------------------------------------------ Görünümler

    private void KartGorunumunuHazirla()
    {
        var t = kartGorunumu.OptionsTiles;
        t.LayoutMode = TileViewLayoutMode.Default;
        t.Orientation = Orientation.Vertical;
        t.ColumnCount = SatirdakiKartSayisi;
        t.StretchItems = true;
        t.ItemSize = new Size(240, KartYuksekligi);
        t.IndentBetweenItems = 14;
        t.Padding = new Padding(16, 8, 16, 16);
        t.ItemPadding = new Padding(0);
        t.AllowPressAnimation = false;
        t.HighlightFocusedTileStyle = HighlightFocusedTileStyle.None;
        kartGorunumu.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
        kartGorunumu.OptionsFind.FindFilterColumns = "Ad;KategoriAdi";
        kartGorunumu.Appearance.EmptySpace.BackColor = Tema.Zemin;
        kartGorunumu.Appearance.EmptySpace.Options.UseBackColor = true;
        kartGorunumu.CustomDrawEmptyForeground += (_, e) => BosListeCiz(e);
    }

    private void TabloGorunumunuHazirla()
    {
        Tema.Tablo(tabloGorunumu);
        tabloGorunumu.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
        tabloGorunumu.OptionsFind.FindFilterColumns = "Ad;KategoriAdi";
        tabloGorunumu.CustomDrawEmptyForeground += (_, e) => BosListeCiz(e);

        // Durum sütunu kartlardaki rozetlerle aynı renklerde (koşullu biçimlendirme kuralları).
        Kural(StokDurumu.Taze, Vurgu.Basari);
        Kural(StokDurumu.Yeterli, Vurgu.Basari);
        Kural(StokDurumu.Yaklasiyor, Vurgu.Uyari);
        Kural(StokDurumu.Azaliyor, Vurgu.Uyari);
        Kural(StokDurumu.Bozuk, Vurgu.Tehlike);
        Kural(StokDurumu.Bitti, Vurgu.Notr);

        void Kural(StokDurumu durum, Vurgu vurgu)
        {
            var kosul = new FormatConditionRuleValue { Condition = FormatCondition.Equal, Value1 = durum };
            kosul.Appearance.BackColor = Tema.AcikRenk(vurgu);
            kosul.Appearance.ForeColor = Tema.YaziRengi(vurgu);
            kosul.Appearance.FontStyleDelta = FontStyle.Bold;
            kosul.Appearance.Options.UseBackColor = true;
            kosul.Appearance.Options.UseForeColor = true;
            kosul.Appearance.Options.UseFont = true;
            tabloGorunumu.FormatRules.Add(new GridFormatRule
            {
                Name = "durum" + durum,
                Column = colDurumKod,
                ColumnApplyTo = colDurum,
                Rule = kosul
            });
        }
    }

    private void BosListeCiz(CustomDrawEventArgs e)
    {
        var metin = _kartlar.Count == 0
            ? "Kilerde henüz malzeme yok. \"Yeni malzeme\" ile ekleyebilirsiniz."
            : "Bu süzgece uyan malzeme yok.";
        using var yazi = new Font(Tema.YaziTipi, 10F);
        var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Cache.DrawString(metin, yazi, e.Cache.GetSolidBrush(Tema.IkincilMetin), e.Bounds, bicim);
        e.Handled = true;
    }

    private void BtnGorunum_Click(object sender, EventArgs e)
    {
        var seciliId = SeciliKart?.Id;
        _tabloGorunumu = !_tabloGorunumu;
        gridMalzemeler.MainView = _tabloGorunumu ? tabloGorunumu : kartGorunumu;
        GorunumDugmesiniGuncelle();
        FiltreyiUygula();
        if (seciliId is int id)
            GridYardimcisi.Odaklan<MalzemeKarti>(EtkinGorunum, k => k.Id == id);
    }

    private void GorunumDugmesiniGuncelle() =>
        Tema.IkonDugme(btnGorunum,
            _tabloGorunumu ? Ikon.Kartlar : Ikon.Tablo,
            _tabloGorunumu ? "Kart görünümüne geç" : "Tablo görünümüne geç");

    /// <summary>
    /// Malzeme kartı: solda kategori renginde simge, sağda durum rozeti; adı, "400 g · min 200 g"
    /// ve en altta duruma göre renklenen ilerleme çubuğu. SKT'si geçmiş kart kiremit tonlarında.
    /// </summary>
    private void KartGorunumu_CustomDrawTile(object? sender, TileViewItemCustomDrawEventArgs e)
    {
        if (kartGorunumu.GetRow(e.RowHandle) is not MalzemeKarti kart)
            return;

        e.Handled = true;
        var c = e.Cache;
        var olcek = Tema.Olcek(c);
        int O(float d) => (int)Math.Round(d * olcek);

        var arka = e.TileViewEmptySpaceBackColor;
        c.FillRectangle(arka.IsEmpty ? Tema.Zemin : arka, e.Bounds);

        var bozuk = kart.Durum == StokDurumu.Bozuk;
        var alan = Rectangle.Inflate(e.Bounds, -1, -1);
        var zemin = bozuk ? Tema.KiremitKartZemini : Tema.KartZemini;
        var cerceve = e.IsFocused ? Tema.Kiremit
            : bozuk ? Tema.KiremitKartKenari
            : e.IsHovered ? Tema.Karistir(Tema.KartKenari, Tema.IkincilMetin, 0.35)
            : Tema.KartKenari;
        Tema.YuvarlakDoldur(c, alan, O(12), zemin, cerceve, e.IsFocused ? O(2) : 1);

        var bosluk = O(16);
        var ic = Rectangle.Inflate(alan, -bosluk, -bosluk);

        // Kategori simgesi
        var (ikonAdi, renk) = Tema.KategoriGorunumu(kart.KategoriAdi);
        var kare = O(40);
        var ikonAlani = new Rectangle(ic.X, ic.Y, kare, kare);
        Tema.YuvarlakDoldur(c, ikonAlani, O(10), Tema.Karistir(Tema.KartZemini, renk, 0.18));
        var ikonBoyutu = O(22);
        if (Tema.OnbellekliIkon(ikonAdi, renk, ikonBoyutu) is { } ikon)
            c.DrawImage(ikon, new Rectangle(ikonAlani.X + (kare - ikonBoyutu) / 2, ikonAlani.Y + (kare - ikonBoyutu) / 2, ikonBoyutu, ikonBoyutu));

        // Durum rozeti
        var rozetGenisligi = Math.Max(0, ic.Right - ikonAlani.Right - O(8));
        Tema.RozetCiz(c, new Rectangle(ic.Right - rozetGenisligi, ikonAlani.Y, rozetGenisligi, kare),
            kart.RozetMetni, kart.Vurgu, sagaYasla: true);

        // Ad ve miktar
        var tekSatir = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        using var adYazisi = new Font(Tema.KalinYaziTipi, 11F);
        using var kucukYazi = new Font(Tema.YaziTipi, 9F);
        var y = ikonAlani.Bottom + O(10);
        c.DrawString(kart.Ad, adYazisi, c.GetSolidBrush(Tema.AnaMetin), new Rectangle(ic.X, y, ic.Width, O(22)), tekSatir);
        c.DrawString(kart.AltSatir, kucukYazi, c.GetSolidBrush(Tema.IkincilMetin), new Rectangle(ic.X, y + O(23), ic.Width, O(18)), tekSatir);

        // İlerleme çubuğu
        var cubukYuksekligi = O(6);
        Tema.IlerlemeCiz(c, new Rectangle(ic.X, ic.Bottom - cubukYuksekligi, ic.Width, cubukYuksekligi),
            kart.Oran, Tema.DolguRengi(kart.Vurgu));
    }

    // ------------------------------------------------------------------ Etkileşim

    private async void KartGorunumu_ItemDoubleClick(object sender, TileViewItemClickEventArgs e)
    {
        if (kartGorunumu.GetRow(e.Item.RowHandle) is MalzemeKarti kart)
            await GuvenliAsync(() => DuzenleAsync(kart));
    }

    private void KartGorunumu_ItemRightClick(object sender, TileViewItemClickEventArgs e)
    {
        kartGorunumu.FocusedRowHandle = e.Item.RowHandle;
        if (kartGorunumu.GetRow(e.Item.RowHandle) is MalzemeKarti kart)
            IslemMenusunuGoster(kart);
    }

    private async void TabloGorunumu_DoubleClick(object? sender, EventArgs e)
    {
        var nokta = gridMalzemeler.PointToClient(MousePosition);
        if (tabloGorunumu.CalcHitInfo(nokta).InRow && SeciliKart is { } kart)
            await GuvenliAsync(() => DuzenleAsync(kart));
    }

    private void TabloGorunumu_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
    {
        if (!e.HitInfo.InRow)
            return;

        e.Allow = false;
        tabloGorunumu.FocusedRowHandle = e.HitInfo.RowHandle;
        if (SeciliKart is { } kart)
            IslemMenusunuGoster(kart);
    }

    /// <summary>Sağ tık menüsü: Düzenle, Stok ekle, Tüket, Partiler, Sil.</summary>
    private void IslemMenusunuGoster(MalzemeKarti kart)
    {
        var menu = new DXPopupMenu();
        menu.Items.Add(Oge("Düzenle", Ikon.Duzenle, () => DuzenleAsync(kart)));
        menu.Items.Add(Oge("Stok ekle", Ikon.StokEkle, () => StokIslemiAsync(kart.Ozet, StokIslemTuru.Ekle), yeniGrup: true));
        menu.Items.Add(Oge("Tüket", Ikon.Tuket, () => StokIslemiAsync(kart.Ozet, StokIslemTuru.Tuket)));
        menu.Items.Add(Oge("Partiler", Ikon.Partiler, () => PartileriGosterAsync(kart.Ozet)));
        menu.Items.Add(Oge("Sil", Ikon.Sil, () => SilAsync(kart.Ozet), yeniGrup: true));

        MenuManagerHelper.ShowMenu(menu, gridMalzemeler.LookAndFeel, null, gridMalzemeler, gridMalzemeler.PointToClient(MousePosition));

        DXMenuItem Oge(string metin, string ikon, Func<Task> islem, bool yeniGrup = false)
        {
            var oge = new DXMenuItem(metin, async (_, _) => await GuvenliAsync(islem)) { BeginGroup = yeniGrup };
            oge.ImageOptions.SvgImage = Ikon.Al(ikon);
            oge.ImageOptions.SvgImageSize = new Size(16, 16);
            return oge;
        }
    }

    private async void BtnYeniMalzeme_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            var kategoriler = await Servisler.Kategori.TumunuGetirAsync();
            if (kategoriler.Count == 0)
            {
                Mesaj.Bilgi(FindForm(), "Önce \"Kategoriler\" düğmesinden en az bir kategori ekleyin.");
                return;
            }

            var yeniId = 0;
            using var form = new MalzemeDuzenleFormu(kategoriler, null, async bilgi =>
                yeniId = await Servisler.Malzeme.EkleAsync(bilgi.Ad, bilgi.KategoriId, bilgi.Birim, bilgi.MinStok, bilgi.BozulabilirMi));

            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            await VerileriYukleAsync();
            GridYardimcisi.Odaklan<MalzemeKarti>(EtkinGorunum, k => k.Id == yeniId);
        });

    private async Task DuzenleAsync(MalzemeKarti kart)
    {
        var kategoriler = await Servisler.Kategori.TumunuGetirAsync();
        using var form = new MalzemeDuzenleFormu(kategoriler, kart.Ozet, bilgi =>
            Servisler.Malzeme.GuncelleAsync(kart.Id, bilgi.Ad, bilgi.KategoriId, bilgi.Birim, bilgi.MinStok));

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await VerileriYukleAsync();
    }

    private async Task StokIslemiAsync(MalzemeOzeti malzeme, StokIslemTuru tur)
    {
        using var form = new StokIslemFormu(malzeme, tur, (miktar, skt, aciklama) =>
            tur == StokIslemTuru.Ekle
                ? Servisler.Stok.StokEkleAsync(malzeme.Id, miktar, skt, aciklama)
                : Servisler.Stok.TuketAsync(malzeme.Id, miktar, aciklama));

        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            await VerileriYukleAsync();
    }

    private async Task PartileriGosterAsync(MalzemeOzeti malzeme)
    {
        using var form = new PartilerFormu(malzeme, Servisler.Stok);
        form.ShowDialog(FindForm());
        if (form.StokDegisti)
            await VerileriYukleAsync();
    }

    private async Task SilAsync(MalzemeOzeti malzeme)
    {
        if (!Mesaj.Onayla(FindForm(),
                $"'{malzeme.Ad}' malzemesi; stok partileri, hareket geçmişi ve alışveriş listesindeki kalemleriyle birlikte silinecek.\n\nDevam edilsin mi?"))
            return;

        await Servisler.Malzeme.SilAsync(malzeme.Id);
        await VerileriYukleAsync();
    }

    private async void BtnKategoriler_Click(object sender, EventArgs e) =>
        await GuvenliAsync(async () =>
        {
            using var form = new KategorilerFormu(Servisler.Kategori);
            form.ShowDialog(FindForm());
            await VerileriYukleAsync();
        });

    private async void BtnYenile_Click(object sender, EventArgs e) =>
        await YenileAsync();

    private void YapayZekaKarti_TarifOnerTiklandi(object? sender, EventArgs e) =>
        NePisirsemIstendi?.Invoke(this, EventArgs.Empty);
}
