using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using AkilliKiler.DataAccess;
using AkilliKiler.Entities.Istisnalar;

namespace AkilliKiler.Business.YapayZeka;

/// <summary>
/// Anthropic Claude Messages API'si ile tarif önerisi alır (HttpClient ile, SDK kullanılmadan).
/// Yanıtın biçimi JSON şemasıyla sabitlenir (structured outputs). API anahtarı gerekir.
/// </summary>
public sealed class ClaudeTarifServisi : TarifOneriServisiTabani
{
    public const string VarsayilanModel = "claude-opus-5-5";

    private const string Adres = "https://api.anthropic.com/v1/messages";
    private const string ApiSurumu = "2026-10-21";
    private const int EnFazlaCiktiTokeni = 16000;
    private const int EnFazlaDeneme = 3;
    private static readonly TimeSpan EnUzunBekleme = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Model güvenlik nedeniyle isteği reddederse sunucu, isteği uygun başka bir modelle yeniden çalıştırır
    /// ("fallbacks": "default"). Yalnızca bu özelliği destekleyen modellerde gönderilir.
    /// </summary>
    private const string YedekModelBetasi = "server-side-fallback-2026-07-01";
    private static readonly HashSet<string> YedekModeliDestekleyenler = new(StringComparer.OrdinalIgnoreCase)
    {
        "claude-opus-5-5", "claude-opus-5", "claude-fable-5-1", "claude-sonnet-5-5"
    };

