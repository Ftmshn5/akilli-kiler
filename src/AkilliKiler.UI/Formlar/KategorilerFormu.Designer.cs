namespace AkilliKiler.UI.Formlar
{
    partial class KategorilerFormu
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
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.lstKategoriler = new DevExpress.XtraEditors.ListBoxControl();
            this.btnYenidenAdlandir = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lstKategoriler)).BeginInit();
            this.SuspendLayout();
            //
            // lblAd
            //
            this.lblAd.Location = new System.Drawing.Point(16, 14);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(74, 15);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Kategori adı:";
            //
            // txtAd
            //
            this.txtAd.Location = new System.Drawing.Point(16, 34);
            this.txtAd.Name = "txtAd";
            this.txtAd.Properties.MaxLength = 50;
            this.txtAd.Size = new System.Drawing.Size(230, 22);
            this.txtAd.TabIndex = 1;
            //
            // btnEkle
            //
            this.btnEkle.Location = new System.Drawing.Point(258, 31);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(120, 28);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Yeni ekle";
            this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);
            //
            // lstKategoriler
            //
            this.lstKategoriler.DisplayMember = "Ad";
            this.lstKategoriler.Location = new System.Drawing.Point(16, 68);
            this.lstKategoriler.Name = "lstKategoriler";
            this.lstKategoriler.Size = new System.Drawing.Size(230, 230);
            this.lstKategoriler.TabIndex = 3;
            this.lstKategoriler.ValueMember = "Id";
            this.lstKategoriler.SelectedIndexChanged += new System.EventHandler(this.LstKategoriler_SelectedIndexChanged);
            //
            // btnYenidenAdlandir
            //
            this.btnYenidenAdlandir.Location = new System.Drawing.Point(258, 68);
            this.btnYenidenAdlandir.Name = "btnYenidenAdlandir";
            this.btnYenidenAdlandir.Size = new System.Drawing.Size(120, 28);
            this.btnYenidenAdlandir.TabIndex = 4;
            this.btnYenidenAdlandir.Text = "Yeniden adlandır";
            this.btnYenidenAdlandir.Click += new System.EventHandler(this.BtnYenidenAdlandir_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(258, 102);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(120, 28);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            //
            // btnKapat
            //
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(258, 270);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(120, 28);
            this.btnKapat.TabIndex = 6;
            this.btnKapat.Text = "Kapat";
            //
            // KategorilerFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(394, 314);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnYenidenAdlandir);
            this.Controls.Add(this.lstKategoriler);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblAd);
            this.Name = "KategorilerFormu";
            this.Text = "Kategoriler";
            this.Shown += new System.EventHandler(this.KategorilerFormu_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lstKategoriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.ListBoxControl lstKategoriler;
        private DevExpress.XtraEditors.SimpleButton btnYenidenAdlandir;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
