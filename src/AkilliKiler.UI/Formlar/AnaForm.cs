using AkilliKiler.Business;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.UI.Paneller;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;

namespace AkilliKiler.UI.Formlar;

/// <summary>
/// Ana pencere: solda kenar menüsü (sayı rozetleriyle), sağda seçili sayfa
/// (Kiler, Tarifler, Alışveriş listesi). Açılışta SKT'si sorunlu ürünler için bildirim gösterir.
/// </summary>
public partial class AnaForm : FluentDesignForm
{
    private readonly KilerServisleri? _servisler;
    private readonly Dictionary<AccordionControlElement, PanelTabani> _sayfalar;

    /// <summary>Menü öğelerinin yanında gösterilen sayılar (0 ise rozet çizilmez).</summary>
    private readonly Dictionary<AccordionControlElement, (int Sayi, Vurgu Vurgu)> _rozetler = new();
    private bool _rozetlerGuncelleniyor;
    private bool _rozetTekrarGerekli;

    private readonly AlertControl _sktBildirimi = Tema.BildirimKontroluOlustur(10000);
    private bool _sktGecenVar;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public AnaForm()
    {
        InitializeComponent();

        _sayfalar = new()
        {
            [menuKiler] = kilerPaneli,
            [menuTarifler] = tarifPaneli,
            [menuAlisveris] = alisverisPaneli
        };

        _menuIkonlari = new()
        {
            [menuKiler] = Ikon.Kiler,
            [menuTarifler] = Ikon.Tarif,
            [menuAlisveris] = Ikon.Sepet,
            [menuYapayZeka] = Ikon.YapayZeka
        };
        // Simge yeri ayrılsın diye öğelere ikon verilir; çizimi Menu_CustomDrawElement yapar.
        foreach (var (oge, ikon) in _menuIkonlari)
        {
            oge.ImageOptions.SvgImage = Ikon.Al(ikon);
            oge.ImageOptions.SvgImageSize = new Size(20, 20);
            oge.Height = 44;
        }
        menuBaslik.Height = 72;

        menu.Appearance.AccordionControl.BackColor = Tema.KenarCubugu;
        menu.Appearance.AccordionControl.Options.UseBackColor = true;
        menu.CustomDrawElement += Menu_CustomDrawElement;
        _sktBildirimi.AlertClick += SktBildirimi_AlertClick;
    }

    public AnaForm(KilerServisleri servisler) : this()
    {
        _servisler = servisler;
        foreach (var sayfa in _sayfalar.Values)
            sayfa.IslemTamamlandi += async (_, _) => await RozetleriGuncelleAsync();
        kilerPaneli.NePisirsemIstendi += async (_, _) => await NePisirsemAcAsync();
    }

    private readonly Dictionary<AccordionControlElement, string> _menuIkonlari;

    private async void AnaForm_Shown(object? sender, EventArgs e)
    {
        if (_servisler is null)
            return;

        menu.SelectedElement = menuKiler;
        await kilerPaneli.BaslatAsync(_servisler);
        await tarifPaneli.BaslatAsync(_servisler);
        await alisverisPaneli.BaslatAsync(_servisler);

        await SktBildirimiGosterAsync();
    }

    /// <summary>
    /// Menüden sayfa seçilince o sayfa gösterilir ve yenilenir; böylece başka sayfada yapılan
    /// değişiklikler (ör. tarif pişirilince azalan stok) hemen görünür.
    /// </summary>
    private async void Menu_ElementClick(object sender, ElementClickEventArgs e)
    {
        if (e.Element == menuBaslik)
        {
            // Uygulama adı yalnızca başlıktır; tıklanınca seçim değişmez.
            e.Handled = true;
            return;
        }

        if (e.Element == menuYapayZeka)
        {
            // Bu öğe bir sayfa değil, "Ne pişirsem?" penceresini açar; menüdeki seçim değişmesin.
            e.Handled = true;
            await NePisirsemAcAsync();
            return;
        }

        if (_sayfalar.ContainsKey(e.Element))
            await SayfayiGosterAsync(e.Element);
    }

