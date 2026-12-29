namespace AkilliKiler.UI.Formlar
{
    partial class PartilerFormu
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
            this.gridPartiler = new DevExpress.XtraGrid.GridControl();
            this.gridViewPartiler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMiktar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSkt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEklenme = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelAlt = new DevExpress.XtraEditors.PanelControl();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            this.btnAtigaAyir = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridPartiler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPartiler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelAlt)).BeginInit();
            this.panelAlt.SuspendLayout();
            this.SuspendLayout();
            //
            // gridPartiler
            //
            this.gridPartiler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPartiler.Location = new System.Drawing.Point(0, 0);
            this.gridPartiler.MainView = this.gridViewPartiler;
            this.gridPartiler.Name = "gridPartiler";
            this.gridPartiler.Size = new System.Drawing.Size(640, 300);
            this.gridPartiler.TabIndex = 0;
            this.gridPartiler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewPartiler});
            //
            // gridViewPartiler
            //
            this.gridViewPartiler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMiktar,
            this.colSkt,
            this.colDurum,
            this.colEklenme});
            this.gridViewPartiler.GridControl = this.gridPartiler;
            this.gridViewPartiler.Name = "gridViewPartiler";
            this.gridViewPartiler.OptionsBehavior.Editable = false;
            this.gridViewPartiler.OptionsView.ShowGroupPanel = false;
            this.gridViewPartiler.OptionsView.ShowIndicator = false;
            this.gridViewPartiler.CustomDrawCell += new DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventHandler(this.GridViewPartiler_CustomDrawCell);
            this.gridViewPartiler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.GridViewPartiler_FocusedRowChanged);
            //
            // colMiktar
            //
            this.colMiktar.Caption = "Miktar";
            this.colMiktar.FieldName = "MiktarYazisi";
            this.colMiktar.Name = "colMiktar";
            this.colMiktar.Visible = true;
            this.colMiktar.VisibleIndex = 0;
            //
            // colSkt
            //
            this.colSkt.Caption = "Son kullanma tarihi";
            this.colSkt.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.colSkt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colSkt.FieldName = "SonKullanmaTarihi";
            this.colSkt.Name = "colSkt";
            this.colSkt.Visible = true;
            this.colSkt.VisibleIndex = 1;
            //
            // colDurum
            //
            this.colDurum.Caption = "Durum";
            this.colDurum.FieldName = "SktDurumu";
            this.colDurum.Name = "colDurum";
            this.colDurum.Visible = true;
            this.colDurum.VisibleIndex = 2;
            //
            // colEklenme
            //
            this.colEklenme.Caption = "Eklenme";
            this.colEklenme.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.colEklenme.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colEklenme.FieldName = "EklenmeTarihi";
            this.colEklenme.Name = "colEklenme";
            this.colEklenme.Visible = true;
            this.colEklenme.VisibleIndex = 3;
            //
            // panelAlt
            //
            this.panelAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelAlt.Controls.Add(this.btnKapat);
            this.panelAlt.Controls.Add(this.btnAtigaAyir);
            this.panelAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelAlt.Location = new System.Drawing.Point(0, 300);
            this.panelAlt.Name = "panelAlt";
            this.panelAlt.Size = new System.Drawing.Size(640, 52);
            this.panelAlt.TabIndex = 1;
            //
            // btnAtigaAyir
            //
            this.btnAtigaAyir.Location = new System.Drawing.Point(12, 11);
            this.btnAtigaAyir.Name = "btnAtigaAyir";
            this.btnAtigaAyir.Size = new System.Drawing.Size(170, 30);
            this.btnAtigaAyir.TabIndex = 0;
            this.btnAtigaAyir.Text = "Partiyi atığa ayır";
            this.btnAtigaAyir.Click += new System.EventHandler(this.BtnAtigaAyir_Click);
            //
            // btnKapat
            //
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(538, 11);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(90, 30);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "Kapat";
            //
            // PartilerFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(640, 352);
            this.Controls.Add(this.gridPartiler);
            this.Controls.Add(this.panelAlt);
            this.Name = "PartilerFormu";
            this.Text = "Stok partileri";
            this.Shown += new System.EventHandler(this.PartilerFormu_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.gridPartiler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPartiler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelAlt)).EndInit();
            this.panelAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridPartiler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewPartiler;
        private DevExpress.XtraGrid.Columns.GridColumn colMiktar;
        private DevExpress.XtraGrid.Columns.GridColumn colSkt;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraGrid.Columns.GridColumn colEklenme;
        private DevExpress.XtraEditors.PanelControl panelAlt;
        private DevExpress.XtraEditors.SimpleButton btnAtigaAyir;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
