namespace AkilliKiler.UI.Paneller
{
    partial class TarifPaneli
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
            this.kartPisirilebilir = new AkilliKiler.UI.Kontroller.OzetKarti();
            this.kartEksik = new AkilliKiler.UI.Kontroller.OzetKarti();
            this.kartYapayZeka = new AkilliKiler.UI.Kontroller.OzetKarti();
            this.panelUst = new AkilliKiler.UI.Kontroller.AracCubugu();
            this.ayirici1 = new AkilliKiler.UI.Kontroller.AracAyirici();
            this.ayirici2 = new AkilliKiler.UI.Kontroller.AracAyirici();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.btnTarifKarti = new DevExpress.XtraEditors.DropDownButton();
            this.btnYapayZeka = new DevExpress.XtraEditors.SimpleButton();
            this.btnEksikleriListeyeEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnPisir = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnYeniTarif = new DevExpress.XtraEditors.SimpleButton();
            this.bolme = new DevExpress.XtraEditors.SplitContainerControl();
            this.gridTarifler = new DevExpress.XtraGrid.GridControl();
            this.tarifKartlari = new DevExpress.XtraGrid.Views.Tile.TileView();
            this.colTarifAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSure = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPorsiyon = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKaynak = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTarifDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bolmeDetay = new DevExpress.XtraEditors.SplitContainerControl();
            this.grpHazirlanis = new DevExpress.XtraEditors.GroupControl();
            this.memoHazirlanis = new DevExpress.XtraEditors.MemoEdit();
            this.grpMalzemeler = new DevExpress.XtraEditors.GroupControl();
            this.gridTarifMalzemeleri = new DevExpress.XtraGrid.GridControl();
            this.gridViewTarifMalzemeleri = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMalzemeAdi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGereken = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMevcut = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMalzemeDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).BeginInit();
            this.panelUst.SuspendLayout();
            this.bolme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTarifler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tarifKartlari)).BeginInit();
            this.bolmeDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpHazirlanis)).BeginInit();
            this.grpHazirlanis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoHazirlanis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMalzemeler)).BeginInit();
            this.grpMalzemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTarifMalzemeleri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewTarifMalzemeleri)).BeginInit();
            this.SuspendLayout();
            //
            // sayfaBasligi
            //
            this.sayfaBasligi.Aciklama = "Tarifleriniz, malzemeleri ve şu anki stokla yapılıp yapılamayacakları";
            this.sayfaBasligi.Baslik = "Tarifler";
            this.sayfaBasligi.Dock = System.Windows.Forms.DockStyle.Top;
            this.sayfaBasligi.Location = new System.Drawing.Point(0, 0);
            this.sayfaBasligi.Name = "sayfaBasligi";
            this.sayfaBasligi.Size = new System.Drawing.Size(1100, 84);
            this.sayfaBasligi.TabIndex = 0;
            //
            // ozetKartlari
            //
            this.ozetKartlari.Controls.Add(this.kartToplam);
            this.ozetKartlari.Controls.Add(this.kartPisirilebilir);
            this.ozetKartlari.Controls.Add(this.kartEksik);
            this.ozetKartlari.Controls.Add(this.kartYapayZeka);
            this.ozetKartlari.Dock = System.Windows.Forms.DockStyle.Top;
            this.ozetKartlari.Location = new System.Drawing.Point(0, 68);
            this.ozetKartlari.Name = "ozetKartlari";
            this.ozetKartlari.Size = new System.Drawing.Size(1100, 92);
            this.ozetKartlari.TabIndex = 1;
            //
            // kartToplam
            //
            this.kartToplam.Baslik = "Tarif";
            this.kartToplam.IkonAdi = "actions_book";
            this.kartToplam.Name = "kartToplam";
            this.kartToplam.TabIndex = 0;
            this.kartToplam.Vurgu = AkilliKiler.UI.Yardimcilar.Vurgu.Bilgi;
            this.kartToplam.Click += new System.EventHandler(this.Kart_Click);
            //
            // kartPisirilebilir
            //
            this.kartPisirilebilir.Baslik = "Hemen pişirilebilir";
            this.kartPisirilebilir.IkonAdi = "actions_checkcircled";
            this.kartPisirilebilir.Name = "kartPisirilebilir";
            this.kartPisirilebilir.TabIndex = 1;
            this.kartPisirilebilir.Vurgu = AkilliKiler.UI.Yardimcilar.Vurgu.Basari;
            this.kartPisirilebilir.Click += new System.EventHandler(this.Kart_Click);
            //
            // kartEksik
            //
            this.kartEksik.Baslik = "Eksik malzemeli";
            this.kartEksik.IkonAdi = "shopping_shoppingcart";
            this.kartEksik.Name = "kartEksik";
            this.kartEksik.TabIndex = 2;
            this.kartEksik.Vurgu = AkilliKiler.UI.Yardimcilar.Vurgu.Uyari;
            this.kartEksik.Click += new System.EventHandler(this.Kart_Click);
            //
            // kartYapayZeka
            //
            this.kartYapayZeka.Baslik = "Yapay zeka tarifi";
            this.kartYapayZeka.IkonAdi = "business_idea";
            this.kartYapayZeka.Name = "kartYapayZeka";
            this.kartYapayZeka.TabIndex = 3;
            this.kartYapayZeka.Vurgu = AkilliKiler.UI.Yardimcilar.Vurgu.Bilgi;
            this.kartYapayZeka.Click += new System.EventHandler(this.Kart_Click);
            //
            // ayirici1
            //
            this.ayirici1.Name = "ayirici1";
            this.ayirici1.TabIndex = 3;
            //
            // ayirici2
            //
            this.ayirici2.Name = "ayirici2";
            this.ayirici2.TabIndex = 6;

            //
            // panelUst
            //
            this.panelUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelUst.Controls.Add(this.btnYenile);
            this.panelUst.Controls.Add(this.btnTarifKarti);
            this.panelUst.Controls.Add(this.ayirici1);
            this.panelUst.Controls.Add(this.ayirici2);
            this.panelUst.Controls.Add(this.btnYapayZeka);
            this.panelUst.Controls.Add(this.btnEksikleriListeyeEkle);
            this.panelUst.Controls.Add(this.btnPisir);
            this.panelUst.Controls.Add(this.btnSil);
            this.panelUst.Controls.Add(this.btnDuzenle);
            this.panelUst.Controls.Add(this.btnYeniTarif);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 160);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1100, 52);
            this.panelUst.TabIndex = 0;
            //
            // btnYeniTarif
            //
            this.btnYeniTarif.Location = new System.Drawing.Point(8, 10);
            this.btnYeniTarif.Name = "btnYeniTarif";
            this.btnYeniTarif.Size = new System.Drawing.Size(110, 28);
            this.btnYeniTarif.TabIndex = 0;
            this.btnYeniTarif.Text = "Yeni tarif";
            this.btnYeniTarif.Click += new System.EventHandler(this.BtnYeniTarif_Click);
            //
            // btnDuzenle
            //
            this.btnDuzenle.Location = new System.Drawing.Point(124, 10);
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Size = new System.Drawing.Size(110, 28);
            this.btnDuzenle.TabIndex = 1;
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.Click += new System.EventHandler(this.BtnDuzenle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(240, 10);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 28);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            //
            // btnPisir
            //
            this.btnPisir.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPisir.Appearance.Options.UseFont = true;
            this.btnPisir.Location = new System.Drawing.Point(376, 10);
            this.btnPisir.Name = "btnPisir";
            this.btnPisir.Size = new System.Drawing.Size(130, 28);
            this.btnPisir.TabIndex = 4;
            this.btnPisir.Text = "Tarifi pişir";
            this.btnPisir.Click += new System.EventHandler(this.BtnPisir_Click);
            //
            // btnEksikleriListeyeEkle
            //
            this.btnEksikleriListeyeEkle.Location = new System.Drawing.Point(512, 10);
            this.btnEksikleriListeyeEkle.Name = "btnEksikleriListeyeEkle";
            this.btnEksikleriListeyeEkle.Size = new System.Drawing.Size(150, 28);
            this.btnEksikleriListeyeEkle.TabIndex = 5;
            this.btnEksikleriListeyeEkle.Text = "Eksikleri listeye ekle";
            this.btnEksikleriListeyeEkle.Click += new System.EventHandler(this.BtnEksikleriListeyeEkle_Click);
            //
            // btnYapayZeka
            //
            this.btnYapayZeka.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYapayZeka.Appearance.Options.UseFont = true;
            this.btnYapayZeka.Location = new System.Drawing.Point(688, 10);
            this.btnYapayZeka.Name = "btnYapayZeka";
            this.btnYapayZeka.Size = new System.Drawing.Size(160, 28);
            this.btnYapayZeka.TabIndex = 7;
            this.btnYapayZeka.Text = "Ne pişirsem?";
            this.btnYapayZeka.Click += new System.EventHandler(this.BtnYapayZeka_Click);
            //
            // btnTarifKarti
            //
            this.btnTarifKarti.Name = "btnTarifKarti";
            this.btnTarifKarti.TabIndex = 8;
            this.btnTarifKarti.Text = "Tarif kartı (PDF)";
            //
            // btnYenile
            //
            this.btnYenile.Location = new System.Drawing.Point(874, 10);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(90, 28);
            this.btnYenile.TabIndex = 9;
            this.btnYenile.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.BtnYenile_Click);
            //
            //
            //
            // bolme
            //
            this.bolme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bolme.Location = new System.Drawing.Point(0, 212);
            this.bolme.Name = "bolme";
            this.bolme.Panel1.Controls.Add(this.gridTarifler);
            this.bolme.Panel1.Text = "Tarifler";
            this.bolme.Panel2.Controls.Add(this.bolmeDetay);
            this.bolme.Panel2.Text = "Detay";
            this.bolme.Size = new System.Drawing.Size(1100, 438);
            this.bolme.SplitterPosition = 560;
            this.bolme.TabIndex = 1;
            //
            // gridTarifler
            //
            this.gridTarifler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTarifler.Location = new System.Drawing.Point(0, 0);
            this.gridTarifler.MainView = this.tarifKartlari;
            this.gridTarifler.Name = "gridTarifler";
            this.gridTarifler.Size = new System.Drawing.Size(560, 580);
            this.gridTarifler.TabIndex = 0;
            this.gridTarifler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.tarifKartlari});
            //
            // tarifKartlari
            //
            this.tarifKartlari.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTarifAd,
            this.colSure,
            this.colPorsiyon,
            this.colKaynak,
            this.colTarifDurum});
            this.tarifKartlari.GridControl = this.gridTarifler;
            this.tarifKartlari.Name = "tarifKartlari";
            this.tarifKartlari.OptionsFind.AlwaysVisible = true;
            this.tarifKartlari.OptionsFind.ShowFindButton = false;
            this.tarifKartlari.OptionsFind.FindNullPrompt = "Tarif ara...";
            this.tarifKartlari.CustomDrawTile += new System.EventHandler<DevExpress.XtraGrid.Views.Tile.TileViewItemCustomDrawEventArgs>(this.TarifKartlari_CustomDrawTile);
            this.tarifKartlari.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.TarifKartlari_FocusedRowChanged);
            this.tarifKartlari.ItemDoubleClick += new DevExpress.XtraGrid.Views.Tile.TileViewItemClickEventHandler(this.TarifKartlari_ItemDoubleClick);
            //
            // colTarifAd
            //
            this.colTarifAd.Caption = "Tarif";
            this.colTarifAd.FieldName = "Ad";
            this.colTarifAd.Name = "colTarifAd";
            this.colTarifAd.Visible = true;
            this.colTarifAd.VisibleIndex = 0;
            this.colTarifAd.Width = 180;
            //
            // colSure
            //
            this.colSure.Caption = "Süre (dk)";
            this.colSure.FieldName = "HazirlamaSuresiDk";
            this.colSure.Name = "colSure";
            this.colSure.Visible = true;
            this.colSure.VisibleIndex = 1;
            this.colSure.Width = 80;
            //
            // colPorsiyon
            //
            this.colPorsiyon.Caption = "Porsiyon";
            this.colPorsiyon.FieldName = "Porsiyon";
            this.colPorsiyon.Name = "colPorsiyon";
            this.colPorsiyon.Visible = true;
            this.colPorsiyon.VisibleIndex = 2;
            this.colPorsiyon.Width = 85;
            //
            // colKaynak
            //
            this.colKaynak.Caption = "Kaynak";
            this.colKaynak.FieldName = "KaynakMetni";
            this.colKaynak.Name = "colKaynak";
            this.colKaynak.Visible = true;
            this.colKaynak.VisibleIndex = 3;
            this.colKaynak.Width = 90;
            //
            // colTarifDurum
            //
            this.colTarifDurum.Caption = "Durum";
            this.colTarifDurum.FieldName = "DurumMetni";
            this.colTarifDurum.Name = "colTarifDurum";
            this.colTarifDurum.Visible = true;
            this.colTarifDurum.VisibleIndex = 4;
            this.colTarifDurum.Width = 130;
            //
            // bolmeDetay
            //
            this.bolmeDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bolmeDetay.Horizontal = false;
            this.bolmeDetay.Location = new System.Drawing.Point(0, 0);
            this.bolmeDetay.Name = "bolmeDetay";
            this.bolmeDetay.Panel1.Controls.Add(this.grpHazirlanis);
            this.bolmeDetay.Panel1.Text = "Hazırlanış";
            this.bolmeDetay.Panel2.Controls.Add(this.grpMalzemeler);
            this.bolmeDetay.Panel2.Text = "Malzemeler";
            this.bolmeDetay.Size = new System.Drawing.Size(530, 580);
            this.bolmeDetay.SplitterPosition = 220;
            this.bolmeDetay.TabIndex = 0;
            //
            // grpHazirlanis
            //
            this.grpHazirlanis.Controls.Add(this.memoHazirlanis);
            this.grpHazirlanis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHazirlanis.Location = new System.Drawing.Point(0, 0);
            this.grpHazirlanis.Name = "grpHazirlanis";
            this.grpHazirlanis.Size = new System.Drawing.Size(530, 220);
            this.grpHazirlanis.TabIndex = 0;
            this.grpHazirlanis.Text = "Hazırlanışı";
            //
            // memoHazirlanis
            //
            this.memoHazirlanis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoHazirlanis.Location = new System.Drawing.Point(2, 23);
            this.memoHazirlanis.Name = "memoHazirlanis";
            this.memoHazirlanis.Properties.ReadOnly = true;
            this.memoHazirlanis.Size = new System.Drawing.Size(526, 195);
            this.memoHazirlanis.TabIndex = 0;
            //
            // grpMalzemeler
            //
            this.grpMalzemeler.Controls.Add(this.gridTarifMalzemeleri);
            this.grpMalzemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMalzemeler.Location = new System.Drawing.Point(0, 0);
            this.grpMalzemeler.Name = "grpMalzemeler";
            this.grpMalzemeler.Size = new System.Drawing.Size(530, 372);
            this.grpMalzemeler.TabIndex = 0;
            this.grpMalzemeler.Text = "Malzemeler";
            //
            // gridTarifMalzemeleri
            //
            this.gridTarifMalzemeleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTarifMalzemeleri.Location = new System.Drawing.Point(2, 23);
            this.gridTarifMalzemeleri.MainView = this.gridViewTarifMalzemeleri;
            this.gridTarifMalzemeleri.Name = "gridTarifMalzemeleri";
            this.gridTarifMalzemeleri.Size = new System.Drawing.Size(526, 347);
            this.gridTarifMalzemeleri.TabIndex = 0;
            this.gridTarifMalzemeleri.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewTarifMalzemeleri});
            //
            // gridViewTarifMalzemeleri
            //
            this.gridViewTarifMalzemeleri.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMalzemeAdi,
            this.colGereken,
            this.colMevcut,
            this.colMalzemeDurum});
            this.gridViewTarifMalzemeleri.GridControl = this.gridTarifMalzemeleri;
            this.gridViewTarifMalzemeleri.Name = "gridViewTarifMalzemeleri";
            this.gridViewTarifMalzemeleri.OptionsBehavior.Editable = false;
            this.gridViewTarifMalzemeleri.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewTarifMalzemeleri.OptionsView.ShowGroupPanel = false;
            this.gridViewTarifMalzemeleri.OptionsView.ShowIndicator = false;
            this.gridViewTarifMalzemeleri.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GridViewTarifMalzemeleri_CustomDrawCell);
            //
            // colMalzemeAdi
            //
            this.colMalzemeAdi.Caption = "Malzeme";
            this.colMalzemeAdi.FieldName = "MalzemeAdi";
            this.colMalzemeAdi.Name = "colMalzemeAdi";
            this.colMalzemeAdi.Visible = true;
            this.colMalzemeAdi.VisibleIndex = 0;
            this.colMalzemeAdi.Width = 160;
            //
            // colGereken
            //
            this.colGereken.Caption = "Gereken";
            this.colGereken.FieldName = "GerekenYazisi";
            this.colGereken.Name = "colGereken";
            this.colGereken.Visible = true;
            this.colGereken.VisibleIndex = 1;
            //
            // colMevcut
            //
            this.colMevcut.Caption = "Stokta";
            this.colMevcut.FieldName = "MevcutYazisi";
            this.colMevcut.Name = "colMevcut";
            this.colMevcut.Visible = true;
            this.colMevcut.VisibleIndex = 2;
            //
            // colMalzemeDurum
            //
            this.colMalzemeDurum.Caption = "Durum";
            this.colMalzemeDurum.FieldName = "DurumMetni";
            this.colMalzemeDurum.Name = "colMalzemeDurum";
            this.colMalzemeDurum.Visible = true;
            this.colMalzemeDurum.VisibleIndex = 3;
            this.colMalzemeDurum.Width = 120;
            //
            // TarifPaneli
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.bolme);
            this.Controls.Add(this.panelUst);
            this.Controls.Add(this.ozetKartlari);
            this.Controls.Add(this.sayfaBasligi);
            this.Name = "TarifPaneli";
            this.Size = new System.Drawing.Size(1100, 650);
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).EndInit();
            this.panelUst.ResumeLayout(false);
            this.bolme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridTarifler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tarifKartlari)).EndInit();
            this.bolmeDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpHazirlanis)).EndInit();
            this.grpHazirlanis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoHazirlanis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMalzemeler)).EndInit();
            this.grpMalzemeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridTarifMalzemeleri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewTarifMalzemeleri)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private AkilliKiler.UI.Kontroller.SayfaBasligi sayfaBasligi;
        private AkilliKiler.UI.Kontroller.OzetKartlari ozetKartlari;
        private AkilliKiler.UI.Kontroller.OzetKarti kartToplam;
        private AkilliKiler.UI.Kontroller.OzetKarti kartPisirilebilir;
        private AkilliKiler.UI.Kontroller.OzetKarti kartEksik;
        private AkilliKiler.UI.Kontroller.OzetKarti kartYapayZeka;
        private AkilliKiler.UI.Kontroller.AracCubugu panelUst;
        private AkilliKiler.UI.Kontroller.AracAyirici ayirici1;
        private AkilliKiler.UI.Kontroller.AracAyirici ayirici2;
        private DevExpress.XtraEditors.SimpleButton btnYeniTarif;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnPisir;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.DropDownButton btnTarifKarti;
        private DevExpress.XtraEditors.SimpleButton btnYapayZeka;
        private DevExpress.XtraEditors.SimpleButton btnEksikleriListeyeEkle;
        private DevExpress.XtraEditors.SplitContainerControl bolme;
        private DevExpress.XtraGrid.GridControl gridTarifler;
        private DevExpress.XtraGrid.Views.Tile.TileView tarifKartlari;
        private DevExpress.XtraGrid.Columns.GridColumn colTarifAd;
        private DevExpress.XtraGrid.Columns.GridColumn colSure;
        private DevExpress.XtraGrid.Columns.GridColumn colPorsiyon;
        private DevExpress.XtraGrid.Columns.GridColumn colKaynak;
        private DevExpress.XtraGrid.Columns.GridColumn colTarifDurum;
        private DevExpress.XtraEditors.SplitContainerControl bolmeDetay;
        private DevExpress.XtraEditors.GroupControl grpHazirlanis;
        private DevExpress.XtraEditors.MemoEdit memoHazirlanis;
        private DevExpress.XtraEditors.GroupControl grpMalzemeler;
        private DevExpress.XtraGrid.GridControl gridTarifMalzemeleri;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewTarifMalzemeleri;
        private DevExpress.XtraGrid.Columns.GridColumn colMalzemeAdi;
        private DevExpress.XtraGrid.Columns.GridColumn colGereken;
        private DevExpress.XtraGrid.Columns.GridColumn colMevcut;
        private DevExpress.XtraGrid.Columns.GridColumn colMalzemeDurum;
    }
}
