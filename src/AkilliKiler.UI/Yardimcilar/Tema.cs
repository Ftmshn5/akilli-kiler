using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliKiler.UI.Yardimcilar;

/// <summary>Durum rozetleri ve özet kartlarında kullanılan anlam renkleri.</summary>
public enum Vurgu
{
    Notr,
    Bilgi,
    Basari,
    Uyari,
    Tehlike
}

/// <summary>
/// "Sıcak mutfak" tasarımı: uygulamadaki BÜTÜN renkler ve yazı tipleri burada tanımlıdır;
/// formlarda sabit renk kodu kullanılmaz. Ayrıca düğme, tablo, kart, rozet ve bildirim
/// görünümlerini ortak kurallarla uygulayan yardımcılar içerir.
/// </summary>
internal static class Tema
{
    // ---- Yazı tipleri ----
    public const string YaziTipi = "Segoe UI";
    public const string KalinYaziTipi = "Segoe UI Semibold";
    /// <summary>Sayfa başlıkları ve kenar çubuğundaki uygulama adı (serif).</summary>
    public const string BaslikYaziTipi = "Georgia";

    // ---- Zeminler ----
    public static readonly Color Zemin = Renk("#FBF7F0");           // krem
    public static readonly Color KenarCubugu = Renk("#F1E8DA");
    public static readonly Color KartZemini = Renk("#FFFFFF");
    public static readonly Color KartKenari = Renk("#E8DCC8");

    // ---- Vurgular ----
    public static readonly Color Kiremit = Renk("#B5532E");         // ana vurgu, "SKT geçti"
    public static readonly Color KiremitKoyu = Renk("#9A4524");     // basılı/üzerinde
    public static readonly Color KiremitAcik = Renk("#F6E1D7");     // rozet zemini
    public static readonly Color KiremitKartZemini = Renk("#FDF3EE"); // SKT'si geçmiş kart
    public static readonly Color KiremitKartKenari = Renk("#E9B9A4");
    public static readonly Color Zeytin = Renk("#6E8B3D");          // iyi durum
    public static readonly Color ZeytinAcik = Renk("#E7EDDC");
    public static readonly Color Bal = Renk("#D8902F");             // uyarı
    public static readonly Color BalAcik = Renk("#FBEBD3");
    public static readonly Color BalYazi = Renk("#A8681A");         // açık bal zemininde okunur yazı
    public static readonly Color Gri = Renk("#A39A90");             // "Bitti"
    public static readonly Color GriAcik = Renk("#EFEBE6");

    // ---- Metin ----
    public static readonly Color AnaMetin = Renk("#3D2E22");
    public static readonly Color IkincilMetin = Renk("#8A7866");

    // ---- Kategori simgelerinin renkleri ----
    public static readonly Color SutMavisi = Renk("#6F8FA6");
    public static readonly Color Kahve = Renk("#8A6A4F");

    private static Color Renk(string onaltilik) => ColorTranslator.FromHtml(onaltilik);

    /// <summary>
    /// Kategori adına göre kart simgesi ve rengi. DevExpress ikon setinde yiyecek ikonu olmadığı için
    /// kategori adındaki anahtar kelimeye en yakın ikon seçilir; eşleşmeyen kategoriler kutu ikonu alır.
    /// </summary>
    public static (string Ikon, Color Renk) KategoriGorunumu(string kategoriAdi)
    {
        var kelimeler = kategoriAdi.ToLower(new System.Globalization.CultureInfo("tr-TR"))
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool Var(params string[] baslangiclar) => kelimeler.Any(k => baslangiclar.Any(k.StartsWith));

        if (Var("süt", "peynir", "içecek")) return (Ikon.Sut, SutMavisi);
        if (Var("sebze", "meyve")) return (Ikon.Sebze, Zeytin);
        if (kelimeler.Contains("et") || Var("tavuk", "balık", "kırmızı")) return (Ikon.Pisir, Kiremit);
        if (Var("bakliyat", "tahıl", "makarna", "un", "pirinç")) return (Ikon.Paket, Bal);
        if (Var("donuk", "dondurulmuş")) return (Ikon.Donuk, SutMavisi);
        return (Ikon.Kiler, Kahve);
    }

