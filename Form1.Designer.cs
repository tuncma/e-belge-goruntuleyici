using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace e_goruntuleyici
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ToolStrip toolStrip1;
        private ToolStripButton btnFaturaAc;
        private ToolStripButton btnYazdir;
        private ToolStripButton btnPdfKaydet;
        private ToolStripButton btnEkleriKaydet;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnZoomIn;
        private ToolStripButton btnZoomOut;
        private ToolStripDropDownButton btnGelismis;
        private ToolStripMenuItem menuXsltIndir;
        private ToolStripMenuItem menuXmlSematron;
        private WebView2 webViewFatura;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.toolStrip1 = new ToolStrip();
            this.btnFaturaAc = new ToolStripButton();
            this.btnYazdir = new ToolStripButton();
            this.btnPdfKaydet = new ToolStripButton();
            this.btnEkleriKaydet = new ToolStripButton();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.btnZoomIn = new ToolStripButton();
            this.btnZoomOut = new ToolStripButton();
            this.btnGelismis = new ToolStripDropDownButton();
            this.menuXsltIndir = new ToolStripMenuItem();
            this.menuXmlSematron = new ToolStripMenuItem();
            this.webViewFatura = new WebView2();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webViewFatura)).BeginInit();
            this.SuspendLayout();

            this.toolStrip1.Items.AddRange(new ToolStripItem[] {
                this.btnFaturaAc,
                this.btnYazdir,
                this.btnPdfKaydet,
                this.btnEkleriKaydet,
                this.toolStripSeparator1,
                this.btnZoomIn,
                this.btnZoomOut,
                this.btnGelismis
            });
            this.toolStrip1.Location = new Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new Size(1000, 28);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "Araç Çubuğu";

            this.btnFaturaAc.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnFaturaAc.Name = "btnFaturaAc";
            this.btnFaturaAc.Size = new Size(72, 25);
            this.btnFaturaAc.Text = "Belge Aç";
            this.btnFaturaAc.Click += new System.EventHandler(this.btnFaturaAc_Click);

            this.btnYazdir.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.Size = new Size(48, 25);
            this.btnYazdir.Text = "Yazdır";
            this.btnYazdir.Click += new System.EventHandler(this.btnYazdir_Click);

            this.btnPdfKaydet.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnPdfKaydet.Name = "btnPdfKaydet";
            this.btnPdfKaydet.Size = new Size(76, 25);
            this.btnPdfKaydet.Text = "PDF Kaydet";
            this.btnPdfKaydet.Click += new System.EventHandler(this.btnPdfKaydet_Click);

            this.btnEkleriKaydet.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnEkleriKaydet.Enabled = false;
            this.btnEkleriKaydet.Name = "btnEkleriKaydet";
            this.btnEkleriKaydet.Size = new Size(84, 25);
            this.btnEkleriKaydet.Text = "Ekleri Kaydet";
            this.btnEkleriKaydet.Click += new System.EventHandler(this.btnEkleriKaydet_Click);

            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new Size(6, 28);

            this.btnZoomIn.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Size = new Size(24, 25);
            this.btnZoomIn.ToolTipText = "Yakınlaştır (+)";
            this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);

            this.btnZoomOut.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Size = new Size(24, 25);
            this.btnZoomOut.ToolTipText = "Uzaklaştır (-)";
            this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);

            this.btnGelismis.Alignment = ToolStripItemAlignment.Right;
            this.btnGelismis.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.btnGelismis.DropDownItems.AddRange(new ToolStripItem[] {
                this.menuXsltIndir,
                this.menuXmlSematron
            });
            this.btnGelismis.Name = "btnGelismis";
            this.btnGelismis.Size = new Size(68, 25);
            this.btnGelismis.Text = "Gelişmiş";

            this.menuXsltIndir.Enabled = false;
            this.menuXsltIndir.Name = "menuXsltIndir";
            this.menuXsltIndir.Size = new Size(160, 22);
            this.menuXsltIndir.Text = "XSLT İndir";
            this.menuXsltIndir.Click += new System.EventHandler(this.menuXsltIndir_Click);

            this.menuXmlSematron.Enabled = false;
            this.menuXmlSematron.Name = "menuXmlSematron";
            this.menuXmlSematron.Size = new Size(160, 22);
            this.menuXmlSematron.Text = "XML Şematron";
            this.menuXmlSematron.Click += new System.EventHandler(this.menuXmlSematron_Click);

            this.webViewFatura.AllowExternalDrop = true;
            this.webViewFatura.CreationProperties = null;
            this.webViewFatura.DefaultBackgroundColor = Color.White;
            this.webViewFatura.Dock = DockStyle.Fill;
            this.webViewFatura.Location = new Point(0, 28);
            this.webViewFatura.Name = "webViewFatura";
            this.webViewFatura.Size = new Size(1000, 672);
            this.webViewFatura.TabIndex = 1;
            this.webViewFatura.ZoomFactor = 1D;

            this.AllowDrop = true;
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 700);
            this.Controls.Add(this.webViewFatura);
            this.Controls.Add(this.toolStrip1);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "e-Belge Görüntüleyici";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
            this.DragEnter += new DragEventHandler(this.Form1_DragEnter);
            this.DragDrop += new DragEventHandler(this.Form1_DragDrop);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webViewFatura)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
