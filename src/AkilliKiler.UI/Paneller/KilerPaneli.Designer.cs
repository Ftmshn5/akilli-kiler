namespace AkilliKiler.UI.Paneller
{
    partial class KilerPaneli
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
            this.txtAra = new DevExpress.XtraEditors.TextEdit();
            this.btnYeniMalzeme = new DevExpress.XtraEditors.SimpleButton();
            this.panelFiltre = new AkilliKiler.UI.Kontroller.AracCubugu();
            this.cipKategoriler = new AkilliKiler.UI.Kontroller.CipGrubu();
            this.btnKategoriler = new DevExpress.XtraEditors.SimpleButton();
            this.btnGorunum = new DevExpress.XtraEditors.SimpleButton();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.btnRapor = new DevExpress.XtraEditors.DropDownButton();
            this.gridMalzemeler = new DevExpress.XtraGrid.GridControl();
            this.kartGorunumu = new DevExpress.XtraGrid.Views.Tile.TileView();
            this.kcolAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kcolKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kcolKategoriId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.kcolDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tabloGorunumu = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMiktar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMinStok = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSkt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDurumKod = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategoriId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.yapayZekaKarti = new AkilliKiler.UI.Kontroller.YapayZekaKarti();
            ((System.ComponentModel.ISupportInitialize)(this.sayfaBasligi)).BeginInit();
            this.sayfaBasligi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAra.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelFiltre)).BeginInit();
            this.panelFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMalzemeler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kartGorunumu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabloGorunumu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yapayZekaKarti)).BeginInit();
            this.SuspendLayout();
            //
            // sayfaBasligi
            //
            this.sayfaBasligi.Baslik = "Kilerim";
            this.sayfaBasligi.Controls.Add(this.txtAra);
            this.sayfaBasligi.Controls.Add(this.btnYeniMalzeme);
            this.sayfaBasligi.Dock = System.Windows.Forms.DockStyle.Top;
            this.sayfaBasligi.Location = new System.Drawing.Point(0, 0);
            this.sayfaBasligi.Name = "sayfaBasligi";
            this.sayfaBasligi.Size = new System.Drawing.Size(1100, 84);
            this.sayfaBasligi.TabIndex = 0;
            //
            // txtAra
            //
            this.txtAra.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txtAra.Location = new System.Drawing.Point(678, 27);
            this.txtAra.Name = "txtAra";
            this.txtAra.Properties.AutoHeight = false;
            this.txtAra.Properties.NullValuePrompt = "Malzeme ara...";
            this.txtAra.Size = new System.Drawing.Size(240, 34);
            this.txtAra.TabIndex = 0;
            this.txtAra.EditValueChanged += new System.EventHandler(this.TxtAra_EditValueChanged);
            //
            // btnYeniMalzeme
            //
            this.btnYeniMalzeme.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnYeniMalzeme.Location = new System.Drawing.Point(930, 27);
            this.btnYeniMalzeme.Name = "btnYeniMalzeme";
            this.btnYeniMalzeme.Size = new System.Drawing.Size(150, 34);
            this.btnYeniMalzeme.TabIndex = 1;
            this.btnYeniMalzeme.Text = "Yeni malzeme";
            this.btnYeniMalzeme.Click += new System.EventHandler(this.BtnYeniMalzeme_Click);
            //
            // panelFiltre
            //
            this.panelFiltre.Controls.Add(this.cipKategoriler);
            this.panelFiltre.Controls.Add(this.btnKategoriler);
            this.panelFiltre.Controls.Add(this.btnGorunum);
            this.panelFiltre.Controls.Add(this.btnYenile);
            this.panelFiltre.Controls.Add(this.btnRapor);
            this.panelFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltre.Location = new System.Drawing.Point(0, 84);
            this.panelFiltre.Name = "panelFiltre";
            this.panelFiltre.Size = new System.Drawing.Size(1100, 52);
            this.panelFiltre.TabIndex = 1;
            //
            // cipKategoriler
            //
            this.cipKategoriler.Location = new System.Drawing.Point(16, 8);
            this.cipKategoriler.Name = "cipKategoriler";
            this.cipKategoriler.TabIndex = 0;
            this.cipKategoriler.SecimDegisti += new System.EventHandler(this.CipKategoriler_SecimDegisti);
            //
            // btnKategoriler
            //
            this.btnKategoriler.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.TabIndex = 1;
            this.btnKategoriler.Text = "Kategoriler";
            this.btnKategoriler.Click += new System.EventHandler(this.BtnKategoriler_Click);
            //
            // btnGorunum
            //
            this.btnGorunum.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnGorunum.Name = "btnGorunum";
            this.btnGorunum.TabIndex = 2;
            this.btnGorunum.Click += new System.EventHandler(this.BtnGorunum_Click);
            //
            // btnRapor
            //
            this.btnRapor.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.TabIndex = 3;
            this.btnRapor.Text = "Rapor (PDF)";
            //
            // btnYenile
            //
            this.btnYenile.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.TabIndex = 4;
            this.btnYenile.Click += new System.EventHandler(this.BtnYenile_Click);
            //
            // gridMalzemeler
            //
            this.gridMalzemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMalzemeler.Location = new System.Drawing.Point(0, 136);
            this.gridMalzemeler.MainView = this.kartGorunumu;
            this.gridMalzemeler.Name = "gridMalzemeler";
            this.gridMalzemeler.Size = new System.Drawing.Size(1100, 430);
            this.gridMalzemeler.TabIndex = 2;
            this.gridMalzemeler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.kartGorunumu,
            this.tabloGorunumu});
            //
            // kartGorunumu
            //
            this.kartGorunumu.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.kcolAd,
            this.kcolKategori,
            this.kcolKategoriId,
            this.kcolDurum});
            this.kartGorunumu.GridControl = this.gridMalzemeler;
            this.kartGorunumu.Name = "kartGorunumu";
            this.kartGorunumu.CustomDrawTile += new System.EventHandler<DevExpress.XtraGrid.Views.Tile.TileViewItemCustomDrawEventArgs>(this.KartGorunumu_CustomDrawTile);
            this.kartGorunumu.ItemDoubleClick += new DevExpress.XtraGrid.Views.Tile.TileViewItemClickEventHandler(this.KartGorunumu_ItemDoubleClick);
            this.kartGorunumu.ItemRightClick += new DevExpress.XtraGrid.Views.Tile.TileViewItemClickEventHandler(this.KartGorunumu_ItemRightClick);
            //
            // kcolAd
            //
            this.kcolAd.Caption = "Malzeme";
            this.kcolAd.FieldName = "Ad";
            this.kcolAd.Name = "kcolAd";
            this.kcolAd.Visible = true;
            this.kcolAd.VisibleIndex = 0;
            //
            // kcolKategori
            //
            this.kcolKategori.Caption = "Kategori";
            this.kcolKategori.FieldName = "KategoriAdi";
            this.kcolKategori.Name = "kcolKategori";
            this.kcolKategori.Visible = true;
            this.kcolKategori.VisibleIndex = 1;
            //
            // kcolKategoriId
            //
            this.kcolKategoriId.FieldName = "KategoriId";
            this.kcolKategoriId.Name = "kcolKategoriId";
            //
            // kcolDurum
            //
            this.kcolDurum.FieldName = "Durum";
            this.kcolDurum.Name = "kcolDurum";
            //
            // tabloGorunumu
            //
            this.tabloGorunumu.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colAd,
            this.colKategori,
            this.colTur,
            this.colMiktar,
            this.colMinStok,
            this.colSkt,
            this.colDurum,
            this.colDurumKod,
            this.colKategoriId});
            this.tabloGorunumu.GridControl = this.gridMalzemeler;
            this.tabloGorunumu.Name = "tabloGorunumu";
            this.tabloGorunumu.OptionsBehavior.Editable = false;
            this.tabloGorunumu.OptionsView.ShowGroupPanel = false;
            this.tabloGorunumu.OptionsView.ShowIndicator = false;
            this.tabloGorunumu.DoubleClick += new System.EventHandler(this.TabloGorunumu_DoubleClick);
            this.tabloGorunumu.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.TabloGorunumu_PopupMenuShowing);
            //
            // colAd
            //
            this.colAd.Caption = "Malzeme";
            this.colAd.FieldName = "Ad";
            this.colAd.Name = "colAd";
            this.colAd.Visible = true;
            this.colAd.VisibleIndex = 0;
            this.colAd.Width = 200;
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
            // colTur
            //
            this.colTur.Caption = "Tür";
            this.colTur.FieldName = "TurAdi";
            this.colTur.Name = "colTur";
            this.colTur.Visible = true;
            this.colTur.VisibleIndex = 2;
            this.colTur.Width = 110;
            //
            // colMiktar
            //
            this.colMiktar.Caption = "Stok";
            this.colMiktar.FieldName = "MiktarYazisi";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.Visible = true;
            this.colMiktar.VisibleIndex = 3;
            this.colMiktar.Width = 100;
            //
            // colMinStok
            //
            this.colMinStok.Caption = "Min. stok";
            this.colMinStok.FieldName = "MinStokYazisi";
            this.colMinStok.Name = "colMinStok";
            this.colMinStok.Visible = true;
            this.colMinStok.VisibleIndex = 4;
            this.colMinStok.Width = 100;
            //
            // colSkt
            //
            this.colSkt.Caption = "En yakın SKT";
            this.colSkt.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.colSkt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colSkt.FieldName = "EnYakinSkt";
            this.colSkt.Name = "colSkt";
            this.colSkt.Visible = true;
            this.colSkt.VisibleIndex = 5;
            this.colSkt.Width = 110;
            //
            // colDurum
            //
            this.colDurum.Caption = "Durum";
            this.colDurum.FieldName = "RozetMetni";
            this.colDurum.Name = "colDurum";
            this.colDurum.Visible = true;
            this.colDurum.VisibleIndex = 6;
            this.colDurum.Width = 130;
            //
            // colDurumKod
            //
            this.colDurumKod.FieldName = "Durum";
            this.colDurumKod.Name = "colDurumKod";
            //
            // colKategoriId
            //
            this.colKategoriId.FieldName = "KategoriId";
            this.colKategoriId.Name = "colKategoriId";
            //
            // yapayZekaKarti
            //
            this.yapayZekaKarti.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.yapayZekaKarti.Location = new System.Drawing.Point(0, 566);
            this.yapayZekaKarti.Name = "yapayZekaKarti";
            this.yapayZekaKarti.Size = new System.Drawing.Size(1100, 84);
            this.yapayZekaKarti.TabIndex = 3;
            this.yapayZekaKarti.TarifOnerTiklandi += new System.EventHandler(this.YapayZekaKarti_TarifOnerTiklandi);
            //
            // KilerPaneli
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridMalzemeler);
            this.Controls.Add(this.yapayZekaKarti);
            this.Controls.Add(this.panelFiltre);
            this.Controls.Add(this.sayfaBasligi);
            this.Name = "KilerPaneli";
            this.Size = new System.Drawing.Size(1100, 650);
            ((System.ComponentModel.ISupportInitialize)(this.sayfaBasligi)).EndInit();
            this.sayfaBasligi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtAra.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelFiltre)).EndInit();
            this.panelFiltre.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMalzemeler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kartGorunumu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabloGorunumu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yapayZekaKarti)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private AkilliKiler.UI.Kontroller.SayfaBasligi sayfaBasligi;
        private DevExpress.XtraEditors.TextEdit txtAra;
        private DevExpress.XtraEditors.SimpleButton btnYeniMalzeme;
        private AkilliKiler.UI.Kontroller.AracCubugu panelFiltre;
        private AkilliKiler.UI.Kontroller.CipGrubu cipKategoriler;
        private DevExpress.XtraEditors.SimpleButton btnKategoriler;
        private DevExpress.XtraEditors.SimpleButton btnGorunum;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.DropDownButton btnRapor;
        private DevExpress.XtraGrid.GridControl gridMalzemeler;
        private DevExpress.XtraGrid.Views.Tile.TileView kartGorunumu;
        private DevExpress.XtraGrid.Columns.GridColumn kcolAd;
        private DevExpress.XtraGrid.Columns.GridColumn kcolKategori;
        private DevExpress.XtraGrid.Columns.GridColumn kcolKategoriId;
        private DevExpress.XtraGrid.Columns.GridColumn kcolDurum;
        private DevExpress.XtraGrid.Views.Grid.GridView tabloGorunumu;
        private DevExpress.XtraGrid.Columns.GridColumn colAd;
        private DevExpress.XtraGrid.Columns.GridColumn colKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colMiktar;
        private DevExpress.XtraGrid.Columns.GridColumn colMinStok;
        private DevExpress.XtraGrid.Columns.GridColumn colSkt;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraGrid.Columns.GridColumn colDurumKod;
        private DevExpress.XtraGrid.Columns.GridColumn colKategoriId;
        private AkilliKiler.UI.Kontroller.YapayZekaKarti yapayZekaKarti;
    }
}
