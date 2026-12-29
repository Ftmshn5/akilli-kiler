using AkilliKiler.Business.Modeller;
using AkilliKiler.Business.YapayZeka;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities;
using AkilliKiler.Entities.Enumlar;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business;

/// <summary>
/// Yapay zekadan kilerdeki malzemelere göre tarif önerisi alır. Stok listesini hazırlar,
/// yapay zekanın yanıtını doğrular ve kaydedilmeye hazır <see cref="Tarif"/> nesnelerine çevirir.
/// </summary>
public class OneriServisi : ServisTabani
{
    public const int EnAzTarifSayisi = 1;
    public const int EnFazlaTarifSayisi = 5;
    public const int IstekEnFazlaUzunluk = 300;

    /// <summary>Doğrulamadan geçemeyen yanıt için toplam deneme sayısı (ilk istek + 2 yeniden deneme).</summary>
    public const int EnFazlaDeneme = 3;

    /// <summary>Veritabanındaki Tarif.Aciklama sütununun uzunluk sınırı.</summary>
    private const int HazirlanisEnFazlaUzunluk = 4000;

    private ITarifOneriServisi _yapayZeka;

    public OneriServisi(IVeriBirimiFabrikasi fabrika, SaglayiciSecenekleri secenekler) : base(fabrika)
    {
        Saglayicilar = secenekler.Saglayicilar;
        _yapayZeka = secenekler.Varsayilan;
        AyarUyarisi = secenekler.Uyari;
    }

    /// <summary>Tek bir sağlayıcıyla (ör. testlerde) çalışan servis.</summary>
    public OneriServisi(IVeriBirimiFabrikasi fabrika, ITarifOneriServisi yapayZeka)
        : this(fabrika, new SaglayiciSecenekleri([yapayZeka], yapayZeka, null))
    {
    }

    /// <summary>Seçilebilecek yapay zeka sağlayıcıları.</summary>
    public IReadOnlyList<ITarifOneriServisi> Saglayicilar { get; }

    /// <summary>Öneri isteklerinde kullanılan sağlayıcı.</summary>
    public ITarifOneriServisi SeciliSaglayici => _yapayZeka;

    /// <summary>Ayarlardaki seçim kullanılamadıysa açıklaması; kullanıcıya bir kez gösterilip <see cref="AyarUyarisiGosterildi"/> çağrılır.</summary>
    public string? AyarUyarisi { get; private set; }

    public void AyarUyarisiGosterildi() => AyarUyarisi = null;

    /// <summary>Öneri için kullanılacak sağlayıcıyı değiştirir.</summary>
    /// <exception cref="YapilandirmaException">Sağlayıcı kullanıma hazır değilse (ör. Claude için API anahtarı yoksa).</exception>
    public void SaglayiciSec(ITarifOneriServisi saglayici)
    {
        if (!Saglayicilar.Contains(saglayici))
            throw new ArgumentException("Bilinmeyen yapay zeka sağlayıcısı.", nameof(saglayici));
        if (!saglayici.HazirMi)
            throw new YapilandirmaException(saglayici.HazirDegilAciklamasi);

        _yapayZeka = saglayici;
    }

    /// <summary>Seçili sağlayıcı kullanılabilir mi.</summary>
    public bool KullanilabilirMi => _yapayZeka.HazirMi;

    /// <summary>Yapay zeka kullanılamıyorsa kullanıcıya gösterilecek açıklama.</summary>
    public string KullanilamamaNedeni => _yapayZeka.HazirDegilAciklamasi;

