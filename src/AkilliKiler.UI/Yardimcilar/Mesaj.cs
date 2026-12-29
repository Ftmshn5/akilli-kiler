using AkilliKiler.Entities.Istisnalar;
using DevExpress.XtraEditors;

namespace AkilliKiler.UI.Yardimcilar;

/// <summary>
/// Kullanıcıya gösterilen tüm mesaj pencereleri (DevExpress XtraMessageBox).
/// </summary>
internal static class Mesaj
{
    /// <summary>
    /// Uygulamanın kendi istisnalarını (doğrulama, yetersiz stok...) uyarı olarak,
    /// beklenmeyen hataları hata olarak gösterir.
    /// </summary>
    public static void Hata(IWin32Window? sahip, Exception ex)
    {
        if (ex is KilerException kilerHatasi)
            XtraMessageBox.Show(sahip, kilerHatasi.Message, kilerHatasi.Baslik,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            XtraMessageBox.Show(sahip, $"Beklenmeyen bir hata oluştu:\n\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void Bilgi(IWin32Window? sahip, string metin) =>
        XtraMessageBox.Show(sahip, metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(IWin32Window? sahip, string metin, string baslik = "Uyarı") =>
        XtraMessageBox.Show(sahip, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>
    /// Stok yetersizliğini ve eksik malzemeleri gösterir; "Eksikleri alışveriş listesine ekle" ya da "Kapat" seçtirir.
    /// </summary>
    /// <returns>Kullanıcı eksikleri listeye eklemeyi seçtiyse true.</returns>
    public static bool EksikStokUyarisi(IWin32Window? sahip, string tarifAdi, IEnumerable<AkilliKiler.Entities.EksikMalzeme> eksikler)
    {
        var args = new XtraMessageBoxArgs
        {
            Owner = sahip as Form,
            Caption = "Stok yetersiz",
            Text = $"'{tarifAdi}' şu an pişirilemez; stoktaki (SKT'si geçmemiş) malzemeler yetmiyor:\n\n" +
                   string.Join("\n", eksikler.Select(e => $"• {e}")) +
                   "\n\nEksik malzemeleri alışveriş listesine ekleyebilirsiniz.",
            Icon = SystemIcons.Warning,
            Buttons = [DialogResult.Yes, DialogResult.Cancel],
            DefaultButtonIndex = 0
        };
        args.Showing += (_, e) =>
        {
            e.Buttons[DialogResult.Yes].Text = "Eksikleri alışveriş listesine ekle";
            e.Buttons[DialogResult.Cancel].Text = "Kapat";
        };
        return XtraMessageBox.Show(args) == DialogResult.Yes;
    }

    /// <summary>
    /// Onay ister. Tamam/Vazgeç düğmeleri kullanılır: Evet/Hayır kutusunda Esc tuşu
    /// "Evet" sonucu döndürdüğü için vazgeçmek isteyen kullanıcı işlemi yanlışlıkla onaylayabiliyordu.
    /// </summary>
    public static bool Onayla(IWin32Window? sahip, string metin) =>
        XtraMessageBox.Show(sahip, metin, "Onay", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;
}
