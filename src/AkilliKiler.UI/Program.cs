using System.Globalization;
using AkilliKiler.Business;
using AkilliKiler.Entities.Istisnalar;
using AkilliKiler.UI.Formlar;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKiler.UI;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        // Tarih ve sayılar Türkçe biçimde gösterilsin (ör. 1,5 kg; 23.10.2026).
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.CurrentCulture = turkce;

        ApplicationConfiguration.Initialize();
        Tema.Uygula();
        Localizer.Active = new TurkceArayuzMetinleri();

        // Beklenmeyen bir hata uygulamayı kapatmak yerine mesajla gösterilir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesaj.Hata(null, e.Exception);

        // --sifirla: veritabanını siler, migration + örnek verilerle yeniden oluşturur.
        // --evet: onay sormaz (betikler için). --cik: sıfırlamadan sonra pencereyi açmadan kapanır.
        var sifirla = args.Contains("--sifirla", StringComparer.OrdinalIgnoreCase);
        var onaysiz = args.Contains("--evet", StringComparer.OrdinalIgnoreCase);
        var sadeceSifirla = args.Contains("--cik", StringComparer.OrdinalIgnoreCase);

        if (sifirla && !onaysiz && XtraMessageBox.Show(
                "Veritabanı silinip örnek verilerle yeniden oluşturulacak. Eklediğiniz bütün malzeme, stok ve tarifler kaybolacak.\n\nDevam edilsin mi?",
                "Veritabanını sıfırla", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
            return;

        try
        {
            // Veritabanı yoksa oluşturulur, migration'lar uygulanır, boşsa örnek veriler eklenir.
            Task.Run(() => UygulamaBaslatici.BaslatAsync(sifirla)).GetAwaiter().GetResult();
        }
        catch (KilerException ex)
        {
            XtraMessageBox.Show(ex.Message, "Akıllı Kiler başlatılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (sifirla && sadeceSifirla)
            return;

        Application.Run(new AnaForm(KilerServisleri.Olustur()));
    }
}