    /// <summary>
    /// Kilerdeki malzemeler (SKT bilgisiyle) yapay zekaya gönderilir; SKT'si yaklaşanlar önceliklendirilir.
    /// Dönen tariflerde kilerde olmayan malzemeler ayıklanır, her tarif şu anki stokla karşılaştırılır.
    /// </summary>
    /// <param name="kullaniciIstegi">İsteğe bağlı tercih (ör. "vejetaryen, 30 dakikadan kısa").</param>
    /// <param name="ilerleme">
    /// Yapay zekanın o ana kadar ürettiği karakter sayısı ve (akışlı sağlayıcılarda) yazımı biten her
    /// tarif, hepsinin bitmesi beklenmeden bildirilir. Dönen listede aynı nesneler bulunur.
    /// </param>
    public async Task<List<TarifOnerisi>> OnerileriAlAsync(
        int tarifSayisi, string? kullaniciIstegi, IProgress<OneriIlerlemesi>? ilerleme = null, CancellationToken iptal = default)
    {
        if (!_yapayZeka.HazirMi)
            throw new YapilandirmaException(_yapayZeka.HazirDegilAciklamasi);

        if (tarifSayisi is < EnAzTarifSayisi or > EnFazlaTarifSayisi)
            throw new DogrulamaException("Tarif sayısı",
                $"Tarif sayısı {EnAzTarifSayisi} ile {EnFazlaTarifSayisi} arasında olmalıdır.");

        var istek = string.IsNullOrWhiteSpace(kullaniciIstegi) ? null : kullaniciIstegi.Trim();
        if (istek?.Length > IstekEnFazlaUzunluk)
            throw new DogrulamaException("İstek", $"İstek en fazla {IstekEnFazlaUzunluk} karakter olabilir.");

        var kiler = await KilerVerisiAsync(iptal);
        if (!kiler.Miktarlar.Values.Any(m => m > 0))
            throw new DogrulamaException("Kiler",
                "Kilerde kullanılabilir (son kullanma tarihi geçmemiş) malzeme yok. Öneri almadan önce stok ekleyin.");

        // Ön ısıtma sürüyorsa bitmesi beklenir: kiler listesi o zaman önbellekte olur ve model
        // doğrudan yazmaya başlar. Beklemeden gönderilen istek listeyi baştan okumak zorunda kalır.
        if (_onIsitma is { IsCompleted: false } onIsitma)
            await onIsitma.WaitAsync(iptal);

        // Aynı adla birden fazla gelen öneri (küçük modellerde olabiliyor) tek gösterilir.
        var gosterilenler = new Dictionary<string, TarifOnerisi>();
        var reddedilenler = new HashSet<string>();
        var aktarici = ilerleme is null ? null : new AnindaIlerleme<SaglayiciIlerlemesi>(p =>
        {
            TarifOnerisi? yeni = null;
            if (p.TamamlananTarif is { } ham && Donustur(ham, kiler.Sozluk, kiler.Miktarlar, kiler.SktGecmisMiktarlar, reddedilenler) is { } oneri
                && gosterilenler.TryAdd(AdAnahtari(oneri.Ad), oneri))
                yeni = oneri;
            ilerleme.Report(new OneriIlerlemesi(p.UretilenKarakter, yeni));
        });

        // Akış sırasında gösterilen tarifler aynı nesneler olarak listede kalır (arayüz onları kaydetmiş olabilir).
        var oneriler = new List<TarifOnerisi>();
        var eklenenler = new HashSet<string>();
        string? duzeltme = null;
        var sonReddedilenler = new List<string>();

        // Doğrulayıcı (TarifDogrulayici) bir tarifi reddederse, ret sebebi modele geri verilip en fazla
        // EnFazlaDeneme - 1 kez daha istenir; yalnızca eksik kalan tarif sayısı kadar.
        for (var deneme = 1; deneme <= EnFazlaDeneme; deneme++)
        {
            reddedilenler.Clear();
            var kalan = tarifSayisi - oneriler.Count;
            if (deneme > 1)
                ilerleme?.Report(new OneriIlerlemesi(0, null,
                    $"Tarif kontrol ediliyor, yeniden deneniyor ({deneme}/{EnFazlaDeneme})"));

            var hamOneriler = await _yapayZeka.OnerileriAlAsync(
                kiler.Istek(kalan, istek, duzeltme, deneme), aktarici, iptal);

            foreach (var ham in hamOneriler)
            {
                var anahtar = AdAnahtari(ham.Ad ?? string.Empty);
                var oneri = gosterilenler.GetValueOrDefault(anahtar) ?? Donustur(ham, kiler.Sozluk, kiler.Miktarlar, kiler.SktGecmisMiktarlar, reddedilenler);
                if (oneri is not null && eklenenler.Add(AdAnahtari(oneri.Ad)))
                    oneriler.Add(oneri);
            }

            sonReddedilenler = reddedilenler.ToList();
            if (sonReddedilenler.Count == 0 || oneriler.Count >= tarifSayisi)
                break;

            duzeltme = string.Join("\n", sonReddedilenler.Select(r => "- " + r));
        }

        if (oneriler.Count == 0 && sonReddedilenler.Count > 0)
            throw new YapayZekaException(
                $"Yapay zekanın önerdiği tarifler {EnFazlaDeneme} denemede de makul olmayan miktarlar içerdiği için gösterilmedi. " +
                $"{sonReddedilenler.First()} Lütfen tekrar deneyin.");

        if (oneriler.Count == 0)
            throw new YapayZekaException(
                "Yapay zeka kullanılabilir bir tarif üretemedi (tarifler kilerinizdeki malzemelerle eşleşmedi ya da " +
                "metin bozuk geldi). Lütfen tekrar deneyin.");

        return oneriler;
    }

