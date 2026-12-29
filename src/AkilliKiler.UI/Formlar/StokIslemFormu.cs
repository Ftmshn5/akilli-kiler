using AkilliKiler.Business.Modeller;
using AkilliKiler.Entities.Enumlar;

namespace AkilliKiler.UI.Formlar;

public enum StokIslemTuru
{
    Ekle,
    Tuket
}

/// <summary>
/// Seçili malzemeye stok ekleme ya da stoktan tüketme penceresi.
/// </summary>
public partial class StokIslemFormu : DialogTabani
{
    private readonly Func<decimal, DateOnly?, string?, Task>? _kaydet;

    /// <summary>Visual Studio tasarımcısı için.</summary>
    public StokIslemFormu()
    {
        InitializeComponent();
    }

    /// <param name="kaydet">Miktar, SKT (tüketimde her zaman null) ve açıklamayla kaydı yapan işlem.</param>
    public StokIslemFormu(MalzemeOzeti malzeme, StokIslemTuru tur, Func<decimal, DateOnly?, string?, Task> kaydet) : this()
    {
        _kaydet = kaydet;
        lblBirim.Text = malzeme.Birim.Kisaltma();
        lblBaslik.Text = $"{malzeme.Ad}  (stokta: {malzeme.MiktarYazisi})";

        if (tur == StokIslemTuru.Ekle)
        {
            Text = "Stok ekle";
            dteSkt.Properties.MinValue = DateTime.Today;
            if (malzeme.BozulabilirMi)
            {
                lblSkt.Text = "Son kullanma tarihi *:";
            }
            else
            {
                lblSkt.Text = "Son kullanma tarihi:";
                dteSkt.Properties.NullValuePrompt = "İsteğe bağlı";
            }
        }
        else
        {
            Text = "Stoktan tüket";
            btnTamam.Text = "Tüket";

            // Tüketimde SKT sorulmaz; o satırı gizleyip altındakileri yukarı kaydır.
            var kayma = lblAciklama.Top - lblSkt.Top;
            lblSkt.Visible = false;
            dteSkt.Visible = false;
            lblAciklama.Top -= kayma;
            txtAciklama.Top -= kayma;
            btnTamam.Top -= kayma;
            btnIptal.Top -= kayma;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - kayma);
        }
    }

    private async void BtnTamam_Click(object sender, EventArgs e)
    {
        if (_kaydet is null)
            return;

        var miktar = spnMiktar.Value;
        DateOnly? skt = dteSkt.Visible && dteSkt.EditValue is DateTime tarih ? DateOnly.FromDateTime(tarih) : null;
        var aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim();

        await KaydetVeKapatAsync(() => _kaydet(miktar, skt, aciklama));
    }
}
