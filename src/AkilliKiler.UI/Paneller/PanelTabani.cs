using AkilliKiler.Business;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace AkilliKiler.UI.Paneller;

/// <summary>
/// Ana penceredeki sekmelerin ortak atası. Servislere erişimi, verilerin yenilenmesini
/// ve hata yakalamayı tek yerde toplar. (Tasarımcıda açılabilmesi için soyut değildir.)
/// </summary>
public class PanelTabani : XtraUserControl
{
    private KilerServisleri? _servisler;

    protected KilerServisleri Servisler =>
        _servisler ?? throw new InvalidOperationException("Panel, BaslatAsync çağrılmadan kullanıldı.");

    public Task BaslatAsync(KilerServisleri servisler)
    {
        _servisler = servisler;
        return YenileAsync();
    }

    /// <summary>Paneldeki verileri veritabanından yeniden yükler.</summary>
    public Task YenileAsync() =>
        _servisler is null ? Task.CompletedTask : GuvenliAsync(VerileriYukleAsync);

    /// <summary>Alt sınıflar kendi verilerini burada yükler.</summary>
    protected virtual Task VerileriYukleAsync() => Task.CompletedTask;

    /// <summary>
    /// İşlemi bekleme imleciyle çalıştırır; hata olursa uygulamayı düşürmeden Türkçe mesajla gösterir.
    /// </summary>
    protected async Task GuvenliAsync(Func<Task> islem)
    {
        UseWaitCursor = true;
        try
        {
            await islem();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(FindForm(), ex);
        }
        finally
        {
            UseWaitCursor = false;
            IslemTamamlandi?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Paneldeki her işlemden (yenileme, ekleme, pişirme...) sonra tetiklenir; ana pencere
    /// menüdeki sayı rozetlerini bununla günceller.
    /// </summary>
    public event EventHandler? IslemTamamlandi;
}
