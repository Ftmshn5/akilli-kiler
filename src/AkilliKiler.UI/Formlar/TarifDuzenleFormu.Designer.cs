namespace AkilliKiler.UI.Formlar
{
    partial class TarifDuzenleFormu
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblAd = new DevExpress.XtraEditors.LabelControl();
            this.txtAd = new DevExpress.XtraEditors.TextEdit();
            this.lblSure = new DevExpress.XtraEditors.LabelControl();
            this.spnSure = new DevExpress.XtraEditors.SpinEdit();
            this.lblPorsiyon = new DevExpress.XtraEditors.LabelControl();
            this.spnPorsiyon = new DevExpress.XtraEditors.SpinEdit();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.memoAciklama = new DevExpress.XtraEditors.MemoEdit();
            this.lblMalzemeler = new DevExpress.XtraEditors.LabelControl();
            this.btnSatirSil = new DevExpress.XtraEditors.SimpleButton();
            this.gridSatirlar = new DevExpress.XtraGrid.GridControl();
            this.gridViewSatirlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colSatirMalzeme = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repoMalzeme = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.colSatirMiktar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repoMiktar = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colSatirBirim = new DevExpress.XtraGrid.Columns.GridColumn();
            this.lblIpucu = new DevExpress.XtraEditors.LabelControl();
            this.btnTamam = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSure.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnPorsiyon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAciklama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSatirlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSatirlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoMalzeme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoMiktar)).BeginInit();
            this.SuspendLayout();
            //
            // lblAd
            //
            this.lblAd.Location = new System.Drawing.Point(16, 19);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(55, 15);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Tarif adı *:";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(130, 16);
            this.txtAd.Name = "txtAd";
            this.txtAd.Properties.MaxLength = 150;
            this.txtAd.Size = new System.Drawing.Size(450, 22);
            this.txtAd.TabIndex = 1;
            //
            // lblSure
            //
            this.lblSure.Location = new System.Drawing.Point(16, 53);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(88, 15);
            this.lblSure.TabIndex = 2;
            this.lblSure.Text = "Hazırlama (dk):";
            //
            // spnSure
            //
            this.spnSure.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.spnSure.Location = new System.Drawing.Point(130, 50);
            this.spnSure.Name = "spnSure";
            this.spnSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnSure.Properties.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.spnSure.Properties.IsFloatValue = false;
            this.spnSure.Properties.MaxValue = new decimal(new int[] { 1440, 0, 0, 0 });
            this.spnSure.Size = new System.Drawing.Size(90, 22);
            this.spnSure.TabIndex = 3;
            //
            // lblPorsiyon
            //
            this.lblPorsiyon.Location = new System.Drawing.Point(244, 53);
            this.lblPorsiyon.Name = "lblPorsiyon";
            this.lblPorsiyon.Size = new System.Drawing.Size(60, 15);
            this.lblPorsiyon.TabIndex = 4;
            this.lblPorsiyon.Text = "Porsiyon *:";
            //
            // spnPorsiyon
            //
            this.spnPorsiyon.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnPorsiyon.Location = new System.Drawing.Point(320, 50);
            this.spnPorsiyon.Name = "spnPorsiyon";
            this.spnPorsiyon.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnPorsiyon.Properties.IsFloatValue = false;
            this.spnPorsiyon.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            this.spnPorsiyon.Size = new System.Drawing.Size(80, 22);
            this.spnPorsiyon.TabIndex = 5;
            //
            // lblAciklama
            //
            this.lblAciklama.Location = new System.Drawing.Point(16, 87);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(64, 15);
            this.lblAciklama.TabIndex = 6;
            this.lblAciklama.Text = "Hazırlanışı:";
            //
            // memoAciklama
            //
            this.memoAciklama.Location = new System.Drawing.Point(130, 84);
            this.memoAciklama.Name = "memoAciklama";
            this.memoAciklama.Properties.MaxLength = 4000;
            this.memoAciklama.Size = new System.Drawing.Size(450, 110);
            this.memoAciklama.TabIndex = 7;
            //
            // lblMalzemeler
            //
            this.lblMalzemeler.Location = new System.Drawing.Point(16, 209);
            this.lblMalzemeler.Name = "lblMalzemeler";
            this.lblMalzemeler.Size = new System.Drawing.Size(72, 15);
            this.lblMalzemeler.TabIndex = 8;
            this.lblMalzemeler.Text = "Malzemeler *:";
            //
            // btnSatirSil
            //
            this.btnSatirSil.Location = new System.Drawing.Point(16, 234);
            this.btnSatirSil.Name = "btnSatirSil";
            this.btnSatirSil.Size = new System.Drawing.Size(104, 28);
            this.btnSatirSil.TabIndex = 9;
            this.btnSatirSil.Text = "Satırı sil";
            this.btnSatirSil.Click += new System.EventHandler(this.BtnSatirSil_Click);
            //
            // gridSatirlar
            //
            this.gridSatirlar.Location = new System.Drawing.Point(130, 206);
            this.gridSatirlar.MainView = this.gridViewSatirlar;
            this.gridSatirlar.Name = "gridSatirlar";
            this.gridSatirlar.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repoMalzeme,
            this.repoMiktar});
            this.gridSatirlar.Size = new System.Drawing.Size(450, 240);
            this.gridSatirlar.TabIndex = 10;
            this.gridSatirlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewSatirlar});
            //
            // gridViewSatirlar
            //
            this.gridViewSatirlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colSatirMalzeme,
            this.colSatirMiktar,
            this.colSatirBirim});
            this.gridViewSatirlar.GridControl = this.gridSatirlar;
            this.gridViewSatirlar.Name = "gridViewSatirlar";
            this.gridViewSatirlar.NewItemRowText = "Malzeme eklemek için buraya tıklayın";
            this.gridViewSatirlar.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.gridViewSatirlar.OptionsView.ShowGroupPanel = false;
            this.gridViewSatirlar.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.GridViewSatirlar_CustomUnboundColumnData);
            //
            // colSatirMalzeme
            //
            this.colSatirMalzeme.Caption = "Malzeme";
            this.colSatirMalzeme.ColumnEdit = this.repoMalzeme;
            this.colSatirMalzeme.FieldName = "MalzemeId";
            this.colSatirMalzeme.Name = "colSatirMalzeme";
            this.colSatirMalzeme.Visible = true;
            this.colSatirMalzeme.VisibleIndex = 0;
            this.colSatirMalzeme.Width = 230;
            //
            // repoMalzeme
            //
            this.repoMalzeme.AutoHeight = false;
            this.repoMalzeme.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repoMalzeme.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Malzeme"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("MiktarYazisi", "Stokta")});
            this.repoMalzeme.DisplayMember = "Ad";
            this.repoMalzeme.Name = "repoMalzeme";
            this.repoMalzeme.NullText = "Malzeme seçin";
            this.repoMalzeme.ValueMember = "Id";
            //
            // colSatirMiktar
            //
            this.colSatirMiktar.Caption = "Miktar";
            this.colSatirMiktar.ColumnEdit = this.repoMiktar;
            this.colSatirMiktar.FieldName = "Miktar";
            this.colSatirMiktar.Name = "colSatirMiktar";
            this.colSatirMiktar.Visible = true;
            this.colSatirMiktar.VisibleIndex = 1;
            this.colSatirMiktar.Width = 110;
            //
            // repoMiktar
            //
            this.repoMiktar.AutoHeight = false;
            this.repoMiktar.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repoMiktar.DisplayFormat.FormatString = "0.###";
            this.repoMiktar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repoMiktar.IsFloatValue = true;
            this.repoMiktar.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.repoMiktar.Name = "repoMiktar";
            //
            // colSatirBirim
            //
            this.colSatirBirim.Caption = "Birim";
            this.colSatirBirim.FieldName = "Birim";
            this.colSatirBirim.Name = "colSatirBirim";
            this.colSatirBirim.OptionsColumn.AllowEdit = false;
            this.colSatirBirim.OptionsColumn.AllowFocus = false;
            this.colSatirBirim.UnboundDataType = typeof(string);
            this.colSatirBirim.Visible = true;
            this.colSatirBirim.VisibleIndex = 2;
            this.colSatirBirim.Width = 70;
            //
            // lblIpucu
            //
            this.lblIpucu.Appearance.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblIpucu.Appearance.Options.UseForeColor = true;
            this.lblIpucu.Location = new System.Drawing.Point(130, 452);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(340, 15);
            this.lblIpucu.TabIndex = 11;
            this.lblIpucu.Text = "Yeni malzeme için tablonun en altındaki boş satırı kullanın.";
            //
            // btnTamam
            //
            this.btnTamam.Location = new System.Drawing.Point(394, 482);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(90, 28);
            this.btnTamam.TabIndex = 12;
            this.btnTamam.Text = "Kaydet";
            this.btnTamam.Click += new System.EventHandler(this.BtnTamam_Click);
            //
            // btnIptal
            //
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(490, 482);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 28);
            this.btnIptal.TabIndex = 13;
            this.btnIptal.Text = "Vazgeç";
            //
            // TarifDuzenleFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(596, 526);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.lblIpucu);
            this.Controls.Add(this.gridSatirlar);
            this.Controls.Add(this.btnSatirSil);
            this.Controls.Add(this.lblMalzemeler);
            this.Controls.Add(this.memoAciklama);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.spnPorsiyon);
            this.Controls.Add(this.lblPorsiyon);
            this.Controls.Add(this.spnSure);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblAd);
            this.Name = "TarifDuzenleFormu";
            this.Text = "Tarif";
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSure.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnPorsiyon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAciklama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSatirlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewSatirlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoMalzeme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repoMiktar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.SpinEdit spnSure;
        private DevExpress.XtraEditors.LabelControl lblPorsiyon;
        private DevExpress.XtraEditors.SpinEdit spnPorsiyon;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.MemoEdit memoAciklama;
        private DevExpress.XtraEditors.LabelControl lblMalzemeler;
        private DevExpress.XtraEditors.SimpleButton btnSatirSil;
        private DevExpress.XtraGrid.GridControl gridSatirlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSatirlar;
        private DevExpress.XtraGrid.Columns.GridColumn colSatirMalzeme;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repoMalzeme;
        private DevExpress.XtraGrid.Columns.GridColumn colSatirMiktar;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repoMiktar;
        private DevExpress.XtraGrid.Columns.GridColumn colSatirBirim;
        private DevExpress.XtraEditors.LabelControl lblIpucu;
        private DevExpress.XtraEditors.SimpleButton btnTamam;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
