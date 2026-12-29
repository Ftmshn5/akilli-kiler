using System.ComponentModel;
using AkilliKiler.Business;
using AkilliKiler.Business.Modeller;
using AkilliKiler.Business.YapayZeka;
using AkilliKiler.Entities.Istisnalar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraSplashScreen;

namespace AkilliKiler.UI.Formlar;

/// <summary>
/// Yapay zekadan kilerdeki malzemelere göre tarif önerisi alma penceresi. Önerilen tarif
/// kaydedilebilir, eksik malzemeleri tek tıkla alışveriş listesine eklenebilir.
/// </summary>
public partial class TarifOneriFormu : DialogTabani
{
    private readonly KilerServisleri? _servisler;
    private readonly HashSet<TarifOnerisi> _kaydedilenler = new();
    private readonly HashSet<TarifOnerisi> _eksikleriEklenenler = new();
    private CancellationTokenSource? _iptal;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public TarifOneriFormu()
    {
        InitializeComponent();

        // Ortak dialog ayarlarının aksine bu pencere büyütülebilir.
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimumSize = new Size(820, 520);

        lblDurum.Appearance.ForeColor = Tema.IkincilMetin;
        lblDurum.Appearance.Options.UseForeColor = true;
        Tema.Dugme(btnOneriAl, Ikon.YapayZeka, birincil: true);
        Tema.Dugme(btnKaydet, Ikon.OnayDaire);
        Tema.Dugme(btnEksikleriEkle, Ikon.Sepet);
        btnKaydet.Appearance.Options.UseFont = false;
        Tema.Tablo(gridViewOneriler, "Tercihinizi yazıp \"Öneri al\" düğmesine basın.\nKilerinizdeki malzemelere göre tarifler önerilecek.");
        Tema.Tablo(gridViewMalzemeler);

        DetayiGoster();
    }

    public TarifOneriFormu(KilerServisleri servisler) : this()
    {
        _servisler = servisler;

        _saglayiciYukleniyor = true;
        foreach (var saglayici in servisler.Oneri.Saglayicilar)
            cmbSaglayici.Properties.Items.Add(saglayici);
        cmbSaglayici.SelectedItem = servisler.Oneri.SeciliSaglayici;
        _saglayiciYukleniyor = false;

        Shown += (_, _) =>
        {
            // Kullanıcı tercihini yazarken model kiler listesini arka planda okur (ön ısıtma).
            _ = servisler.Oneri.OnIsitAsync();

            // Ayarlardaki sağlayıcı kullanılamadıysa (ör. Claude seçili ama anahtar yok) bir kez söylenir.
            if (servisler.Oneri.AyarUyarisi is { } uyari)
            {
                Mesaj.Uyari(this, uyari, "Yapay zeka ayarı");
                servisler.Oneri.AyarUyarisiGosterildi();
            }
        };
    }

    private bool _saglayiciYukleniyor;

