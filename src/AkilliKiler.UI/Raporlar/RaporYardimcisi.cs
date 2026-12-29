using System.IO;
using System.Diagnostics;
using AkilliKiler.UI.Yardimcilar;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AkilliKiler.UI.Raporlar;

/// <summary>
/// Raporların ekranda önizlenmesi ve PDF olarak kaydedilmesi. Önizleme penceresinde de PDF'e
/// aktarma vardır; "PDF olarak kaydet" seçeneği ise önizlemeyi atlayıp doğrudan dosya seçtirir.
/// </summary>
internal static class RaporYardimcisi
{
    /// <summary>"Kiler_Raporu" + "2026-12-26" → "Kiler_Raporu_2026-12-26.pdf".</summary>
    public static string VarsayilanDosyaAdi(string onEk, DateTime? tarih = null) =>
        $"{onEk}_{(tarih ?? DateTime.Today):yyyy-MM-dd}.pdf";

    /// <summary>
    /// Düğmeyi hazırlar: düğmenin kendisine basınca önizleme açılır; yanındaki oktan
    /// "Önizle" ya da "PDF olarak kaydet" seçilebilir.
    /// </summary>
    public static void DugmeyiHazirla(DropDownButton dugme, EventHandler onizle, EventHandler pdfKaydet)
    {
        var menu = new DXPopupMenu();
        menu.Items.Add(new DXMenuItem("Önizle", onizle));
        menu.Items.Add(new DXMenuItem("PDF olarak kaydet...", pdfKaydet));

        dugme.ActAsDropDown = false;
        dugme.DropDownArrowStyle = DropDownArrowStyle.Show;
        dugme.DropDownControl = menu;
        dugme.Click += onizle;
    }

    /// <summary>DevExpress önizleme penceresini açar; kullanıcı oradan PDF olarak kaydedebilir ya da yazdırabilir.</summary>
    public static void Onizle(IWin32Window? sahip, XtraReport rapor)
    {
        using var yazdirma = new ReportPrintTool(rapor);
        yazdirma.PreviewForm.Text = $"Önizleme – {rapor.DisplayName}";
        yazdirma.ShowPreviewDialog(sahip, DevExpress.LookAndFeel.UserLookAndFeel.Default);
    }

    /// <summary>
    /// Dosya seçtirip raporu PDF olarak kaydeder, sonra dosyanın açılıp açılmayacağını sorar.
    /// Yazı tipleri PDF'e gömülür, böylece Türkçe karakterler her bilgisayarda doğru görünür.
    /// </summary>
    /// <returns>Dosya kaydedildiyse true; kullanıcı vazgeçtiyse ya da kayıt başarısızsa false.</returns>
    public static bool PdfKaydet(IWin32Window? sahip, XtraReport rapor, string varsayilanDosyaAdi)
    {
        using var iletisim = new SaveFileDialog
        {
            Title = "PDF olarak kaydet",
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            AddExtension = true,
            FileName = varsayilanDosyaAdi,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            OverwritePrompt = true
        };
        if (iletisim.ShowDialog(sahip) != DialogResult.OK)
            return false;

        try
        {
            PdfAktar(rapor, iletisim.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Mesaj.Uyari(sahip,
                $"PDF dosyası kaydedilemedi: {ex.Message}\n\nDosya başka bir programda açık olabilir ya da bu klasöre yazma izniniz olmayabilir. " +
                "Farklı bir ad ya da klasör seçip tekrar deneyin.", "PDF kaydedilemedi");
            return false;
        }

        if (XtraMessageBox.Show(sahip, "PDF kaydedildi.\n\nDosyayı açmak ister misiniz?", "PDF kaydedildi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            DosyayiAc(sahip, iletisim.FileName);

        return true;
    }

    /// <summary>Raporu verilen yola PDF olarak yazar (yazı tipleri gömülü).</summary>
    public static void PdfAktar(XtraReport rapor, string dosyaYolu)
    {
        var secenekler = new PdfExportOptions
        {
            DocumentOptions = { Title = rapor.ExportOptions.Pdf.DocumentOptions.Title, Author = "Akıllı Kiler" }
        };
        rapor.ExportToPdf(dosyaYolu, secenekler);
    }

    private static void DosyayiAc(IWin32Window? sahip, string dosyaYolu)
    {
        try
        {
            Process.Start(new ProcessStartInfo(dosyaYolu) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            Mesaj.Uyari(sahip, "PDF dosyası açılamadı. Bilgisayarınızda PDF açabilen bir uygulama kurulu olmayabilir. " +
                               $"Dosya şu konumda kayıtlı:\n{dosyaYolu}");
        }
    }
}
