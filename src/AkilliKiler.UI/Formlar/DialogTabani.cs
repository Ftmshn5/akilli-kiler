using AkilliKiler.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace AkilliKiler.UI.Formlar;

/// <summary>
/// Ekleme/düzenleme pencerelerinin ortak atası. Kaydetme sırasında oluşan hatayı gösterir
/// ve pencereyi açık bırakır; böylece kullanıcı girdiğini düzeltip tekrar deneyebilir.
/// </summary>
public class DialogTabani : XtraForm
{
    private bool _calisiyor;

    public DialogTabani()
    {
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
    }

    /// <summary>Pencerenin onay düğmesi (Kaydet, Ekle...) birincil eylem olarak vurgulanır.</summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (AcceptButton is SimpleButton onay && !onay.Appearance.Options.UseBackColor)
            Tema.Birincil(onay);
    }

    /// <summary>İşlemi çalıştırır; başarılıysa true, hata olduysa mesaj gösterip false döner.</summary>
    protected async Task<bool> CalistirAsync(Func<Task> islem)
    {
        if (_calisiyor)
            return false;

        _calisiyor = true;
        UseWaitCursor = true;
        try
        {
            await islem();
            return true;
        }
        catch (Exception ex)
        {
            UseWaitCursor = false;
            Mesaj.Hata(this, ex);
            return false;
        }
        finally
        {
            UseWaitCursor = false;
            _calisiyor = false;
        }
    }

    /// <summary>Kaydetmeyi dener; başarılıysa pencereyi "Tamam" sonucuyla kapatır.</summary>
    protected async Task KaydetVeKapatAsync(Func<Task> kaydet)
    {
        if (await CalistirAsync(kaydet))
            DialogResult = DialogResult.OK;
    }
}