    private Task? _onIsitma;

    /// <summary>
    /// Öneri penceresi açılınca çağrılır: kiler listesi seçili sağlayıcıya önceden okutulur
    /// (yerel modelde 1,5-2 dakikalık okuma, kullanıcı tercihini yazarken biter). Hata olursa sessizce geçilir;
    /// asıl istek gerekirse kendi anlaşılır hata mesajını verir.
    /// </summary>
    public Task OnIsitAsync()
    {
        if (!_yapayZeka.HazirMi || _onIsitma is { IsCompleted: false })
            return _onIsitma ?? Task.CompletedTask;

        var saglayici = _yapayZeka;
        _onIsitma = Task.Run(async () =>
        {
            try
            {
                var kiler = await KilerVerisiAsync(CancellationToken.None);
                await saglayici.OnIsitAsync(kiler.Istek(VarsayilanTarifSayisi, null));
            }
            catch (Exception)
            {
                // Ön ısıtma yalnızca hızlandırma amaçlıdır; başarısız olması bir şeyi bozmaz.
            }
        });
        return _onIsitma;
    }

    public const int VarsayilanTarifSayisi = 1;

    private static string AdAnahtari(string ad) => ad.Trim().ToLower(new System.Globalization.CultureInfo("tr-TR"));

    private sealed record KilerVerisi(
        DateOnly Bugun,
        List<KilerKalemi> Kalemler,
        IReadOnlyDictionary<int, Malzeme> Sozluk,
        IReadOnlyDictionary<int, decimal> Miktarlar,
        IReadOnlyDictionary<int, decimal> SktGecmisMiktarlar)
    {
        public OneriIstegi Istek(int tarifSayisi, string? kullaniciIstegi, string? duzeltme = null, int deneme = 1) =>
            new(Bugun, Kalemler, tarifSayisi, kullaniciIstegi, duzeltme, deneme);
    }

    private async Task<KilerVerisi> KilerVerisiAsync(CancellationToken iptal)
    {
        var bugun = Bugun;
        var (malzemeler, miktarlar, sktGecmis) = await CalistirAsync(async vb =>
            (await vb.Malzemeler.TumunuGetirAsync(iptal),
             await vb.StokPartileri.KullanilabilirMiktarlariGetirAsync(bugun, iptal),
             await vb.StokPartileri.SktGecmisMiktarlariGetirAsync(bugun, iptal)));

        var kalemler = malzemeler
            .Select(m => KilerKalemiOlustur(m, miktarlar.GetValueOrDefault(m.Id), bugun))
            .ToList();
        return new KilerVerisi(bugun, kalemler, malzemeler.ToDictionary(m => m.Id), miktarlar, sktGecmis);
    }

