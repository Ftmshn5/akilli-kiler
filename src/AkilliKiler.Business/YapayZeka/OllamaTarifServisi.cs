using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business.YapayZeka;

/// <summary>
/// Bilgisayarda yerel çalışan Ollama ile tarif önerisi alır (/api/chat, HttpClient ile).
/// "format" alanına JSON şeması verilir; Ollama modelin çıktısını bu şemaya uymaya zorlar.
/// Yanıt akış hâlinde okunur: model yazdıkça ilerleme bildirilir ve uzun süren üretim
/// "hiç ses gelmezse" zaman aşımına uğrar. İnternet ve API anahtarı gerekmez.
/// </summary>
public sealed class OllamaTarifServisi : TarifOneriServisiTabani
{
    public const string VarsayilanAdres = "http://localhost:11434";
    public const string VarsayilanModel = "qwen2.5:7b";

    /// <summary>İlk istekte düşük sıcaklık: kurallara sadık yanıt (ön ısıtma ile aynı olmalı).</summary>
    private const double IlkDenemeSicakligi = 0.2;

    /// <summary>
    /// Yeniden denemede 0,3: hâlâ düşük (kurala sadık), ama 0,2'deki yanıtı aynen tekrarlamasın diye biraz daha esnek.
    /// </summary>
    private const double YenidenDenemeSicakligi = 0.3;

    /// <summary>
    /// Yanıt parça parça okunduğu için tek bir sabit süre yerine üç sınır vardır. İlk parça,
    /// modelin belleğe yüklenmesini ve kiler listesini okumasını beklediği için en uzun sınırdır.
    /// </summary>
    private static readonly TimeSpan IlkParcaSiniri = TimeSpan.FromMinutes(6);
    private static readonly TimeSpan SessizlikSiniri = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan ToplamSinir = TimeSpan.FromMinutes(20);

