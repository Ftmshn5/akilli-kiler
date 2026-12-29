namespace AkilliKiler.UI.Formlar
{
    partial class AlisverisKalemiFormu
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
            this.lblMalzeme = new DevExpress.XtraEditors.LabelControl();
            this.lkpMalzeme = new DevExpress.XtraEditors.LookUpEdit();
            this.lblMiktar = new DevExpress.XtraEditors.LabelControl();
            this.spnMiktar = new DevExpress.XtraEditors.SpinEdit();
            this.lblBirim = new DevExpress.XtraEditors.LabelControl();
            this.btnTamam = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.lkpMalzeme.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnMiktar.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // lblMalzeme
            //
            this.lblMalzeme.Location = new System.Drawing.Point(16, 19);
            this.lblMalzeme.Name = "lblMalzeme";
            this.lblMalzeme.Size = new System.Drawing.Size(58, 15);
            this.lblMalzeme.TabIndex = 0;
            this.lblMalzeme.Text = "Malzeme *:";
            //
            // lkpMalzeme
            //
            this.lkpMalzeme.Location = new System.Drawing.Point(110, 16);
            this.lkpMalzeme.Name = "lkpMalzeme";
            this.lkpMalzeme.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpMalzeme.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Malzeme"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("MiktarYazisi", "Stokta"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DurumMetni", "Durum")});
            this.lkpMalzeme.Properties.DisplayMember = "Ad";
            this.lkpMalzeme.Properties.NullText = "";
            this.lkpMalzeme.Properties.NullValuePrompt = "Malzeme seçin";
            this.lkpMalzeme.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoFilter;
            this.lkpMalzeme.Properties.ValueMember = "Id";
            this.lkpMalzeme.Size = new System.Drawing.Size(260, 22);
            this.lkpMalzeme.TabIndex = 1;
            this.lkpMalzeme.EditValueChanged += new System.EventHandler(this.LkpMalzeme_EditValueChanged);
            //
            // lblMiktar
            //
            this.lblMiktar.Location = new System.Drawing.Point(16, 55);
            this.lblMiktar.Name = "lblMiktar";
            this.lblMiktar.Size = new System.Drawing.Size(43, 15);
            this.lblMiktar.TabIndex = 2;
            this.lblMiktar.Text = "Miktar *:";
            //
            // spnMiktar
            //
            this.spnMiktar.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnMiktar.Location = new System.Drawing.Point(110, 52);
            this.spnMiktar.Name = "spnMiktar";
            this.spnMiktar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnMiktar.Properties.DisplayFormat.FormatString = "0.###";
            this.spnMiktar.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnMiktar.Properties.IsFloatValue = true;
            this.spnMiktar.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.spnMiktar.Size = new System.Drawing.Size(150, 22);
            this.spnMiktar.TabIndex = 3;
            //
            // lblBirim
            //
            this.lblBirim.Location = new System.Drawing.Point(268, 55);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Size = new System.Drawing.Size(0, 15);
            this.lblBirim.TabIndex = 4;
            //
            // btnTamam
            //
            this.btnTamam.Location = new System.Drawing.Point(184, 100);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(90, 28);
            this.btnTamam.TabIndex = 5;
            this.btnTamam.Text = "Ekle";
            this.btnTamam.Click += new System.EventHandler(this.BtnTamam_Click);
            //
            // btnIptal
            //
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(280, 100);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 28);
            this.btnIptal.TabIndex = 6;
            this.btnIptal.Text = "Vazgeç";
            //
            // AlisverisKalemiFormu
            //
            this.AcceptButton = this.btnTamam;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(388, 144);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.lblBirim);
            this.Controls.Add(this.spnMiktar);
            this.Controls.Add(this.lblMiktar);
            this.Controls.Add(this.lkpMalzeme);
            this.Controls.Add(this.lblMalzeme);
            this.Name = "AlisverisKalemiFormu";
            this.Text = "Alışveriş listesine ekle";
            ((System.ComponentModel.ISupportInitialize)(this.lkpMalzeme.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnMiktar.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblMalzeme;
        private DevExpress.XtraEditors.LookUpEdit lkpMalzeme;
        private DevExpress.XtraEditors.LabelControl lblMiktar;
        private DevExpress.XtraEditors.SpinEdit spnMiktar;
        private DevExpress.XtraEditors.LabelControl lblBirim;
        private DevExpress.XtraEditors.SimpleButton btnTamam;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