    /// <summary>
    /// Bildirimi aynı anda, çağıranın iş parçacığında işleyen IProgress. (Progress&lt;T&gt; bildirimleri
    /// sonradan ve sırasız işleyebilir; burada tarifler sırayla ve sonuç listesinden önce işlenmelidir.)
    /// </summary>
    private sealed class AnindaIlerleme<T>(Action<T> islem) : IProgress<T>
    {
        public void Report(T deger) => islem(deger);
    }

    private static KilerKalemi KilerKalemiOlustur(Malzeme malzeme, decimal kullanilabilirMiktar, DateOnly bugun)
    {
        var enYakinSkt = malzeme.Partiler
            .Where(p => p.Miktar > 0 && p.SonKullanmaTarihi >= bugun)
            .Min(p => p.SonKullanmaTarihi);

        return new KilerKalemi(
            malzeme.Id,
            malzeme.Ad,
            malzeme.Kategori.Ad,
            malzeme.Birim.Kisaltma(),
            kullanilabilirMiktar,
            enYakinSkt,
            enYakinSkt?.DayNumber - bugun.DayNumber);
    }

    /// <summary>
    /// Ham öneriyi tarife çevirir. Kilerde olmayan malzemeler ve geçersiz miktarlar ayıklanır;
    /// aynı malzeme birden fazla kez geçiyorsa miktarları toplanır. Miktarları makul olmayan tarifler
    /// (bkz. <see cref="TarifDogrulayici"/>) reddedilir ve nedeni <paramref name="reddedilenler"/>'e yazılır.
    /// Kullanılamayan öneri için null döner.
    /// </summary>
    private static TarifOnerisi? Donustur(
        HamTarifOnerisi ham,
        IReadOnlyDictionary<int, Malzeme> malzemeler,
        IReadOnlyDictionary<int, decimal> miktarlar,
        IReadOnlyDictionary<int, decimal> sktGecmisMiktarlar,
        ISet<string> reddedilenler)
    {
        var satirlar = (ham.Malzemeler ?? [])
            .Where(s => s.Miktar > 0 && malzemeler.ContainsKey(s.MalzemeId))
            .GroupBy(s => s.MalzemeId)
            .Select(g => (MalzemeId: g.Key, Miktar: Math.Round(g.Sum(s => s.Miktar), 3)))
            .ToList();

        // Ad ya da açıklama başka bir alfabeye kaymışsa öneri gösterilmez; hazırlanışta kaymışsa
        // metin son temiz adımda kesilir (MetinDenetimi).
        if (satirlar.Count == 0 || MetinDenetimi.YabanciYaziVarMi(ham.Ad) || MetinDenetimi.YabanciYaziVarMi(ham.Neden))
            return null;

        var hazirlanis = MetinDenetimi.HazirlanisiTemizle(ham.Hazirlanis);
        if (hazirlanis is null || hazirlanis.Length > HazirlanisEnFazlaUzunluk)
            return null;

        try
        {
            var tarif = new Tarif
            {
                Ad = ham.Ad,
                Aciklama = hazirlanis,
                HazirlamaSuresiDk = ham.HazirlamaSuresiDk,
                Porsiyon = ham.Porsiyon,
                Kaynak = TarifKaynagi.YapayZeka
            };
            foreach (var (malzemeId, miktar) in satirlar)
                tarif.Malzemeler.Add(new TarifMalzeme { MalzemeId = malzemeId, Malzeme = malzemeler[malzemeId], Miktar = miktar });

            if (TarifDogrulayici.Dogrula(tarif) is { } red)
            {
                reddedilenler.Add(red);
                return null;
            }

            return new TarifOnerisi(tarif, TarifOzeti.Olustur(tarif, miktarlar, sktGecmisMiktarlar), ham.Neden?.Trim() ?? string.Empty);
        }
        catch (DogrulamaException)
        {
            // Boş ad, sıfır porsiyon gibi geçersiz değerler içeren öneri gösterilmez.
            return null;
        }
    }
}