    // Süreler yukarıdaki sınırlarla yönetildiği için HttpClient'ın kendi zaman aşımı kapalıdır.
    private static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };

    private readonly Uri _adres;
    private readonly string _model;

    /// <exception cref="YapilandirmaException">Adres geçerli bir http(s) adresi değilse.</exception>
    public OllamaTarifServisi(string? adres = null, string? model = null)
    {
        var metin = string.IsNullOrWhiteSpace(adres) ? VarsayilanAdres : adres.Trim();
        if (!Uri.TryCreate(metin.TrimEnd('/') + "/", UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
            throw new YapilandirmaException($"\"YapayZeka:Ollama:Adres\" ayarı geçerli bir adres değil: '{metin}'. Örnek: {VarsayilanAdres}");

        _adres = uri;
        _model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();
    }

    public override YapayZekaSaglayici Saglayici => YapayZekaSaglayici.Ollama;

    public override string Ad => $"Ollama – {_model} (yerel)";

    /// <summary>Ayar gerekmez; Ollama'nın çalışıp çalışmadığı istek anında anlaşılır.</summary>
    public override bool HazirMi => true;

    public override string HazirDegilAciklamasi => string.Empty;

    public override string ToString() => Ad;

    /// <summary>
    /// Ollama şemadaki kısıtları üretim sırasında zorunlu kılar: tam istenen sayıda tarif üretilir
    /// ve metinler uzunluk sınırını aşamaz. Bu, yavaş bilgisayarlarda bekleme süresine de üst sınır koyar.
    /// </summary>
    protected override JsonNode SemaOlustur(OneriIstegi istek)
    {
        var sema = base.SemaOlustur(istek);
        var tarifler = sema["properties"]!["tarifler"]!;
        tarifler["minItems"] = istek.TarifSayisi;
        tarifler["maxItems"] = istek.TarifSayisi;

        var alanlar = tarifler["items"]!["properties"]!;
        alanlar["ad"]!["maxLength"] = 60;
        alanlar["neden"]!["maxLength"] = 120;
        alanlar["hazirlanis"]!["minItems"] = 2;
        alanlar["hazirlanis"]!["maxItems"] = 5;
        alanlar["hazirlanis"]!["items"]!["maxLength"] = 110;
        alanlar["malzemeler"]!["minItems"] = 1;
        alanlar["malzemeler"]!["maxItems"] = 8;
        return sema;
    }

    /// <summary>
    /// /api/chat gövdesi. Ön ısıtma ile asıl istek aynı model seçeneklerini kullanmalıdır:
    /// örneğin num_ctx farklı olursa Ollama modeli yeniden yükler ve önbellek boşa gider.
    /// </summary>
    private JsonObject GovdeOlustur(string sistemTalimati, string kullaniciMesaji, int enFazlaToken, bool akis, JsonNode? sema, double sicaklik = IlkDenemeSicakligi)
    {
        var govde = new JsonObject
        {
            ["model"] = _model,
            ["stream"] = akis,
            ["messages"] = new JsonArray(
                new JsonObject { ["role"] = "system", ["content"] = sistemTalimati },
                new JsonObject { ["role"] = "user", ["content"] = kullaniciMesaji }),
            ["options"] = new JsonObject
            {
                // Düşük sıcaklık: kurallara daha sadık yanıt; Qwen modellerinin araya Çince
                // karıştırma eğilimini de azaltır.
                ["temperature"] = sicaklik,
                ["top_p"] = 0.8,
                // Kiler listesi + birkaç tarif için varsayılan bağlam penceresi dar kalabiliyor.
                ["num_ctx"] = 6144,
                ["num_predict"] = enFazlaToken
            },
            // Model ve okuduğu kiler listesi bellekte kalsın; art arda isteklerde yeniden okunmasın.
            ["keep_alive"] = "30m"
        };
        if (sema is not null)
            govde["format"] = sema;
        return govde;
    }

    /// <summary>
    /// Ön ısıtma: aynı talimat ve kiler listesiyle tek token'lık bir istek gönderilir. Ollama modeli
    /// belleğe yükler ve bu metni önbelleğe alır; ölçümlere göre bu bilgisayarda asıl istekteki
    /// 1,5-2 dakikalık okuma süresi 1 saniyenin altına iner.
    /// </summary>
    protected override async Task OnIsitmaGonderAsync(string sistemTalimati, string kullaniciMesajiBasi, CancellationToken iptal)
    {
        var govde = GovdeOlustur(sistemTalimati, kullaniciMesajiBasi, enFazlaToken: 1, akis: false, sema: null);
        using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sure.CancelAfter(ToplamSinir);

        using var istek = new HttpRequestMessage(HttpMethod.Post, new Uri(_adres, "api/chat"))
        {
            Content = new StringContent(govde.ToJsonString(JsonAyarlari), Encoding.UTF8, "application/json")
        };
        using var yanit = await Http.SendAsync(istek, sure.Token);
        // Sonuç kullanılmaz; yalnızca isteğin bitmesi beklenir (hata da olsa asıl istek kendi mesajını verir).
        await yanit.Content.ReadAsStringAsync(sure.Token);
    }

    protected override async Task<string> JsonYanitAlAsync(
        string sistemTalimati, string kullaniciMesaji, JsonNode sema, IProgress<SaglayiciIlerlemesi>? ilerleme,
        CancellationToken iptal, bool yenidenDeneme)
    {
        var govde = GovdeOlustur(sistemTalimati, kullaniciMesaji, enFazlaToken: 3072, akis: true, sema,
            yenidenDeneme ? YenidenDenemeSicakligi : IlkDenemeSicakligi);

        using var istek = new HttpRequestMessage(HttpMethod.Post, new Uri(_adres, "api/chat"))
        {
            Content = new StringContent(govde.ToJsonString(JsonAyarlari), Encoding.UTF8, "application/json")
        };
        var tarifOkuyucu = ArtimliOkuyucuOlustur();

        using var sessizlik = new CancellationTokenSource(IlkParcaSiniri);
        using var toplam = new CancellationTokenSource(ToplamSinir);
        using var birlesik = CancellationTokenSource.CreateLinkedTokenSource(iptal, sessizlik.Token, toplam.Token);
        var ilkParcaGeldi = false;

        try
        {
            using var yanit = await Http.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, birlesik.Token);
            if (!yanit.IsSuccessStatusCode)
                throw HatayiCevir(yanit.StatusCode, await yanit.Content.ReadAsStringAsync(birlesik.Token));

            await using var akis = await yanit.Content.ReadAsStreamAsync(birlesik.Token);
            using var okuyucu = new StreamReader(akis, Encoding.UTF8);
            var metin = new StringBuilder();

            // Her satır bir JSON parçasıdır: {"message":{"content":"..."},"done":false} ... {"done":true,"done_reason":"stop"}
            while (await okuyucu.ReadLineAsync(birlesik.Token) is { } satir)
            {
                if (string.IsNullOrWhiteSpace(satir))
                    continue;

                ilkParcaGeldi = true;
                sessizlik.CancelAfter(SessizlikSiniri);

                if (ParcayiIsle(satir, metin))
                    break;

                if (ilerleme is null)
                    continue;

                // Yazımı biten tarifler hemen bildirilir; kullanıcı ilkini okurken diğerleri yazılır.
                var yeniler = tarifOkuyucu.YenileriAl(metin.ToString());
                if (yeniler.Count == 0)
                    ilerleme.Report(new SaglayiciIlerlemesi(metin.Length));
                foreach (var tarif in yeniler)
                    ilerleme.Report(new SaglayiciIlerlemesi(metin.Length, tarif));
            }

            if (metin.Length == 0)
                throw new YapayZekaException("Ollama boş bir yanıt döndürdü. Lütfen tekrar deneyin.");

            return metin.ToString();
        }
        catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException(ZamanAsimiMesaji(ilkParcaGeldi, toplam.IsCancellationRequested), ex);
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException(
                $"Ollama'ya bağlanılamadı ({_adres.GetLeftPart(UriPartial.Authority)}).\n\n" +
                "• Ollama'nın kurulu ve çalışır durumda olduğundan emin olun (Başlat menüsünden Ollama'yı açın ya da 'ollama serve' komutunu çalıştırın).\n" +
                "• Kurulum adımları README dosyasında anlatılıyor.", ex);
        }
        catch (IOException ex)
        {
            throw new YapayZekaException("Ollama ile bağlantı yanıt gelirken koptu. Ollama'nın açık olduğundan emin olup tekrar deneyin.", ex);
        }
    }

    /// <summary>Bir akış parçasını metne ekler; son parçaysa true döner.</summary>
    private static bool ParcayiIsle(string satir, StringBuilder metin)
    {
        JsonDocument belge;
        try
        {
            belge = JsonDocument.Parse(satir);
        }
        catch (JsonException ex)
        {
            throw new YapayZekaException("Ollama'nın yanıtı anlaşılamadı. Lütfen tekrar deneyin.", ex);
        }

        using (belge)
        {
            var kok = belge.RootElement;

            if (kok.TryGetProperty("error", out var hata))
                throw new YapayZekaException($"Ollama yanıt üretirken hata verdi.\n\nAyrıntı: {hata.GetString()}");

            if (kok.TryGetProperty("message", out var mesaj) && mesaj.TryGetProperty("content", out var icerik))
                metin.Append(icerik.GetString());

            if (!kok.TryGetProperty("done", out var bitti) || !bitti.GetBoolean())
                return false;

            // "length": model num_predict sınırına takıldı, JSON yarım kaldı.
            if (kok.TryGetProperty("done_reason", out var neden) && neden.GetString() == "length")
                throw new YapayZekaException("Yapay zekanın yanıtı yarım kaldı. Daha az tarif isteyip tekrar deneyin.");

            return true;
        }
    }

    private string ZamanAsimiMesaji(bool ilkParcaGeldi, bool toplamSureDoldu)
    {
        if (toplamSureDoldu)
            return $"Ollama {ToplamSinir.TotalMinutes:0} dakikada yanıtı tamamlayamadı.\n\n" +
                   "Daha az tarif isteyerek tekrar deneyin ya da ayarlardan daha küçük bir model seçin (ör. qwen2.5:3b).";

        if (!ilkParcaGeldi)
            return $"Ollama {IlkParcaSiniri.TotalMinutes:0} dakika içinde yanıt vermeye başlamadı.\n\n" +
                   $"'{_model}' modeli bu bilgisayarda çok yavaş yükleniyor ya da Ollama meşgul olabilir. " +
                   "Biraz sonra tekrar deneyin ya da ayarlardan daha küçük bir model seçin.";

        return $"Ollama yanıt üretirken {SessizlikSiniri.TotalMinutes:0} dakika boyunca yeni bir şey göndermedi. Lütfen tekrar deneyin.";
    }

    private YapayZekaException HatayiCevir(HttpStatusCode durum, string yanitMetni)
    {
        var ayrinti = HataMesajiniOku(yanitMetni);

        if (durum == HttpStatusCode.NotFound || ayrinti?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
            return new YapayZekaException(
                $"'{_model}' modeli Ollama'da yüklü değil.\n\n" +
                $"Komut isteminde 'ollama pull {_model}' komutunu çalıştırıp modeli indirin, sonra tekrar deneyin.");

        var mesaj = "Ollama isteği tamamlayamadı.";
        if (ayrinti is not null)
            mesaj += $"\n\nAyrıntı: {ayrinti}";
        return new YapayZekaException(mesaj);
    }

    private static string? HataMesajiniOku(string yanitMetni)
    {
        try
        {
            using var belge = JsonDocument.Parse(yanitMetni);
            return belge.RootElement.TryGetProperty("error", out var hata) ? hata.GetString() : null;
        }
        catch (JsonException)
        {
            return string.IsNullOrWhiteSpace(yanitMetni) ? null : yanitMetni.Trim();
        }
    }
}
