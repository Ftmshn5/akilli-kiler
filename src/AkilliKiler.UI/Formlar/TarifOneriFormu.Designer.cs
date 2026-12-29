namespace AkilliKiler.UI.Formlar
{
    partial class TarifOneriFormu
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
            this.panelUst = new DevExpress.XtraEditors.PanelControl();
            this.lblDurum = new DevExpress.XtraEditors.LabelControl();
            this.btnOneriAl = new DevExpress.XtraEditors.SimpleButton();
            this.spnTarifSayisi = new DevExpress.XtraEditors.SpinEdit();
            this.lblTarifSayisi = new DevExpress.XtraEditors.LabelControl();
            this.txtIstek = new DevExpress.XtraEditors.TextEdit();
            this.lblIstek = new DevExpress.XtraEditors.LabelControl();
            this.lblSaglayici = new DevExpress.XtraEditors.LabelControl();
            this.cmbSaglayici = new DevExpress.XtraEditors.ComboBoxEdit();
            this.panelAlt = new DevExpress.XtraEditors.PanelControl();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            this.btnEksikleriEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.bolme = new DevExpress.XtraEditors.SplitContainerControl();
            this.gridOneriler = new DevExpress.XtraGrid.GridControl();
            this.gridViewOneriler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSure = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPorsiyon = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.bolmeDetay = new DevExpress.XtraEditors.SplitContainerControl();
            this.grpHazirlanis = new DevExpress.XtraEditors.GroupControl();
            this.memoHazirlanis = new DevExpress.XtraEditors.MemoEdit();
            this.grpMalzemeler = new DevExpress.XtraEditors.GroupControl();
            this.gridMalzemeler = new DevExpress.XtraGrid.GridControl();
            this.gridViewMalzemeler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMalzemeAdi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGereken = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMevcut = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMalzemeDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).BeginInit();
            this.panelUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnTarifSayisi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIstek.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSaglayici.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelAlt)).BeginInit();
            this.panelAlt.SuspendLayout();
            this.bolme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridOneriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOneriler)).BeginInit();
            this.bolmeDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpHazirlanis)).BeginInit();
            this.grpHazirlanis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoHazirlanis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMalzemeler)).BeginInit();
            this.grpMalzemeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMalzemeler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMalzemeler)).BeginInit();
            this.SuspendLayout();
            //
            // panelUst
            //
            this.panelUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelUst.Controls.Add(this.lblDurum);
            this.panelUst.Controls.Add(this.btnOneriAl);
            this.panelUst.Controls.Add(this.spnTarifSayisi);
            this.panelUst.Controls.Add(this.lblTarifSayisi);
            this.panelUst.Controls.Add(this.txtIstek);
            this.panelUst.Controls.Add(this.lblIstek);
            this.panelUst.Controls.Add(this.lblSaglayici);
            this.panelUst.Controls.Add(this.cmbSaglayici);
            this.panelUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUst.Location = new System.Drawing.Point(0, 0);
            this.panelUst.Name = "panelUst";
            this.panelUst.Size = new System.Drawing.Size(1000, 92);
            this.panelUst.TabIndex = 0;
            //
            // lblIstek
            //
            this.lblIstek.Location = new System.Drawing.Point(12, 12);
            this.lblIstek.Name = "lblIstek";
            this.lblIstek.Size = new System.Drawing.Size(135, 15);
            this.lblIstek.TabIndex = 0;
            this.lblIstek.Text = "İsteğiniz (isteğe bağlı):";
            //
            // txtIstek
            //
            this.txtIstek.Location = new System.Drawing.Point(12, 33);
            this.txtIstek.Name = "txtIstek";
            this.txtIstek.Properties.MaxLength = 300;
            this.txtIstek.Properties.NullValuePrompt = "ör. vejetaryen, 30 dakikadan kısa, kahvaltılık";
            this.txtIstek.Size = new System.Drawing.Size(330, 22);
            this.txtIstek.TabIndex = 1;
            //
            // lblSaglayici
            //
            this.lblSaglayici.Location = new System.Drawing.Point(356, 12);
            this.lblSaglayici.Name = "lblSaglayici";
            this.lblSaglayici.Size = new System.Drawing.Size(64, 15);
            this.lblSaglayici.TabIndex = 6;
            this.lblSaglayici.Text = "Yapay zeka:";
            //
            // cmbSaglayici
            //
            this.cmbSaglayici.Location = new System.Drawing.Point(356, 33);
            this.cmbSaglayici.Name = "cmbSaglayici";
            this.cmbSaglayici.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbSaglayici.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbSaglayici.Size = new System.Drawing.Size(220, 22);
            this.cmbSaglayici.TabIndex = 7;
            this.cmbSaglayici.SelectedIndexChanged += new System.EventHandler(this.CmbSaglayici_SelectedIndexChanged);
            //
            // lblTarifSayisi
            //
            this.lblTarifSayisi.Location = new System.Drawing.Point(592, 12);
            this.lblTarifSayisi.Name = "lblTarifSayisi";
            this.lblTarifSayisi.Size = new System.Drawing.Size(66, 15);
            this.lblTarifSayisi.TabIndex = 2;
            this.lblTarifSayisi.Text = "Tarif sayısı:";
            //
            // spnTarifSayisi
            //
            this.spnTarifSayisi.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnTarifSayisi.Location = new System.Drawing.Point(592, 33);
            this.spnTarifSayisi.Name = "spnTarifSayisi";
            this.spnTarifSayisi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnTarifSayisi.Properties.IsFloatValue = false;
            this.spnTarifSayisi.Properties.MaxValue = new decimal(new int[] { 5, 0, 0, 0 });
            this.spnTarifSayisi.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnTarifSayisi.Size = new System.Drawing.Size(80, 22);
            this.spnTarifSayisi.TabIndex = 3;
            //
            // btnOneriAl
            //
            this.btnOneriAl.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOneriAl.Appearance.Options.UseFont = true;
            this.btnOneriAl.Location = new System.Drawing.Point(688, 30);
            this.btnOneriAl.Name = "btnOneriAl";
            this.btnOneriAl.Size = new System.Drawing.Size(140, 28);
            this.btnOneriAl.TabIndex = 4;
            this.btnOneriAl.Text = "Öneri al";
            this.btnOneriAl.Click += new System.EventHandler(this.BtnOneriAl_Click);
            //
            // lblDurum
            //
            this.lblDurum.Location = new System.Drawing.Point(12, 66);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(0, 15);
            this.lblDurum.TabIndex = 5;
            //
            // panelAlt
            //
            this.panelAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelAlt.Controls.Add(this.btnKapat);
            this.panelAlt.Controls.Add(this.btnEksikleriEkle);
            this.panelAlt.Controls.Add(this.btnKaydet);
            this.panelAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelAlt.Location = new System.Drawing.Point(0, 592);
            this.panelAlt.Name = "panelAlt";
            this.panelAlt.Size = new System.Drawing.Size(1000, 48);
            this.panelAlt.TabIndex = 2;
            //
            // btnKaydet
            //
            this.btnKaydet.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Appearance.Options.UseFont = true;
            this.btnKaydet.Location = new System.Drawing.Point(12, 10);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(170, 28);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Tariflerime kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            //
            // btnEksikleriEkle
            //
            this.btnEksikleriEkle.Location = new System.Drawing.Point(188, 10);
            this.btnEksikleriEkle.Name = "btnEksikleriEkle";
            this.btnEksikleriEkle.Size = new System.Drawing.Size(240, 28);
            this.btnEksikleriEkle.TabIndex = 1;
            this.btnEksikleriEkle.Text = "Eksikleri alışveriş listesine ekle";
            this.btnEksikleriEkle.Click += new System.EventHandler(this.BtnEksikleriEkle_Click);
            //
            // btnKapat
            //
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(898, 10);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(90, 28);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "Kapat";
            //
            // bolme
            //
            this.bolme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bolme.Location = new System.Drawing.Point(0, 92);
            this.bolme.Name = "bolme";
            this.bolme.Panel1.Controls.Add(this.gridOneriler);
            this.bolme.Panel1.Text = "Öneriler";
            this.bolme.Panel2.Controls.Add(this.bolmeDetay);
            this.bolme.Panel2.Text = "Detay";
            this.bolme.Size = new System.Drawing.Size(1000, 500);
            this.bolme.SplitterPosition = 540;
            this.bolme.TabIndex = 1;
            //
            // gridOneriler
            //
            this.gridOneriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridOneriler.Location = new System.Drawing.Point(0, 0);
            this.gridOneriler.MainView = this.gridViewOneriler;
            this.gridOneriler.Name = "gridOneriler";
            this.gridOneriler.Size = new System.Drawing.Size(430, 500);
            this.gridOneriler.TabIndex = 0;
            this.gridOneriler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewOneriler});
            //
            // gridViewOneriler
            //
            this.gridViewOneriler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colAd,
            this.colSure,
            this.colPorsiyon,
            this.colDurum});
            this.gridViewOneriler.GridControl = this.gridOneriler;
            this.gridViewOneriler.Name = "gridViewOneriler";
            this.gridViewOneriler.OptionsBehavior.Editable = false;
            this.gridViewOneriler.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewOneriler.OptionsView.ShowGroupPanel = false;
            this.gridViewOneriler.OptionsView.ShowIndicator = false;
            this.gridViewOneriler.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GridViewOneriler_CustomDrawCell);
            this.gridViewOneriler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.GridViewOneriler_FocusedRowChanged);
            //
            // colAd
            //
            this.colAd.Caption = "Önerilen tarif";
            this.colAd.FieldName = "Ad";
            this.colAd.Name = "colAd";
            this.colAd.Visible = true;
            this.colAd.VisibleIndex = 0;
            this.colAd.MinWidth = 150;
            this.colAd.Width = 220;
            //
            // colSure
            //
            this.colSure.Caption = "Süre (dk)";
            this.colSure.FieldName = "HazirlamaSuresiDk";
            this.colSure.Name = "colSure";
            this.colSure.Visible = true;
            this.colSure.VisibleIndex = 1;
            this.colSure.MinWidth = 90;
            this.colSure.Width = 90;
            //
            // colPorsiyon
            //
            this.colPorsiyon.Caption = "Porsiyon";
            this.colPorsiyon.FieldName = "Porsiyon";
            this.colPorsiyon.Name = "colPorsiyon";
            this.colPorsiyon.Visible = true;
            this.colPorsiyon.VisibleIndex = 2;
            this.colPorsiyon.MinWidth = 90;
            this.colPorsiyon.Width = 90;
            //
            // colDurum
            //
            this.colDurum.Caption = "Durum";
            this.colDurum.FieldName = "DurumMetni";
            this.colDurum.Name = "colDurum";
            this.colDurum.Visible = true;
            this.colDurum.VisibleIndex = 3;
            this.colDurum.MinWidth = 140;
            this.colDurum.Width = 140;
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
            this.bolmeDetay.Size = new System.Drawing.Size(560, 500);
            this.bolmeDetay.SplitterPosition = 240;
            this.bolmeDetay.TabIndex = 0;
            //
            // grpHazirlanis
            //
            this.grpHazirlanis.Controls.Add(this.memoHazirlanis);
            this.grpHazirlanis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHazirlanis.Location = new System.Drawing.Point(0, 0);
            this.grpHazirlanis.Name = "grpHazirlanis";
            this.grpHazirlanis.Size = new System.Drawing.Size(560, 240);
            this.grpHazirlanis.TabIndex = 0;
            this.grpHazirlanis.Text = "Neden önerildi ve hazırlanışı";
            //
            // memoHazirlanis
            //
            this.memoHazirlanis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoHazirlanis.Location = new System.Drawing.Point(2, 23);
            this.memoHazirlanis.Name = "memoHazirlanis";
            this.memoHazirlanis.Properties.ReadOnly = true;
            this.memoHazirlanis.Size = new System.Drawing.Size(556, 215);
            this.memoHazirlanis.TabIndex = 0;
            //
            // grpMalzemeler
            //
            this.grpMalzemeler.Controls.Add(this.gridMalzemeler);
            this.grpMalzemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMalzemeler.Location = new System.Drawing.Point(0, 0);
            this.grpMalzemeler.Name = "grpMalzemeler";
            this.grpMalzemeler.Size = new System.Drawing.Size(560, 250);
            this.grpMalzemeler.TabIndex = 0;
            this.grpMalzemeler.Text = "Malzemeler";
            //
            // gridMalzemeler
            //
            this.gridMalzemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMalzemeler.Location = new System.Drawing.Point(2, 23);
            this.gridMalzemeler.MainView = this.gridViewMalzemeler;
            this.gridMalzemeler.Name = "gridMalzemeler";
            this.gridMalzemeler.Size = new System.Drawing.Size(556, 225);
            this.gridMalzemeler.TabIndex = 0;
            this.gridMalzemeler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewMalzemeler});
            //
            // gridViewMalzemeler
            //
            this.gridViewMalzemeler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMalzemeAdi,
            this.colGereken,
            this.colMevcut,
            this.colMalzemeDurum});
            this.gridViewMalzemeler.GridControl = this.gridMalzemeler;
            this.gridViewMalzemeler.Name = "gridViewMalzemeler";
            this.gridViewMalzemeler.OptionsBehavior.Editable = false;
            this.gridViewMalzemeler.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewMalzemeler.OptionsView.ShowGroupPanel = false;
            this.gridViewMalzemeler.OptionsView.ShowIndicator = false;
            this.gridViewMalzemeler.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GridViewMalzemeler_CustomDrawCell);
            //
            // colMalzemeAdi
            //
            this.colMalzemeAdi.Caption = "Malzeme";
            this.colMalzemeAdi.FieldName = "MalzemeAdi";
            this.colMalzemeAdi.Name = "colMalzemeAdi";
            this.colMalzemeAdi.Visible = true;
            this.colMalzemeAdi.VisibleIndex = 0;
            this.colMalzemeAdi.MinWidth = 100;
            this.colMalzemeAdi.Width = 130;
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
            // TarifOneriFormu
            //
            this.AcceptButton = this.btnOneriAl;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(1140, 640);
            this.Controls.Add(this.bolme);
            this.Controls.Add(this.panelAlt);
            this.Controls.Add(this.panelUst);
            this.Name = "TarifOneriFormu";
            this.Text = "Ne pişirsem?";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TarifOneriFormu_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.panelUst)).EndInit();
            this.panelUst.ResumeLayout(false);
            this.panelUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnTarifSayisi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtIstek.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSaglayici.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelAlt)).EndInit();
            this.panelAlt.ResumeLayout(false);
            this.bolme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridOneriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOneriler)).EndInit();
            this.bolmeDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpHazirlanis)).EndInit();
            this.grpHazirlanis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoHazirlanis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMalzemeler)).EndInit();
            this.grpMalzemeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMalzemeler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMalzemeler)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelUst;
        private DevExpress.XtraEditors.LabelControl lblIstek;
        private DevExpress.XtraEditors.TextEdit txtIstek;
        private DevExpress.XtraEditors.LabelControl lblSaglayici;
        private DevExpress.XtraEditors.ComboBoxEdit cmbSaglayici;
        private DevExpress.XtraEditors.LabelControl lblTarifSayisi;
        private DevExpress.XtraEditors.SpinEdit spnTarifSayisi;
        private DevExpress.XtraEditors.SimpleButton btnOneriAl;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.PanelControl panelAlt;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnEksikleriEkle;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraEditors.SplitContainerControl bolme;
        private DevExpress.XtraGrid.GridControl gridOneriler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewOneriler;
        private DevExpress.XtraGrid.Columns.GridColumn colAd;
        private DevExpress.XtraGrid.Columns.GridColumn colSure;
        private DevExpress.XtraGrid.Columns.GridColumn colPorsiyon;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraEditors.SplitContainerControl bolmeDetay;
        private DevExpress.XtraEditors.GroupControl grpHazirlanis;
        private DevExpress.XtraEditors.MemoEdit memoHazirlanis;
        private DevExpress.XtraEditors.GroupControl grpMalzemeler;
        private DevExpress.XtraGrid.GridControl gridMalzemeler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewMalzemeler;
        private DevExpress.XtraGrid.Columns.GridColumn colMalzemeAdi;
        private DevExpress.XtraGrid.Columns.GridColumn colGereken;
        private DevExpress.XtraGrid.Columns.GridColumn colMevcut;
        private DevExpress.XtraGrid.Columns.GridColumn colMalzemeDurum;
    }
}