    /// <summary>
    /// Kullanıcı sağlayıcı değiştirir. Kullanıma hazır olmayan sağlayıcı (anahtarı olmayan Claude)
    /// seçilemez: uyarı gösterilir ve önceki seçime dönülür.
    /// </summary>
    private void CmbSaglayici_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_saglayiciYukleniyor || _servisler is null || cmbSaglayici.SelectedItem is not ITarifOneriServisi secilen)
            return;

        try
        {
            _servisler.Oneri.SaglayiciSec(secilen);
        }
        catch (YapilandirmaException ex)
        {
            _saglayiciYukleniyor = true;
            cmbSaglayici.SelectedItem = _servisler.Oneri.SeciliSaglayici;
            _saglayiciYukleniyor = false;
            Mesaj.Uyari(this, ex.Message, "Sağlayıcı seçilemedi");
        }
    }

    /// <summary>İstek sürerken öneri alanının üstünde dönen bekleme göstergesi ve geçen süre.</summary>
    private IOverlaySplashScreenHandle? _bekleme;
    private readonly System.Windows.Forms.Timer _sayac = new() { Interval = 1000 };
    private DateTime _baslangic;
    private int _uretilenKarakter;

    /// <summary>Yeniden deneme gibi özel aşamada gösterilen metin (ör. "Tarif kontrol ediliyor, yeniden deneniyor (2/3)").</summary>
    private string? _ozelDurum;

    private void BeklemeyiBaslat()
    {
        _bekleme = SplashScreenManager.ShowOverlayForm(bolme);
        _baslangic = DateTime.Now;
        _uretilenKarakter = 0;
        _ozelDurum = null;
        _sayac.Tick -= Sayac_Tick;
        _sayac.Tick += Sayac_Tick;
        Sayac_Tick(null, EventArgs.Empty);
        _sayac.Start();
    }

    private void BeklemeyiBitir()
    {
        _sayac.Stop();
        if (_bekleme is not null)
        {
            SplashScreenManager.CloseOverlayForm(_bekleme);
            _bekleme = null;
        }
    }

    private void Sayac_Tick(object? sender, EventArgs e)
    {
        var gecen = DateTime.Now - _baslangic;
        var sure = gecen.TotalMinutes >= 1 ? $"{(int)gecen.TotalMinutes} dk {gecen.Seconds} sn" : $"{gecen.Seconds} sn";
        var saglayici = _servisler?.Oneri.SeciliSaglayici.Ad ?? "Yapay zeka";

        var gelen = _gelenler.Count;
        // Yeniden denemede özel durum metni gösterilir; model yazmaya başlayınca normal aşama metnine dönülür.
        var asama = _uretilenKarakter == 0
            ? "kiler listesini okuyor"
            : gelen == 0
                ? $"ilk tarifi yazıyor ({_uretilenKarakter:N0} karakter)"
                : $"{gelen}/{_istenenSayi} tarif hazır, sıradakini yazıyor ({_uretilenKarakter:N0} karakter)";
        var ipucu = gelen > 0
            ? "Hazır tarifi şimdiden inceleyip kaydedebilirsiniz."
            : "\"Vazgeç\" ile iptal edebilirsiniz.";
        lblDurum.Text = _ozelDurum is not null && _uretilenKarakter == 0
            ? $"{_ozelDurum}... {sure}  •  {ipucu}"
            : $"{saglayici} {asama}... {sure}  •  {ipucu}";
    }

    /// <summary>Pencere açıkken en az bir tarif kaydedildiyse true (tarif listesi yenilenmeli).</summary>
    public bool TarifKaydedildi => _kaydedilenler.Count > 0;

    private TarifOnerisi? SeciliOneri => gridViewOneriler.GetFocusedRow() as TarifOnerisi;

    private async void BtnOneriAl_Click(object sender, EventArgs e)
    {
        if (_servisler is null)
            return;

        // İstek sürerken düğme "Vazgeç" olarak çalışır.
        if (_iptal is not null)
        {
            _iptal.Cancel();
            return;
        }

        _iptal = new CancellationTokenSource();
        _istenenSayi = (int)spnTarifSayisi.Value;
        btnOneriAl.Text = "Vazgeç";
        txtIstek.Enabled = false;
        spnTarifSayisi.Enabled = false;
        cmbSaglayici.Enabled = false;
        _gelenler = new BindingList<TarifOnerisi>();
        gridOneriler.DataSource = _gelenler;
        DetayiGoster();
        BeklemeyiBaslat();

        List<TarifOnerisi>? oneriler = null;
        Exception? hata = null;
        try
        {
            // Progress<T> bildirimi arayüz iş parçacığına taşır. Yazımı biten her tarif hemen listeye eklenir.
            var ilerleme = new Progress<OneriIlerlemesi>(p =>
            {
                _uretilenKarakter = p.UretilenKarakter;
                _ozelDurum = p.Durum ?? _ozelDurum;
                if (p.YeniTarif is { } yeni && !IsDisposed)
                    TarifGeldi(yeni);
            });
            oneriler = await _servisler.Oneri.OnerileriAlAsync(_istenenSayi, txtIstek.Text, ilerleme, _iptal.Token);
        }
        catch (OperationCanceledException)
        {
            // Kullanıcı vazgeçti ya da pencereyi kapattı.
        }
        catch (Exception ex)
        {
            hata = ex;
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
        }

        // İstek sürerken pencere kapatıldıysa gösterilecek bir şey yok.
        if (IsDisposed)
            return;

        BeklemeyiBitir();
        btnOneriAl.Text = "Öneri al";
        txtIstek.Enabled = true;
        spnTarifSayisi.Enabled = true;
        cmbSaglayici.Enabled = true;

        if (oneriler is not null)
        {
            // Akış sırasında gelenlerle aynı nesneler; yalnızca sonradan doğrulananlar eklenir.
            foreach (var oneri in oneriler.Where(o => !_gelenler.Contains(o)))
                _gelenler.Add(oneri);

            var pisirilebilir = oneriler.Count(o => o.PisirilebilirMi);
            lblDurum.Text = $"{oneriler.Count} tarif önerildi; {pisirilebilir} tanesi şu anki stokla hemen yapılabilir. " +
                            "Son kullanma tarihi yaklaşan malzemeler önceliklendirildi.";
        }
        else if (hata is null)
        {
            lblDurum.Text = _gelenler.Count > 0
                ? $"İstek durduruldu; o ana kadar gelen {_gelenler.Count} tarif listede."
                : "İstek iptal edildi.";
        }
        else
        {
            lblDurum.Text = string.Empty;
        }

        if (gridViewOneriler.FocusedRowHandle < 0)
            gridViewOneriler.MoveFirst();
        gridViewOneriler.BestFitColumns();

        DetayiGoster();

        if (hata is not null)
            Mesaj.Hata(this, hata);
    }

    private void DetayiGoster()
    {
        var oneri = SeciliOneri;

        memoHazirlanis.Text = oneri is null
            ? string.Empty
            : $"Neden önerildi: {oneri.Neden}{Environment.NewLine}{Environment.NewLine}{HazirlanisBicimleyici.Numarala(oneri.Tarif.Aciklama)}";
        gridMalzemeler.DataSource = oneri?.Ozet.Malzemeler;
        gridViewMalzemeler.BestFitColumns();
        grpMalzemeler.Text = oneri is null
            ? "Malzemeler"
            : $"Malzemeler – {oneri.Porsiyon} porsiyon, {oneri.HazirlamaSuresiDk} dakika";

        // Gelen tarif, diğerleri hâlâ yazılırken de kaydedilebilir.
        var kaydedildi = oneri is not null && _kaydedilenler.Contains(oneri);
        btnKaydet.Enabled = oneri is not null && !kaydedildi;
        btnKaydet.Text = kaydedildi ? "Kaydedildi ✓" : "Tariflerime kaydet";
        btnEksikleriEkle.Enabled = oneri is { PisirilebilirMi: false } && !_eksikleriEklenenler.Contains(oneri);
    }

    private BindingList<TarifOnerisi> _gelenler = new();
    private int _istenenSayi;

    /// <summary>Yazımı biten tarif listeye eklenir; ilki gelince bekleme katmanı kalkar ki okunabilsin.</summary>
    private void TarifGeldi(TarifOnerisi oneri)
    {
        if (_gelenler.Contains(oneri))
            return;

        _gelenler.Add(oneri);
        gridViewOneriler.BestFitColumns(); // Tarif adı ve sütun başlıkları kesilmesin.
        if (_gelenler.Count == 1)
        {
            if (_bekleme is not null)
            {
                SplashScreenManager.CloseOverlayForm(_bekleme);
                _bekleme = null;
            }
            gridViewOneriler.MoveFirst();
        }
        DetayiGoster();
    }

    private void GridViewOneriler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) =>
        DetayiGoster();

    private async void BtnKaydet_Click(object sender, EventArgs e)
    {
        if (_servisler is null || SeciliOneri is not { } oneri || _kaydedilenler.Contains(oneri))
            return;

        if (await CalistirAsync(() => _servisler.Tarif.EkleAsync(oneri.Tarif)))
        {
            _kaydedilenler.Add(oneri);
            lblDurum.Text = $"✓ '{oneri.Ad}' tariflerinize kaydedildi (kaynak: Yapay zeka).";
        }
        DetayiGoster();
    }

    private async void BtnEksikleriEkle_Click(object sender, EventArgs e)
    {
        if (_servisler is null || SeciliOneri is not { } oneri || _eksikleriEklenenler.Contains(oneri))
            return;

        EksikEklemeSonucu? sonuc = null;
        if (await CalistirAsync(async () => sonuc = await _servisler.Alisveris.EksikleriEkleAsync(oneri.Ozet.Eksikler)))
        {
            _eksikleriEklenenler.Add(oneri);
            lblDurum.Text = $"✓ '{oneri.Ad}' için alışveriş listesi güncellendi: {sonuc!.Metin}.";
        }
        DetayiGoster();
    }

    private void TarifOneriFormu_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        BeklemeyiBitir();
        _sayac.Dispose();
    }

    private void GridViewOneriler_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column != colDurum || gridViewOneriler.GetRow(e.RowHandle) is not TarifOnerisi oneri)
            return;

        Tema.RozetCiz(e, oneri.DurumMetni, oneri.PisirilebilirMi ? Vurgu.Basari : Vurgu.Uyari);
    }

    private void GridViewMalzemeler_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column != colMalzemeDurum || gridViewMalzemeler.GetRow(e.RowHandle) is not TarifMalzemeOzeti malzeme)
            return;

        Tema.RozetCiz(e, malzeme.DurumMetni, malzeme.YeterliMi ? Vurgu.Basari : Vurgu.Tehlike);
    }
}