    // HttpClient uygulama boyunca tek örnek olarak kullanılır (her istekte yenisini açmak soket tüketir).
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(3) };

    private readonly string? _apiAnahtari;
    private readonly string _model;

    public ClaudeTarifServisi(string? apiAnahtari, string? model = null)
    {
        _apiAnahtari = string.IsNullOrWhiteSpace(apiAnahtari) ? null : apiAnahtari.Trim();
        _model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();
    }

    public override YapayZekaSaglayici Saglayici => YapayZekaSaglayici.Claude;

    public override string Ad => HazirMi ? $"Claude – {_model}" : "Claude (API anahtarı yok)";

    public override bool HazirMi => _apiAnahtari is not null;

    public override string HazirDegilAciklamasi =>
        "Claude seçilemez: API anahtarı girilmemiş.\n\n" +
        $"Kullanmak için src/AkilliKiler.UI klasöründeki {UygulamaAyarlari.DosyaAdi} dosyasında " +
        "\"YapayZeka:Claude:ApiAnahtari\" alanına Anthropic API anahtarınızı yazıp uygulamayı yeniden başlatın.\n" +
        "Anahtar gerektirmeyen yerel Ollama sağlayıcısını kullanmaya devam edebilirsiniz.";

    public override string ToString() => Ad;

    private bool YedekModelKullanilsin => YedekModeliDestekleyenler.Contains(_model);

    /// <remarks>Yanıt tek parça alınır; <paramref name="ilerleme"/> kullanılmaz. Sıcaklık ayarı gönderilmez (<paramref name="yenidenDeneme"/> yalnızca geri bildirim metnini etkiler).</remarks>
    protected override async Task<string> JsonYanitAlAsync(
        string sistemTalimati, string kullaniciMesaji, JsonNode sema, IProgress<SaglayiciIlerlemesi>? ilerleme,
        CancellationToken iptal, bool yenidenDeneme)
    {
        var govde = new JsonObject
        {
            ["model"] = _model,
            ["max_tokens"] = EnFazlaCiktiTokeni,
            ["system"] = sistemTalimati,
            ["output_config"] = new JsonObject
            {
                ["effort"] = "medium",
                ["format"] = new JsonObject { ["type"] = "json_schema", ["schema"] = sema }
            },
            ["messages"] = new JsonArray(new JsonObject { ["role"] = "user", ["content"] = kullaniciMesaji })
        };
        if (YedekModelKullanilsin)
            govde["fallbacks"] = "default";

        using var yanit = await GonderAsync(govde.ToJsonString(JsonAyarlari), _apiAnahtari!, iptal);
        var yanitMetni = await yanit.Content.ReadAsStringAsync(iptal);

        if (!yanit.IsSuccessStatusCode)
            throw HatayiCevir(yanit.StatusCode, yanitMetni);

        return MetniCikar(yanitMetni);
    }

    /// <summary>İsteği gönderir; geçici hatalarda (yoğunluk, limit) kısa bir beklemeyle tekrar dener.</summary>
    private async Task<HttpResponseMessage> GonderAsync(string govde, string apiAnahtari, CancellationToken iptal)
    {
        for (var deneme = 1; ; deneme++)
        {
            using var istek = new HttpRequestMessage(HttpMethod.Post, Adres)
            {
                Content = new StringContent(govde, Encoding.UTF8, "application/json")
            };
            istek.Headers.TryAddWithoutValidation("x-api-key", apiAnahtari);
            istek.Headers.TryAddWithoutValidation("anthropic-version", ApiSurumu);
            if (YedekModelKullanilsin)
                istek.Headers.TryAddWithoutValidation("anthropic-beta", YedekModelBetasi);

            HttpResponseMessage yanit;
            try
            {
                yanit = await Http.SendAsync(istek, iptal);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new YapayZekaException("Claude zamanında yanıt vermedi. Biraz sonra tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new YapayZekaException("Claude servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }

            if (!TekrarDenenebilir(yanit.StatusCode) || deneme == EnFazlaDeneme)
                return yanit;

            var bekleme = yanit.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(2 * deneme);
            yanit.Dispose();
            await Task.Delay(bekleme < EnUzunBekleme ? bekleme : EnUzunBekleme, iptal);
        }
    }

    private static bool TekrarDenenebilir(HttpStatusCode durum) =>
        durum is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests || (int)durum >= 500;

    private YapayZekaException HatayiCevir(HttpStatusCode durum, string yanitMetni)
    {
        var kod = (int)durum;
        var mesaj = kod switch
        {
            401 => $"Claude API anahtarı geçersiz. {UygulamaAyarlari.DosyaAdi} dosyasındaki \"YapayZeka:Claude:ApiAnahtari\" değerini kontrol edin.",
            403 => "Bu API anahtarının Claude servisini kullanma izni yok.",
            404 => $"'{_model}' modeli bulunamadı. {UygulamaAyarlari.DosyaAdi} dosyasındaki \"YapayZeka:Claude:Model\" değerini kontrol edin.",
            429 => "Claude servisine çok sık istek gönderildi ya da kullanım limitiniz doldu. Biraz bekleyip tekrar deneyin.",
            >= 500 => "Claude servisi şu anda yoğun ya da erişilemiyor. Biraz sonra tekrar deneyin.",
            _ => "Claude servisi isteği kabul etmedi."
        };

        // 400/403/404'te servisin kendi açıklaması (ör. "kredi bakiyesi yetersiz") sorunu anlamaya yardım eder.
        if (kod is 400 or 403 or 404 && ServisHatasiniOku(yanitMetni) is { } ayrinti)
            mesaj += $"\n\nAyrıntı: {ayrinti}";

        return new YapayZekaException(mesaj);
    }

    private static string? ServisHatasiniOku(string yanitMetni)
    {
        try
        {
            using var belge = JsonDocument.Parse(yanitMetni);
            return belge.RootElement.TryGetProperty("error", out var hata) &&
                   hata.TryGetProperty("message", out var mesaj)
                ? mesaj.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Messages API yanıtından modelin yazdığı JSON metnini çıkarır.</summary>
    private static string MetniCikar(string yanitMetni)
    {
        try
        {
            using var belge = JsonDocument.Parse(yanitMetni);
            var kok = belge.RootElement;

            var durmaNedeni = kok.TryGetProperty("stop_reason", out var d) ? d.GetString() : null;
            if (durmaNedeni == "refusal")
                throw new YapayZekaException("Claude bu isteği yanıtlamadı. İsteğinizi değiştirip tekrar deneyin.");
            if (durmaNedeni == "max_tokens")
                throw new YapayZekaException("Claude'un yanıtı yarım kaldı. Daha az tarif isteyip tekrar deneyin.");

            // Yanıtta düşünme gibi başka bloklar da olabilir; yalnızca metin blokları JSON çıktısını taşır.
            var metin = new StringBuilder();
            foreach (var blok in kok.GetProperty("content").EnumerateArray())
            {
                if (blok.TryGetProperty("type", out var tur) && tur.GetString() == "text")
                    metin.Append(blok.GetProperty("text").GetString());
            }
            return metin.ToString();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new YapayZekaException("Claude'un yanıtı anlaşılamadı. Lütfen tekrar deneyin.", ex);
        }
    }
}