    /// <summary>
    /// "Ne pişirsem?" (yapay zeka tarif önerisi) penceresini açar. Yapay zeka kullanılamıyorsa
    /// bunu söyleyen bir uyarı gösterilir. Tarif kaydedildiyse Tarifler sayfasına geçilir.
    /// </summary>
    private async Task NePisirsemAcAsync()
    {
        if (await tarifPaneli.YapayZekaOnerisiAcAsync())
            await SayfayiGosterAsync(menuTarifler);
    }

    private async Task SayfayiGosterAsync(AccordionControlElement oge)
    {
        var secilen = _sayfalar[oge];
        foreach (var sayfa in _sayfalar.Values)
            sayfa.Visible = sayfa == secilen;

        menu.SelectedElement = oge;
        await secilen.YenileAsync();
    }

    /// <summary>
    /// Menü rozetlerini veritabanındaki güncel duruma göre yeniler:
    /// Kiler – sorunlu ürün sayısı (SKT'si geçen, yaklaşan ya da azalan), Tarifler – tarif sayısı,
    /// Alışveriş – alınacak ürün sayısı.
    /// </summary>
    private async Task RozetleriGuncelleAsync()
    {
        if (_servisler is null || IsDisposed)
            return;
        if (_rozetlerGuncelleniyor)
        {
            // Güncelleme sürerken gelen yeni istek kaybolmasın; mevcut güncelleme bitince bir kez daha yapılır.
            _rozetTekrarGerekli = true;
            return;
        }

        _rozetlerGuncelleniyor = true;
        try
        {
            var malzemeler = await _servisler.Malzeme.TumunuGetirAsync();
            var tarifler = await _servisler.Tarif.OzetleriGetirAsync();
            var alisveris = await _servisler.Alisveris.TumunuGetirAsync();

            var gecen = malzemeler.Count(m => m.Durum == StokDurumu.Bozuk);
            var sorunlu = malzemeler.Count(m => m.Durum is StokDurumu.Bozuk or StokDurumu.Yaklasiyor or StokDurumu.Azaliyor);
            _sktGecenVar = gecen > 0;

            _rozetler[menuKiler] = (sorunlu, gecen > 0 ? Vurgu.Tehlike : Vurgu.Uyari);
            _rozetler[menuTarifler] = (tarifler.Count, Vurgu.Basari);
            _rozetler[menuAlisveris] = (alisveris.Count(k => !k.AlindiMi), Vurgu.Bilgi);
            menu.Refresh();
        }
        catch (Exception)
        {
            // Rozetler yalnızca bilgi amaçlıdır; veritabanı hatası zaten sayfalarda gösterilir.
        }
        finally
        {
            _rozetlerGuncelleniyor = false;
        }

        if (_rozetTekrarGerekli)
        {
            _rozetTekrarGerekli = false;
            await RozetleriGuncelleAsync();
        }
    }

