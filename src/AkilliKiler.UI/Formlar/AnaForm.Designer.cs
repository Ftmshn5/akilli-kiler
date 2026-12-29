namespace AkilliKiler.UI.Formlar
{
    partial class AnaForm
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
            this.components = new System.ComponentModel.Container();
            this.icerik = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this.kilerPaneli = new AkilliKiler.UI.Paneller.KilerPaneli();
            this.tarifPaneli = new AkilliKiler.UI.Paneller.TarifPaneli();
            this.alisverisPaneli = new AkilliKiler.UI.Paneller.AlisverisPaneli();
            this.menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.menuBaslik = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuKiler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuTarifler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuAlisveris = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.menuAyirici = new DevExpress.XtraBars.Navigation.AccordionControlSeparator();
            this.menuYapayZeka = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.baslikCubugu = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.fluentYoneticisi = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(this.components);
            this.icerik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentYoneticisi)).BeginInit();
            this.SuspendLayout();
            //
            // icerik
            //
            this.icerik.Controls.Add(this.kilerPaneli);
            this.icerik.Controls.Add(this.tarifPaneli);
            this.icerik.Controls.Add(this.alisverisPaneli);
            this.icerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.icerik.Location = new System.Drawing.Point(230, 31);
            this.icerik.Name = "icerik";
            this.icerik.Size = new System.Drawing.Size(1034, 730);
            this.icerik.TabIndex = 0;
            //
            // kilerPaneli
            //
            this.kilerPaneli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kilerPaneli.Location = new System.Drawing.Point(0, 0);
            this.kilerPaneli.Name = "kilerPaneli";
            this.kilerPaneli.Size = new System.Drawing.Size(1034, 730);
            this.kilerPaneli.TabIndex = 0;
            //
            // tarifPaneli
            //
            this.tarifPaneli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tarifPaneli.Location = new System.Drawing.Point(0, 0);
            this.tarifPaneli.Name = "tarifPaneli";
            this.tarifPaneli.Size = new System.Drawing.Size(1034, 730);
            this.tarifPaneli.TabIndex = 1;
            this.tarifPaneli.Visible = false;
            //
            // alisverisPaneli
            //
            this.alisverisPaneli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alisverisPaneli.Location = new System.Drawing.Point(0, 0);
            this.alisverisPaneli.Name = "alisverisPaneli";
            this.alisverisPaneli.Size = new System.Drawing.Size(1034, 730);
            this.alisverisPaneli.TabIndex = 2;
            this.alisverisPaneli.Visible = false;
            //
            // menu
            //
            this.menu.AllowItemSelection = true;
            this.menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.menuBaslik,
            this.menuKiler,
            this.menuTarifler,
            this.menuAlisveris,
            this.menuAyirici,
            this.menuYapayZeka});
            this.menu.Location = new System.Drawing.Point(0, 31);
            this.menu.Name = "menu";
            this.menu.OptionsMinimizing.AllowMinimizeMode = DevExpress.Utils.DefaultBoolean.False;
            this.menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            this.menu.Size = new System.Drawing.Size(240, 730);
            this.menu.TabIndex = 1;
            this.menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.Standard;
            this.menu.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.Menu_ElementClick);
            //
            // menuBaslik
            //
            this.menuBaslik.Name = "menuBaslik";
            this.menuBaslik.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuBaslik.Text = "Akıllı Kiler";
            //
            // menuKiler
            //
            this.menuKiler.Name = "menuKiler";
            this.menuKiler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuKiler.Text = "Kiler";
            //
            // menuTarifler
            //
            this.menuTarifler.Name = "menuTarifler";
            this.menuTarifler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuTarifler.Text = "Tarifler";
            //
            // menuAlisveris
            //
            this.menuAlisveris.Name = "menuAlisveris";
            this.menuAlisveris.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuAlisveris.Text = "Alışveriş";
            //
            // menuAyirici
            //
            this.menuAyirici.Name = "menuAyirici";
            //
            // menuYapayZeka
            //
            this.menuYapayZeka.Name = "menuYapayZeka";
            this.menuYapayZeka.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.menuYapayZeka.Text = "Ne pişirsem?";
            //
            // baslikCubugu
            //
            this.baslikCubugu.FluentDesignForm = this;
            this.baslikCubugu.Location = new System.Drawing.Point(0, 0);
            this.baslikCubugu.Manager = this.fluentYoneticisi;
            this.baslikCubugu.Name = "baslikCubugu";
            this.baslikCubugu.Size = new System.Drawing.Size(1264, 31);
            this.baslikCubugu.TabIndex = 2;
            this.baslikCubugu.TabStop = false;
            //
            // fluentYoneticisi
            //
            this.fluentYoneticisi.Form = this;
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 761);
            this.ControlContainer = this.icerik;
            this.Controls.Add(this.icerik);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.baslikCubugu);
            this.FluentDesignFormControl = this.baslikCubugu;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "AnaForm";
            this.NavigationControl = this.menu;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Akıllı Kiler";
            this.Shown += new System.EventHandler(this.AnaForm_Shown);
            this.icerik.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.menu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentYoneticisi)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer icerik;
        private AkilliKiler.UI.Paneller.KilerPaneli kilerPaneli;
        private AkilliKiler.UI.Paneller.TarifPaneli tarifPaneli;
        private AkilliKiler.UI.Paneller.AlisverisPaneli alisverisPaneli;
        private DevExpress.XtraBars.Navigation.AccordionControl menu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuBaslik;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuKiler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuTarifler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuAlisveris;
        private DevExpress.XtraBars.Navigation.AccordionControlSeparator menuAyirici;
        private DevExpress.XtraBars.Navigation.AccordionControlElement menuYapayZeka;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl baslikCubugu;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager fluentYoneticisi;
    }
}
