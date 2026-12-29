namespace AkilliKiler.UI.Formlar
{
    partial class MalzemeDuzenleFormu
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
            this.lblKategori = new DevExpress.XtraEditors.LabelControl();
            this.lkpKategori = new DevExpress.XtraEditors.LookUpEdit();
            this.lblBirim = new DevExpress.XtraEditors.LabelControl();
            this.cmbBirim = new DevExpress.XtraEditors.ImageComboBoxEdit();
            this.lblMinStok = new DevExpress.XtraEditors.LabelControl();
            this.spnMinStok = new DevExpress.XtraEditors.SpinEdit();
            this.lblTur = new DevExpress.XtraEditors.LabelControl();
            this.rdgTur = new DevExpress.XtraEditors.RadioGroup();
            this.btnTamam = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbBirim.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnMinStok.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdgTur.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // lblAd
            //
            this.lblAd.Location = new System.Drawing.Point(16, 19);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(22, 15);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Ad *:";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(140, 16);
            this.txtAd.Name = "txtAd";
            this.txtAd.Properties.MaxLength = 100;
            this.txtAd.Size = new System.Drawing.Size(380, 22);
            this.txtAd.TabIndex = 1;
            //
            // lblKategori
            //
            this.lblKategori.Location = new System.Drawing.Point(16, 53);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(55, 15);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori *:";
            //
            // lkpKategori
            //
            this.lkpKategori.Location = new System.Drawing.Point(140, 50);
            this.lkpKategori.Name = "lkpKategori";
            this.lkpKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpKategori.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Kategori")});
            this.lkpKategori.Properties.DisplayMember = "Ad";
            this.lkpKategori.Properties.NullText = "Kategori seçin";
            this.lkpKategori.Properties.ShowHeader = false;
            this.lkpKategori.Properties.ValueMember = "Id";
            this.lkpKategori.Size = new System.Drawing.Size(380, 22);
            this.lkpKategori.TabIndex = 3;
            //
            // lblBirim
            //
            this.lblBirim.Location = new System.Drawing.Point(16, 87);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Size = new System.Drawing.Size(39, 15);
            this.lblBirim.TabIndex = 4;
            this.lblBirim.Text = "Birim *:";
            //
            // cmbBirim
            //
            this.cmbBirim.Location = new System.Drawing.Point(140, 84);
            this.cmbBirim.Name = "cmbBirim";
            this.cmbBirim.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbBirim.Size = new System.Drawing.Size(150, 22);
            this.cmbBirim.TabIndex = 5;
            //
            // lblMinStok
            //
            this.lblMinStok.Location = new System.Drawing.Point(16, 121);
            this.lblMinStok.Name = "lblMinStok";
            this.lblMinStok.Size = new System.Drawing.Size(84, 15);
            this.lblMinStok.TabIndex = 6;
            this.lblMinStok.Text = "Minimum stok:";
            //
            // spnMinStok
            //
            this.spnMinStok.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.spnMinStok.Location = new System.Drawing.Point(140, 118);
            this.spnMinStok.Name = "spnMinStok";
            this.spnMinStok.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnMinStok.Properties.DisplayFormat.FormatString = "0.###";
            this.spnMinStok.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnMinStok.Properties.IsFloatValue = true;
            this.spnMinStok.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.spnMinStok.Size = new System.Drawing.Size(150, 22);
            this.spnMinStok.TabIndex = 7;
            this.spnMinStok.ToolTip = "Kuru gıdalarda stok bu miktara inince 'Azalıyor' uyarısı verilir.";
            //
            // lblTur
            //
            this.lblTur.Location = new System.Drawing.Point(16, 157);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(30, 15);
            this.lblTur.TabIndex = 8;
            this.lblTur.Text = "Tür *:";
            //
            // rdgTur
            //
            this.rdgTur.Location = new System.Drawing.Point(140, 152);
            this.rdgTur.Name = "rdgTur";
            this.rdgTur.Properties.Columns = 1;
            this.rdgTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "Bozulabilir – son kullanma tarihine göre takip"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "Kuru gıda – minimum stoğa göre takip")});
            this.rdgTur.Size = new System.Drawing.Size(380, 56);
            this.rdgTur.TabIndex = 9;
            //
            // btnTamam
            //
            this.btnTamam.Location = new System.Drawing.Point(334, 228);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(90, 28);
            this.btnTamam.TabIndex = 10;
            this.btnTamam.Text = "Kaydet";
            this.btnTamam.Click += new System.EventHandler(this.BtnTamam_Click);
            //
            // btnIptal
            //
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(430, 228);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 28);
            this.btnIptal.TabIndex = 11;
            this.btnIptal.Text = "Vazgeç";
            //
            // MalzemeDuzenleFormu
            //
            this.AcceptButton = this.btnTamam;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(536, 272);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.rdgTur);
            this.Controls.Add(this.lblTur);
            this.Controls.Add(this.spnMinStok);
            this.Controls.Add(this.lblMinStok);
            this.Controls.Add(this.cmbBirim);
            this.Controls.Add(this.lblBirim);
            this.Controls.Add(this.lkpKategori);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblAd);
            this.Name = "MalzemeDuzenleFormu";
            this.Text = "Malzeme";
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbBirim.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnMinStok.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdgTur.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.LookUpEdit lkpKategori;
        private DevExpress.XtraEditors.LabelControl lblBirim;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbBirim;
        private DevExpress.XtraEditors.LabelControl lblMinStok;
        private DevExpress.XtraEditors.SpinEdit spnMinStok;
        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.RadioGroup rdgTur;
        private DevExpress.XtraEditors.SimpleButton btnTamam;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