    /// <summary>
    /// Kenar çubuğunu çizer: en üstte serif "Akıllı Kiler"; menü öğelerinde seçili olan kiremit zemin +
    /// beyaz yazı, fare üzerindeyken açık ton; sağda gerçek verilerden gelen sayı rozeti.
    /// </summary>
    private void Menu_CustomDrawElement(object? sender, CustomDrawElementEventArgs e)
    {
        if (e.Element is AccordionControlSeparator)
            return;

        e.Handled = true;
        var c = e.Cache;
        var olcek = Tema.Olcek(c);
        int O(float d) => (int)Math.Round(d * olcek);
        var bilgi = e.ObjectInfo;
        var alan = bilgi.HeaderBounds;
        c.FillRectangle(Tema.KenarCubugu, alan);

        if (e.Element == menuBaslik)
        {
            using var baslikYazisi = new Font(Tema.BaslikYaziTipi, 17F, FontStyle.Bold);
            var bicim = new StringFormat { LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
            c.DrawString(menuBaslik.Text, baslikYazisi, c.GetSolidBrush(Tema.Kiremit),
                new Rectangle(alan.X + O(20), alan.Y, alan.Width - O(20), alan.Height), bicim);
            return;
        }

        var secili = menu.SelectedElement == e.Element;
        var uzerinde = bilgi.State == DevExpress.Utils.Drawing.ObjectState.Hot;
        var kutu = new Rectangle(alan.X + O(10), alan.Y + O(3), alan.Width - O(20), alan.Height - O(6));
        if (secili)
            Tema.YuvarlakDoldur(c, kutu, O(10), Tema.Kiremit);
        else if (uzerinde)
            Tema.YuvarlakDoldur(c, kutu, O(10), Tema.Karistir(Tema.KenarCubugu, Tema.KartKenari, 0.8));

        var renk = secili ? Tema.KartZemini : Tema.AnaMetin;
        var ikonBoyutu = O(20);
        var ikonX = kutu.X + O(14);
        if (_menuIkonlari.TryGetValue(e.Element, out var ikonAdi) && Tema.OnbellekliIkon(ikonAdi, renk, ikonBoyutu) is { } ikon)
            c.DrawImage(ikon, new Rectangle(ikonX, kutu.Y + (kutu.Height - ikonBoyutu) / 2, ikonBoyutu, ikonBoyutu));

        var yaziX = ikonX + ikonBoyutu + O(12);
        using var yazi = new Font(secili ? Tema.KalinYaziTipi : Tema.YaziTipi, 10F);
        var yaziBicimi = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        c.DrawString(e.Element.Text, yazi, c.GetSolidBrush(renk),
            new Rectangle(yaziX, kutu.Y, kutu.Right - O(40) - yaziX, kutu.Height), yaziBicimi);

        if (_rozetler.TryGetValue(e.Element, out var rozet) && rozet.Sayi > 0)
        {
            var metin = rozet.Sayi > 99 ? "99+" : rozet.Sayi.ToString();
            var merkez = new Point(kutu.Right - O(22), kutu.Y + kutu.Height / 2);
            if (secili)
                Tema.SayiRozetiCiz(c, merkez, metin, Tema.KartZemini, Tema.Kiremit);
            else
                Tema.SayiRozetiCiz(c, merkez, metin, rozet.Vurgu);
        }
    }

    /// <summary>Açılışta SKT'si geçen ya da yaklaşan ürün varsa sağ altta bildirim gösterir.</summary>
    private async Task SktBildirimiGosterAsync()
    {
        if (_servisler is null)
            return;

        try
        {
            var malzemeler = await _servisler.Malzeme.TumunuGetirAsync();
            var gecenler = malzemeler.Where(m => m.Durum == StokDurumu.Bozuk).Select(m => m.Ad).ToList();
            var yaklasanlar = malzemeler.Where(m => m.Durum == StokDurumu.Yaklasiyor).Select(m => m.Ad).ToList();
            _sktGecenVar = gecenler.Count > 0;
            if (gecenler.Count == 0 && yaklasanlar.Count == 0)
                return;

            var satirlar = new List<string>();
            if (gecenler.Count > 0)
                satirlar.Add($"SKT'si geçti: {Liste(gecenler)}");
            if (yaklasanlar.Count > 0)
                satirlar.Add($"SKT'si yaklaşıyor: {Liste(yaklasanlar)}");
            satirlar.Add("Görmek için tıklayın.");

            var ikon = Tema.OnbellekliIkon(Ikon.Uyari, Tema.DolguRengi(gecenler.Count > 0 ? Vurgu.Tehlike : Vurgu.Uyari), 32);
            _sktBildirimi.Show(this, "Kilerinizde dikkat edilecek ürünler var", string.Join("\n", satirlar), ikon);
        }
        catch (Exception)
        {
            // Bildirim yalnızca bilgi amaçlıdır; gösterilemezse uygulama normal devam eder.
        }

        static string Liste(List<string> adlar) =>
            adlar.Count <= 3 ? string.Join(", ", adlar) : $"{string.Join(", ", adlar.Take(3))} ve {adlar.Count - 3} ürün daha";
    }

    /// <summary>Bildirime tıklanınca Kiler sayfası açılır ve liste SKT'si sorunlu ürünlere göre süzülür.</summary>
    private async void SktBildirimi_AlertClick(object? sender, AlertClickEventArgs e)
    {
        e.AlertForm.Close();
        Activate();
        await SayfayiGosterAsync(menuKiler);
        kilerPaneli.SktSorunlulariGoster(_sktGecenVar);
    }
}