    public const string PaletAdi = "Sıcak Mutfak";

    /// <summary>
    /// WXI temasını sıcak mutfak paletiyle açar. WXI'nin hazır paleti kopyalanır, zemin, metin,
    /// kenar ve vurgu renkleri bu sınıftaki renklerle değiştirilir ve özel palet (swatch) olarak
    /// kaydedilir. Böylece DevExpress kontrollerinin hepsi bu renklerle çizilir.
    /// </summary>
    public static void Uygula()
    {
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        var skin = CommonSkins.GetSkin(UserLookAndFeel.Default);

        if (skin.SvgPalettes[Skin.DefaultSkinPaletteName] is SvgPalette temel)
        {
            var degisenler = new Dictionary<string, Color>
            {
                ["Background 200"] = KartZemini,
                ["Background 100"] = Karistir(Zemin, KartZemini, 0.5),
                ["Background 0"] = Zemin,
                ["Background -100"] = KenarCubugu,
                ["Background -200"] = Karistir(KenarCubugu, KartKenari, 0.6),
                ["Foreground 100"] = AnaMetin,
                ["Foreground 50"] = IkincilMetin,
                ["Foreground 25"] = Karistir(IkincilMetin, Zemin, 0.5),
                ["Edit Background 0"] = KartZemini,
                ["Edit Background -50"] = Zemin,
                ["Edit Background -100"] = KiremitKartZemini,
                ["Edit Background -200"] = KiremitAcik,
                ["Edit Background -300"] = KenarCubugu,
                ["Edit Foreground 100"] = AnaMetin,
                ["Edit Foreground 50"] = IkincilMetin,
                ["Edit Foreground 25"] = Karistir(IkincilMetin, Zemin, 0.5),
                ["Line 100"] = Karistir(KartKenari, IkincilMetin, 0.4),
                ["Line 50"] = KartKenari,
                ["Line 25"] = KenarCubugu,
                // WXI'nin varsayılan paletinde boş olan bu iki renk, kopyalanmış palette siyah çiziliyordu:
                // metin kutusu kenarı ve beyaz düğmelerin ince kenarı.
                ["Line Gradient 100"] = Karistir(KartKenari, IkincilMetin, 0.4),
                ["Line Gradient 50"] = KartKenari,
                ["Primary Background 100"] = KiremitAcik,
                ["Primary Background 0"] = Kiremit,
                ["Primary Background -100"] = KiremitKoyu,
                ["Primary Background -200"] = Karistir(KiremitKoyu, AnaMetin, 0.3),
                ["Primary Foreground 100"] = KartZemini,
                ["Primary Foreground 25"] = KiremitKartKenari,
                ["Secondary Background 0"] = Kiremit,
                ["Secondary Background -100"] = KiremitKoyu,
                ["Secondary Background -200"] = Karistir(KiremitKoyu, AnaMetin, 0.3),
                ["Secondary Foreground 100"] = KartZemini,
                ["Secondary Foreground 25"] = KiremitKartKenari,
                ["Red"] = Kiremit,
                ["Green"] = Zeytin,
                ["Yellow"] = Bal,
                ["Blue"] = Kiremit,
                ["Black"] = AnaMetin
            };

            var palet = new SvgPalette();
            foreach (var renk in temel.Colors)
                palet.Colors.Add(new SvgColor(renk.Name, degisenler.TryGetValue(renk.Name, out var yeni) ? yeni : renk.Value));

            skin.CustomSvgPalettes.Add(new SvgPaletteKey(skin.CustomSvgPalettes.Count, PaletAdi), palet);
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, PaletAdi);
        }

