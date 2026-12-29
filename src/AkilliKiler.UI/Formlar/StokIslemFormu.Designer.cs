namespace AkilliKiler.UI.Formlar
{
    partial class StokIslemFormu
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
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblMiktar = new DevExpress.XtraEditors.LabelControl();
            this.spnMiktar = new DevExpress.XtraEditors.SpinEdit();
            this.lblBirim = new DevExpress.XtraEditors.LabelControl();
            this.lblSkt = new DevExpress.XtraEditors.LabelControl();
            this.dteSkt = new DevExpress.XtraEditors.DateEdit();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.txtAciklama = new DevExpress.XtraEditors.TextEdit();
            this.btnTamam = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.spnMiktar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteSkt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteSkt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Location = new System.Drawing.Point(16, 16);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(60, 19);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Malzeme";
            //
            // lblMiktar
            //
            this.lblMiktar.Location = new System.Drawing.Point(16, 55);
            this.lblMiktar.Name = "lblMiktar";
            this.lblMiktar.Size = new System.Drawing.Size(43, 15);
            this.lblMiktar.TabIndex = 1;
            this.lblMiktar.Text = "Miktar *:";
            //
            // spnMiktar
            //
            this.spnMiktar.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.spnMiktar.Location = new System.Drawing.Point(160, 52);
            this.spnMiktar.Name = "spnMiktar";
            this.spnMiktar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnMiktar.Properties.DisplayFormat.FormatString = "0.###";
            this.spnMiktar.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnMiktar.Properties.IsFloatValue = true;
            this.spnMiktar.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.spnMiktar.Size = new System.Drawing.Size(150, 22);
            this.spnMiktar.TabIndex = 2;
            //
            // lblBirim
            //
            this.lblBirim.Location = new System.Drawing.Point(318, 55);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Size = new System.Drawing.Size(30, 15);
            this.lblBirim.TabIndex = 3;
            this.lblBirim.Text = "birim";
            //
            // lblSkt
            //
            this.lblSkt.Location = new System.Drawing.Point(16, 91);
            this.lblSkt.Name = "lblSkt";
            this.lblSkt.Size = new System.Drawing.Size(115, 15);
            this.lblSkt.TabIndex = 4;
            this.lblSkt.Text = "Son kullanma tarihi:";
            //
            // dteSkt
            //
            this.dteSkt.EditValue = null;
            this.dteSkt.Location = new System.Drawing.Point(160, 88);
            this.dteSkt.Name = "dteSkt";
            this.dteSkt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)});
            this.dteSkt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteSkt.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.dteSkt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteSkt.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            this.dteSkt.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dteSkt.Size = new System.Drawing.Size(150, 22);
            this.dteSkt.TabIndex = 5;
            //
            // lblAciklama
            //
            this.lblAciklama.Location = new System.Drawing.Point(16, 127);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(53, 15);
            this.lblAciklama.TabIndex = 6;
            this.lblAciklama.Text = "Açıklama:";
            //
            // txtAciklama
            //
            this.txtAciklama.Location = new System.Drawing.Point(160, 124);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Properties.MaxLength = 250;
            this.txtAciklama.Properties.NullValuePrompt = "İsteğe bağlı (ör. market, kahvaltı)";
            this.txtAciklama.Size = new System.Drawing.Size(232, 22);
            this.txtAciklama.TabIndex = 7;
            //
            // btnTamam
            //
            this.btnTamam.Location = new System.Drawing.Point(206, 172);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(90, 28);
            this.btnTamam.TabIndex = 8;
            this.btnTamam.Text = "Kaydet";
            this.btnTamam.Click += new System.EventHandler(this.BtnTamam_Click);
            //
            // btnIptal
            //
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(302, 172);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 28);
            this.btnIptal.TabIndex = 9;
            this.btnIptal.Text = "Vazgeç";
            //
            // StokIslemFormu
            //
            this.AcceptButton = this.btnTamam;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(408, 216);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.dteSkt);
            this.Controls.Add(this.lblSkt);
            this.Controls.Add(this.lblBirim);
            this.Controls.Add(this.spnMiktar);
            this.Controls.Add(this.lblMiktar);
            this.Controls.Add(this.lblBaslik);
            this.Name = "StokIslemFormu";
            this.Text = "Stok işlemi";
            ((System.ComponentModel.ISupportInitialize)(this.spnMiktar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteSkt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteSkt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblMiktar;
        private DevExpress.XtraEditors.SpinEdit spnMiktar;
        private DevExpress.XtraEditors.LabelControl lblBirim;
        private DevExpress.XtraEditors.LabelControl lblSkt;
        private DevExpress.XtraEditors.DateEdit dteSkt;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.TextEdit txtAciklama;
        private DevExpress.XtraEditors.SimpleButton btnTamam;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
