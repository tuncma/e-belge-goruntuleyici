using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace e_goruntuleyici
{
    public partial class Form1 : Form
    {
        private readonly string _baslangicDosyasi;
        private readonly List<string> _geciciDosyalar = new List<string>();
        private List<EkliDosya> _mevcutEkler = new List<EkliDosya>();
        private string _mevcutXmlYolu;

        public Form1(string dosyaYolu = null)
        {
            InitializeComponent();
            _baslangicDosyasi = dosyaYolu;

            Icon appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (appIcon != null)
                this.Icon = appIcon;

            btnZoomIn.Image = BuyutecIkonuOlustur(true);
            btnZoomOut.Image = BuyutecIkonuOlustur(false);
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_baslangicDosyasi))
            {
                await FaturayiAcAsync(_baslangicDosyasi);
            }
        }

        public async Task FaturayiAcAsync(string dosyaYolu)
        {
            try
            {
                if (webViewFatura.CoreWebView2 == null)
                {
                    string userDataFolder = Path.Combine(Path.GetTempPath(), "e-goruntuleyici_WebView2");
                    CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                    await webViewFatura.EnsureCoreWebView2Async(env);
                }

                string htmlSonuc = FaturaIslemleri.XmldenHtmlUret(dosyaYolu);

                if (htmlSonuc.StartsWith("HATA:"))
                {
                    MessageBox.Show(htmlSonuc, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string geciciYol = Path.Combine(Path.GetTempPath(), $"Fatura_{DateTime.Now.Ticks}.html");
                File.WriteAllText(geciciYol, htmlSonuc, Encoding.UTF8);
                _geciciDosyalar.Add(geciciYol);

                webViewFatura.CoreWebView2.Navigate(geciciYol);

                _mevcutXmlYolu = dosyaYolu;
                menuXsltIndir.Enabled = true;
                menuXmlSematron.Enabled = true;

                _mevcutEkler = FaturaIslemleri.EkDosyalariGetir(dosyaYolu);
                btnEkleriKaydet.Enabled = _mevcutEkler.Count > 0;
                btnEkleriKaydet.Text = _mevcutEkler.Count > 0
                    ? $"Ekleri Kaydet ({_mevcutEkler.Count})"
                    : "Ekleri Kaydet";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fatura açılırken beklenmedik bir hata oluştu:\n" + ex.Message, "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnFaturaAc_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "e-Fatura Dosyaları (*.xml)|*.xml|Tüm Dosyalar|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    await FaturayiAcAsync(ofd.FileName);
                }
            }
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            if (webViewFatura.CoreWebView2 != null)
                webViewFatura.CoreWebView2.ShowPrintUI();
            else
                MessageBox.Show("Önce bir fatura görüntüleyin.", "Uyarı");
        }

        private async void btnPdfKaydet_Click(object sender, EventArgs e)
        {
            if (webViewFatura.CoreWebView2 == null)
                return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                sfd.FileName = $"Fatura_{DateTime.Now.Ticks}.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        await webViewFatura.CoreWebView2.PrintToPdfAsync(sfd.FileName);
                        MessageBox.Show("PDF Kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            }
        }

        private void btnEkleriKaydet_Click(object sender, EventArgs e)
        {
            if (_mevcutEkler == null || _mevcutEkler.Count == 0)
                return;

            foreach (var dosya in _mevcutEkler)
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Ek Dosyayı Kaydet: " + dosya.DosyaAdi;
                    sfd.FileName = dosya.DosyaAdi;
                    sfd.Filter = "Tüm Dosyalar|*.*";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(sfd.FileName, dosya.Icerik);

                        var acCevap = MessageBox.Show($"{dosya.DosyaAdi} kaydedildi. Açmak ister misiniz?", "Başarılı", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (acCevap == DialogResult.Yes)
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = sfd.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                }
            }
        }

        private static Bitmap BuyutecIkonuOlustur(bool yakinlastir)
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Pen cerceve = new Pen(Color.FromArgb(60, 60, 60), 1.6f))
                using (Pen sap = new Pen(Color.FromArgb(60, 60, 60), 2f))
                using (Pen isaret = new Pen(Color.FromArgb(30, 30, 30), 1.5f))
                {
                    g.DrawEllipse(cerceve, 1.5f, 1.5f, 9.5f, 9.5f);
                    g.DrawLine(sap, 9.8f, 9.8f, 14.2f, 14.2f);

                    // Yatay çizgi (- ve + için ortak)
                    g.DrawLine(isaret, 4.0f, 6.2f, 8.5f, 6.2f);
                    if (yakinlastir)
                    {
                        // Dikey çizgi (+ için)
                        g.DrawLine(isaret, 6.25f, 4.0f, 6.25f, 8.5f);
                    }
                }
            }
            return bmp;
        }

        private void menuXsltIndir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_mevcutXmlYolu))
                return;

            EkliDosya xslt = FaturaIslemleri.XsltGetir(_mevcutXmlYolu);
            if (xslt == null)
            {
                MessageBox.Show("Fatura içinde gömülü XSLT bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "XSLT Dosyasını Kaydet";
                sfd.FileName = xslt.DosyaAdi;
                sfd.Filter = "XSLT Dosyası (*.xslt;*.xsl)|*.xslt;*.xsl|Tüm Dosyalar|*.*";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, xslt.Icerik);
                    MessageBox.Show("XSLT dosyası kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void menuXmlSematron_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_mevcutXmlYolu) || !File.Exists(_mevcutXmlYolu))
                return;

            using (XmlAgacForm form = new XmlAgacForm(_mevcutXmlYolu))
            {
                form.ShowDialog(this);
            }
        }

        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            if (webViewFatura.CoreWebView2 != null)
                webViewFatura.ZoomFactor += 0.1;
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            if (webViewFatura.CoreWebView2 != null && webViewFatura.ZoomFactor > 0.3)
                webViewFatura.ZoomFactor -= 0.1;
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private async void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] dosyalar = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (dosyalar != null && dosyalar.Length > 0)
            {
                if (string.Equals(Path.GetExtension(dosyalar[0]), ".xml", StringComparison.OrdinalIgnoreCase))
                    await FaturayiAcAsync(dosyalar[0]);
                else
                    MessageBox.Show("Lütfen sadece XML dosyası sürükleyin.");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (string yol in _geciciDosyalar)
            {
                try
                {
                    if (File.Exists(yol))
                        File.Delete(yol);
                }
                catch
                {
                }
            }
        }
    }
}