        // Tüm DevExpress kontrollerinin varsayılan yazı tipi.
        DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = new Font(YaziTipi, 9F);
    }

    private static readonly AlertControl Bildirimci = BildirimKontroluOlustur(4000);

    /// <summary>
    /// Sağ altta açılan bildirim penceresi: metne göre uzayan yükseklik, okunur genişlik ve düz metin
    /// (DevExpress'in varsayılanında metin bağlantı gibi mavi ve altı çizili görünüyor).
    /// </summary>
    public static AlertControl BildirimKontroluOlustur(int sureMs)
    {
        var bildirim = new AlertControl
        {
            AutoFormDelay = sureMs,
            FormShowingEffect = AlertFormShowingEffect.SlideHorizontal,
            AllowHotTrack = false,
            AutoHeight = true,
            ShowPinButton = false
        };
        bildirim.AppearanceCaption.Font = new Font(KalinYaziTipi, 10F);
        bildirim.AppearanceCaption.Options.UseFont = true;
        bildirim.AppearanceText.Font = new Font(YaziTipi, 9F);
        bildirim.AppearanceText.Options.UseFont = true;
        bildirim.GetDesiredAlertFormWidth += (_, e) => e.Width = 400;
        return bildirim;
    }

    private static UserLookAndFeel Gorunum => UserLookAndFeel.Default;

    /// <summary>
    /// Tema rengini gerçek renge çevirir. DXSkinColors değerleri "@Primary" gibi adlandırılmış
    /// renklerdir; özel çizimde kullanmak için temadaki karşılıkları okunur.
    /// </summary>
    public static Color Coz(Color renk)
    {
        if (renk.IsNamedColor && renk.Name.StartsWith('@'))
        {
            var temadaki = CommonSkins.GetSkin(Gorunum).Colors.GetColor(renk.Name[1..]);
            if (!temadaki.IsEmpty && temadaki.A > 0)
                return temadaki;
        }
        return LookAndFeelHelper.GetSystemColor(Gorunum, renk);
    }

    /// <summary>Vurgunun koyu rengi (ilerleme çubuğu, ikon, sayı rozeti, seçili kart çerçevesi).</summary>
    public static Color DolguRengi(Vurgu vurgu) => vurgu switch
    {
        Vurgu.Bilgi or Vurgu.Tehlike => Kiremit,
        Vurgu.Basari => Zeytin,
        Vurgu.Uyari => Bal,
        _ => Gri
    };

    /// <summary>Vurgunun açık tonu (rozet zemini, ikon dairesi).</summary>
    public static Color AcikRenk(Vurgu vurgu) => vurgu switch
    {
        Vurgu.Bilgi or Vurgu.Tehlike => KiremitAcik,
        Vurgu.Basari => ZeytinAcik,
        Vurgu.Uyari => BalAcik,
        _ => GriAcik
    };

    /// <summary>Vurgunun açık zeminde okunur yazı rengi.</summary>
    public static Color YaziRengi(Vurgu vurgu) => vurgu switch
    {
        Vurgu.Uyari => BalYazi,
        Vurgu.Notr => IkincilMetin,
        _ => DolguRengi(vurgu)
    };

    public static Color PencereRengi => KartZemini;
    public static Color MetinRengi => AnaMetin;
    public static Color SolukMetinRengi => IkincilMetin;

    /// <summary>İki rengi karıştırır (oran 0: ilk renk, 1: ikinci renk).</summary>
    public static Color Karistir(Color a, Color b, double oran) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * oran),
        (int)(a.G + (b.G - a.G) * oran),
        (int)(a.B + (b.B - a.B) * oran));

    /// <summary>Düğmeye ikon verir; birincil düğme temanın ana rengiyle dolu çizilir.</summary>
    public static void Dugme(SimpleButton dugme, string ikon, bool birincil = false)
    {
        dugme.ImageOptions.ImageToTextIndent = 6;

        if (!birincil)
        {
            dugme.ImageOptions.SvgImage = Ikon.Al(ikon);
            dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        }
        else
        {
            // Dolu kiremit zeminde ikon beyaz çizilir (temanın renkli ikonu zeminde kaybolur).
            using var ekran = Graphics.FromHwnd(IntPtr.Zero);
            var boyut = (int)Math.Round(18 * ekran.DpiX / 96f);
            dugme.ImageOptions.Image = IkonResmi(ikon, Color.White, new Size(boyut, boyut));
            Birincil(dugme);
        }
    }

    /// <summary>Düğmeyi kiremit zeminli, beyaz yazılı "birincil eylem" düğmesi yapar.</summary>
    public static void Birincil(SimpleButton dugme)
    {
        dugme.Appearance.BackColor = Kiremit;
        dugme.Appearance.ForeColor = KartZemini;
        dugme.Appearance.Font = new Font(KalinYaziTipi, 9F);
        dugme.Appearance.Options.UseBackColor = true;
        dugme.Appearance.Options.UseForeColor = true;
        dugme.Appearance.Options.UseFont = true;
        dugme.AppearanceHovered.BackColor = KiremitKoyu;
        dugme.AppearanceHovered.Options.UseBackColor = true;
        dugme.AppearancePressed.BackColor = KiremitKoyu;
        dugme.AppearancePressed.Options.UseBackColor = true;
    }

    /// <summary>Yalnızca ikonu olan küçük kare düğme; ne yaptığı fareyle üzerine gelince yazar.</summary>
    public static void IkonDugme(SimpleButton dugme, string ikon, string ipucu)
    {
        Dugme(dugme, ikon);
        dugme.Text = string.Empty;
        dugme.ToolTip = ipucu;
        dugme.ImageOptions.ImageToTextAlignment = ImageAlignToText.None;
        dugme.ImageOptions.Location = ImageLocation.MiddleCenter;
    }

    /// <summary>
    /// Tabloyu sade, ferah bir görünüme getirir: yüksek satırlar, dikey çizgi yok,
    /// odak çerçevesi yok. Liste boşken gösterilecek açıklama verilebilir.
    /// </summary>
    public static void Tablo(GridView gorunum, string? bosMetin = null)
    {
        gorunum.RowHeight = 34;
        gorunum.ColumnPanelRowHeight = 34;
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsView.EnableAppearanceEvenRow = false;
        gorunum.FocusRectStyle = DrawFocusRectStyle.None;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.Appearance.HeaderPanel.Font = new Font(KalinYaziTipi, 9F);
        gorunum.Appearance.HeaderPanel.ForeColor = SolukMetinRengi;
        gorunum.Appearance.HeaderPanel.Options.UseFont = true;
        gorunum.Appearance.HeaderPanel.Options.UseForeColor = true;
        gorunum.GridControl.LookAndFeel.UseDefaultLookAndFeel = true;

        if (bosMetin is not null)
            gorunum.CustomDrawEmptyForeground += (_, e) => BosListeCiz(e, bosMetin);
    }

    private static void BosListeCiz(CustomDrawEventArgs e, string metin)
    {
        using var yazi = new Font(YaziTipi, 10F);
        var alan = Rectangle.Inflate(e.Bounds, -24, -24);
        var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Cache.DrawString(metin, yazi, e.Cache.GetSolidBrush(SolukMetinRengi), alan, bicim);
        e.Handled = true;
    }

    /// <summary>Hücreyi, metni renkli yuvarlak bir rozet içinde olacak şekilde çizer.</summary>
    public static void RozetCiz(RowCellCustomDrawEventArgs e, string metin, Vurgu vurgu)
    {
        if (string.IsNullOrEmpty(metin))
            return;

        // Satırın seçili/üzerinde zemini korunsun diye önce hücre metinsiz çizilir.
        e.DisplayText = string.Empty;
        e.DefaultDraw();

        var olcek = Olcek(e.Cache);
        var alan = Rectangle.Inflate(e.Bounds, -(int)(4 * olcek), 0);
        RozetCiz(e.Cache, alan, metin, vurgu, sagaYasla: false);
        e.Handled = true;
    }

    /// <summary>
    /// Verilen alanın içine, dikeyde ortalanmış bir rozet çizer (alanın soluna ya da sağına yaslı).
    /// </summary>
    /// <returns>Rozetin kapladığı alan.</returns>
    public static Rectangle RozetCiz(GraphicsCache cache, Rectangle alan, string metin, Vurgu vurgu, bool sagaYasla)
    {
        using var yazi = new Font(KalinYaziTipi, 8.25F);
        var olcek = Olcek(cache);
        var yaziGenisligi = cache.CalcTextSize(metin, yazi).ToSize().Width;
        var yukseklik = (int)(22 * olcek);
        var genislik = Math.Min(yaziGenisligi + (int)(20 * olcek), alan.Width);
        var rozet = new Rectangle(
            sagaYasla ? alan.Right - genislik : alan.X,
            alan.Y + (alan.Height - yukseklik) / 2,
            genislik,
            yukseklik);

        YuvarlakDoldur(cache, rozet, yukseklik / 2, AcikRenk(vurgu));

        var bicim = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        cache.DrawString(metin, yazi, cache.GetSolidBrush(YaziRengi(vurgu)), rozet, bicim);
        return rozet;
    }

    /// <summary>Dolu renkli, beyaz rakamlı sayı rozeti (menüdeki bildirim sayıları gibi); merkezi verilir.</summary>
    public static void SayiRozetiCiz(GraphicsCache cache, Point merkez, string metin, Vurgu vurgu, bool kucuk = false) =>
        SayiRozetiCiz(cache, merkez, metin, DolguRengi(vurgu), KartZemini, kucuk);

    /// <summary>Sayı rozeti, zemin ve yazı rengi elle verilerek (ör. seçili menü öğesinde beyaz zemin).</summary>
    public static void SayiRozetiCiz(GraphicsCache cache, Point merkez, string metin, Color zemin, Color yaziRengi, bool kucuk = false)
    {
        var olcek = Olcek(cache);
        using var yazi = new Font(KalinYaziTipi, kucuk ? 7F : 8.25F);
        var yukseklik = (int)((kucuk ? 16 : 20) * olcek);
        var genislik = Math.Max(yukseklik, cache.CalcTextSize(metin, yazi).ToSize().Width + (int)(12 * olcek));
        var alan = new Rectangle(merkez.X - genislik / 2, merkez.Y - yukseklik / 2, genislik, yukseklik);

        YuvarlakDoldur(cache, alan, yukseklik / 2, zemin);
        var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        cache.DrawString(metin, yazi, cache.GetSolidBrush(yaziRengi), alan, bicim);
    }

    /// <summary>Yuvarlak uçlu ilerleme çubuğu (oran 0-1).</summary>
    public static void IlerlemeCiz(GraphicsCache cache, Rectangle alan, double oran, Color renk)
    {
        YuvarlakDoldur(cache, alan, alan.Height / 2, KenarCubugu);
        var dolu = (int)Math.Round(alan.Width * Math.Clamp(oran, 0, 1));
        if (dolu > 0)
            YuvarlakDoldur(cache, new Rectangle(alan.X, alan.Y, Math.Max(dolu, alan.Height * 3), alan.Height), alan.Height / 2, renk);
    }

    /// <summary>Ekran ölçeği (100% = 1).</summary>
    public static float Olcek(GraphicsCache cache) => cache.Graphics?.DpiX / 96f ?? 1f;

    /// <summary>Yuvarlak köşeli dolu dikdörtgen (kenar yumuşatmalı).</summary>
    public static void YuvarlakDoldur(GraphicsCache cache, Rectangle alan, int yaricap, Color renk, Color? cerceve = null, float cerceveKalinligi = 1)
    {
        // GraphicsCache'in kendi metotları kullanılır; bazı DevExpress kontrolleri (ör. kenar menüsü)
        // GDI+ Graphics yerine hızlandırılmış çizim kullandığından doğrudan Graphics her zaman yoktur.
        var eskiMod = cache.SmoothingMode;
        cache.SmoothingMode = SmoothingMode.AntiAlias;
        var kose = new CornerRadius(Math.Max(1, Math.Min(yaricap, Math.Min(alan.Width, alan.Height) / 2)));
        cache.FillRoundedRectangle(renk, alan, kose);
        if (cerceve is { } c)
            cache.DrawRoundedRectangle(c, Math.Max(1, (int)Math.Round(cerceveKalinligi)), alan, kose);
        cache.SmoothingMode = eskiMod;
    }

    private static readonly Dictionary<(string, int, int), Image?> IkonOnbellegi = new();

    /// <summary>
    /// <see cref="IkonResmi"/> ile aynı, ama resim önbellekte tutulur; sık çizilen yerlerde (kartlar,
    /// menü) kullanılır. Dönen resim paylaşılır, çağıran tarafından dispose EDİLMEMELİDİR.
    /// </summary>
    public static Image? OnbellekliIkon(string ikon, Color renk, int boyut)
    {
        var anahtar = (ikon, renk.ToArgb(), boyut);
        if (!IkonOnbellegi.TryGetValue(anahtar, out var resim))
        {
            resim = IkonResmi(ikon, renk, new Size(boyut, boyut));
            IkonOnbellegi[anahtar] = resim;
        }
        return resim;
    }

    /// <summary>
    /// Kart görünümü (TileView): kartlar alt alta, pencere genişliğinde; kartların içi özel olarak çizilir.
    /// </summary>
    public static void Kartlar(DevExpress.XtraGrid.Views.Tile.TileView gorunum, int kartYuksekligi, string? bosMetin = null)
    {
        gorunum.OptionsTiles.LayoutMode = DevExpress.XtraGrid.Views.Tile.TileViewLayoutMode.List;
        gorunum.OptionsTiles.Orientation = Orientation.Vertical;
        gorunum.OptionsTiles.ItemSize = new Size(320, kartYuksekligi);
        gorunum.OptionsTiles.IndentBetweenItems = 10;
        gorunum.OptionsTiles.Padding = new Padding(16, 12, 16, 16);
        gorunum.OptionsTiles.ItemPadding = new Padding(0);
        gorunum.OptionsTiles.AllowPressAnimation = false;
        gorunum.OptionsTiles.HighlightFocusedTileStyle = DevExpress.XtraGrid.Views.Tile.HighlightFocusedTileStyle.None;
        gorunum.OptionsTiles.HighlightFocusedTileOnGridLoad = true;
        gorunum.Appearance.EmptySpace.BackColor = Zemin;
        gorunum.Appearance.EmptySpace.Options.UseBackColor = true;

        if (bosMetin is not null)
            gorunum.CustomDrawEmptyForeground += (_, e) => BosListeCiz(e, bosMetin);
    }

    public static GraphicsPath YuvarlakDikdortgen(Rectangle alan, int yaricap)
    {
        var yol = new GraphicsPath();
        var cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height)));
        yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    /// <summary>SVG ikonu verilen renkle, verilen boyutta resme çevirir.</summary>
    public static Image? IkonResmi(string ikon, Color renk, Size boyut)
    {
        if (Ikon.Al(ikon) is not { } svg)
            return null;

        // "icon builder" ikonları birkaç renk sınıfı kullanır; hepsi tek renge boyanır.
        var palet = new SvgPalette();
        foreach (var sinif in new[] { "Black", "White", "Blue", "Red", "Yellow", "Green" })
            palet.Colors.Add(new SvgColor(sinif, renk));

        return SvgBitmap.Create(svg).Render(boyut, palet, DefaultBoolean.Default, DefaultBoolean.Default);
    }

    /// <summary>Ekranın sağ altında birkaç saniye görünen bildirim gösterir.</summary>
    public static void Bildirim(Form? sahip, string baslik, string metin)
    {
        if (sahip is null || sahip.IsDisposed)
            return;

        Bildirimci.Show(sahip, baslik, metin);
    }
}
