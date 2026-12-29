namespace AkilliKiler.UI.Paneller
{
    partial class AlisverisPaneli
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.sayfaBasligi = new AkilliKiler.UI.Kontroller.SayfaBasligi();
            this.ozetKartlari = new AkilliKiler.UI.Kontroller.OzetKartlari();
            this.kartToplam = new AkilliKiler.UI.Kontroller.OzetKarti();
            this.kartAlinacak = new AkilliKiler.UI.Kontroller.OzetKarti();
            this.kartAlindi = new AkilliKiler.UI.Kontroller.OzetKarti();
            this.panelUst = new AkilliKiler.UI.Kontroller.AracCubugu();
            this.ayirici1 = new AkilliKiler.UI.Kontroller.AracAyirici();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.btnYazdir = new DevExpress.XtraEditors.DropDownButton();
            this.btnAlinanlariTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnAlindi = new DevExpress.XtraEditors.SimpleButton();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.gridKalemler = new DevExpress.XtraGrid.GridControl();
            this.gridViewKalemler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMalzeme = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMiktar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).BeginInit();
            this.panelUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKalemler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewKalemler)).BeginInit();
            this.SuspendLayout();
            //
            // sayfaBasligi
            //
            this.sayfaBasligi.Aciklama = "Tariflerin eksik malzemeleri ve elle eklediğiniz ürünler";
            this.sayfaBasligi.Baslik = "Alışveriş listesi";
            this.sayfaBasligi.Dock = System.Windows.Forms.DockStyle.Top;
            this.sayfaBasligi.Location = new System.Drawing.Point(0, 0);
            this.sayfaBasligi.Name = "sayfaBasligi";
            this.sayfaBasligi.Size = new System.Drawing.Size(1100, 84);
            this.sayfaBasligi.TabIndex = 0;
            //
            // ozetKartlari
            //
            this.ozetKartlari.Controls.Add(this.kartToplam);
            this.ozetKartlari.Controls.Add(this.kartAlinacak);
            this.ozetKartlari.Controls.Add(this.kartAlindi);
            this.ozetKartlari.Dock = System.Windows.Forms.DockStyle.Top;
            this.ozetKartlari.Location = new System.Drawing.Point(0, 68);
            this.ozetKartlari.Name = "ozetKartlari";
            this.ozetKartlari.Size = new System.Drawing.Size(1100, 92);
            this.ozetKartlari.TabIndex = 1;
            //
            // kartToplam
            //
            this.kartToplam.Baslik = "Listedeki ürün";
            this.kartToplam.IkonAdi = "actions_list";
            this.kartToplam.Name = "kartToplam";
            this.kartToplam.TabIndex = 0;
            this.kartToplam.Vurgu = AkilliKiler.UI.Yardimcilar.Vurgu.Bilgi;
            this.kartToplam.Click += new System.EventHandler(this.Kart_Click);
            //
            // kartAlinacak
            //
            this.kartAlinacak.Baslik = "Alınacak";
            this.kartAlinacak.IkonAdi = "shopping_shoppingcart";
            this.kartAlinacak.Name = "kartAlinacak";
            this.kartAlinacak.TabIndex = 1;
            this.kartAlinacak.Vurgu = AkilliKiler.UI.Yardimcilar.Vurgu.Uyari;
            this.kartAlinacak.Click += new System.EventHandler(this.Kart_Click);
            //
            // kartAlindi
            //
            this.kartAlindi.Baslik = "Alındı";
            this.kartAlindi.IkonAdi = "actions_checkcircled";
            this.kartAlindi.Name = "kartAlindi";
            this.kartAlindi.TabIndex = 2;
            this.kartAlindi.Vurgu = AkilliKiler.UI.Yardimcilar.Vurgu.Basari;
            this.kartAlindi.Click += new System.EventHandler(this.Kart_Click);
            //
            // ayirici1
            //
            this.ayirici1.Name = "ayirici1";
            this.ayirici1.TabIndex = 1;

            //
            // panelUst
            //
            this.panelUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelUst.Controls.Add(this.btnYenile);
            this.panelUst.Controls.Add(this.btnYazdir);
            this.panelUst.Controls.Add(this.ayirici1);
            this.panelUst.Controls.Add(this.btnAlinanlariTemizle);
            this.panelUst.Controls.Add(this.btnSil);
            this.panelUst.Controls.Add(this.btnAlindi);
            this.panelUst.Controls.Add(this.btnEkle);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 160);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1100, 52);
            this.panelUst.TabIndex = 0;
            //
            // btnEkle
            //
            this.btnEkle.Location = new System.Drawing.Point(8, 10);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(130, 28);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "Malzeme ekle";
            this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);
            //
            // btnAlindi
            //
            this.btnAlindi.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAlindi.Appearance.Options.UseFont = true;
            this.btnAlindi.Location = new System.Drawing.Point(144, 10);
            this.btnAlindi.Name = "btnAlindi";
            this.btnAlindi.Size = new System.Drawing.Size(150, 28);
            this.btnAlindi.TabIndex = 2;
            this.btnAlindi.Text = "Alındı olarak işaretle";
            this.btnAlindi.Click += new System.EventHandler(this.BtnAlindi_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(300, 10);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 28);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            //
            // btnAlinanlariTemizle
            //
            this.btnAlinanlariTemizle.Location = new System.Drawing.Point(436, 10);
            this.btnAlinanlariTemizle.Name = "btnAlinanlariTemizle";
            this.btnAlinanlariTemizle.Size = new System.Drawing.Size(150, 28);
            this.btnAlinanlariTemizle.TabIndex = 4;
            this.btnAlinanlariTemizle.Text = "Alınanları temizle";
            this.btnAlinanlariTemizle.Click += new System.EventHandler(this.BtnAlinanlariTemizle_Click);
            //
            // btnYazdir
            //
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.TabIndex = 5;
            this.btnYazdir.Text = "Listeyi yazdır (PDF)";
            //
            // btnYenile
            //
            this.btnYenile.Location = new System.Drawing.Point(612, 10);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(90, 28);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.BtnYenile_Click);
            //
            //
            //
            // gridKalemler
            //
            this.gridKalemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridKalemler.Location = new System.Drawing.Point(0, 212);
            this.gridKalemler.MainView = this.gridViewKalemler;
            this.gridKalemler.Name = "gridKalemler";
            this.gridKalemler.Size = new System.Drawing.Size(1100, 438);
            this.gridKalemler.TabIndex = 1;
            this.gridKalemler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewKalemler});
            //
            // gridViewKalemler
            //
            this.gridViewKalemler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMalzeme,
            this.colKategori,
            this.colMiktar,
            this.colDurum});
            this.gridViewKalemler.GridControl = this.gridKalemler;
            this.gridViewKalemler.Name = "gridViewKalemler";
            this.gridViewKalemler.OptionsBehavior.Editable = false;
            this.gridViewKalemler.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewKalemler.OptionsView.ShowGroupPanel = false;
            this.gridViewKalemler.OptionsView.ShowIndicator = false;
            this.gridViewKalemler.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.GridViewKalemler_RowStyle);
            this.gridViewKalemler.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GridViewKalemler_CustomDrawCell);
            this.gridViewKalemler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.GridViewKalemler_FocusedRowChanged);
            this.gridViewKalemler.DoubleClick += new System.EventHandler(this.GridViewKalemler_DoubleClick);
            //
            // colMalzeme
            //
            this.colMalzeme.Caption = "Malzeme";
            this.colMalzeme.FieldName = "MalzemeAdi";
            this.colMalzeme.Name = "colMalzeme";
            this.colMalzeme.Visible = true;
            this.colMalzeme.VisibleIndex = 0;
            this.colMalzeme.Width = 220;
            //
            // colKategori
            //
            this.colKategori.Caption = "Kategori";
            this.colKategori.FieldName = "KategoriAdi";
            this.colKategori.Name = "colKategori";
            this.colKategori.Visible = true;
            this.colKategori.VisibleIndex = 1;
            this.colKategori.Width = 160;
            //
            // colMiktar
            //
            this.colMiktar.Caption = "Miktar";
            this.colMiktar.FieldName = "MiktarYazisi";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.Visible = true;
            this.colMiktar.VisibleIndex = 2;
            this.colMiktar.Width = 120;
            //
            // colDurum
            //
            this.colDurum.Caption = "Durum";
            this.colDurum.FieldName = "DurumMetni";
            this.colDurum.Name = "colDurum";
            this.colDurum.Visible = true;
            this.colDurum.VisibleIndex = 3;
            this.colDurum.Width = 100;
            //
            // AlisverisPaneli
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridKalemler);
            this.Controls.Add(this.panelUst);
            this.Controls.Add(this.ozetKartlari);
            this.Controls.Add(this.sayfaBasligi);
            this.Name = "AlisverisPaneli";
            this.Size = new System.Drawing.Size(1100, 650);
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).EndInit();
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKalemler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewKalemler)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private AkilliKiler.UI.Kontroller.SayfaBasligi sayfaBasligi;
        private AkilliKiler.UI.Kontroller.OzetKartlari ozetKartlari;
        private AkilliKiler.UI.Kontroller.OzetKarti kartToplam;
        private AkilliKiler.UI.Kontroller.OzetKarti kartAlinacak;
        private AkilliKiler.UI.Kontroller.OzetKarti kartAlindi;
        private AkilliKiler.UI.Kontroller.AracCubugu panelUst;
        private AkilliKiler.UI.Kontroller.AracAyirici ayirici1;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnAlindi;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnAlinanlariTemizle;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.DropDownButton btnYazdir;
        private DevExpress.XtraGrid.GridControl gridKalemler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewKalemler;
        private DevExpress.XtraGrid.Columns.GridColumn colMalzeme;
        private DevExpress.XtraGrid.Columns.GridColumn colKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colMiktar;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
    }
}
