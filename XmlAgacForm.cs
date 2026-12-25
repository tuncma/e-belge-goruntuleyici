using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace e_goruntuleyici
{
    public class XmlAgacForm : Form
    {
        private readonly string _xmlDosyaYolu;
        private TextBox txtArama;
        private Button btnAra;
        private Button btnTemizle;
        private Label lblSonuc;
        private TreeView treeXml;
        private XDocument _xDoc;

        public XmlAgacForm(string xmlDosyaYolu)
        {
            _xmlDosyaYolu = xmlDosyaYolu;
            InitializeComponent();
            XmlYukle();
        }

        private void InitializeComponent()
        {
            this.Text = "XML Şematron / Ağaç Yapısı";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterParent;

            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(8, 8, 8, 6)
            };

            txtArama = new TextBox
            {
                Location = new Point(8, 9),
                Width = 320,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            txtArama.KeyDown += TxtArama_KeyDown;

            btnAra = new Button
            {
                Text = "Ara",
                Location = new Point(336, 8),
                Width = 75,
                Height = 24
            };
            btnAra.Click += (s, e) => AgacFiltrele(txtArama.Text);

            btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(417, 8),
                Width = 75,
                Height = 24
            };
            btnTemizle.Click += (s, e) =>
            {
                txtArama.Clear();
                AgacFiltrele(string.Empty);
            };

            lblSonuc = new Label
            {
                Location = new Point(502, 12),
                AutoSize = true,
                ForeColor = Color.DimGray,
                Text = ""
            };

            pnlUst.Controls.Add(txtArama);
            pnlUst.Controls.Add(btnAra);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Controls.Add(lblSonuc);

            treeXml = new TreeView
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.5f),
                HideSelection = false
            };

            this.Controls.Add(treeXml);
            this.Controls.Add(pnlUst);
        }

        private void TxtArama_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AgacFiltrele(txtArama.Text);
            }
        }

        private void XmlYukle()
        {
            try
            {
                _xDoc = XDocument.Load(_xmlDosyaYolu);
                AgacFiltrele(string.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("XML yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgacFiltrele(string aranan)
        {
            if (_xDoc?.Root == null)
                return;

            string filtre = aranan?.Trim() ?? string.Empty;
            treeXml.BeginUpdate();
            treeXml.Nodes.Clear();

            int eslesmeSayisi = 0;
            TreeNode kok = DugumOlustur(_xDoc.Root, filtre, ref eslesmeSayisi);
            if (kok != null)
            {
                treeXml.Nodes.Add(kok);
                if (string.IsNullOrEmpty(filtre))
                    kok.Expand();
                else
                    treeXml.ExpandAll();
            }

            treeXml.EndUpdate();

            lblSonuc.Text = string.IsNullOrEmpty(filtre)
                ? "Tüm XML düğümleri gösteriliyor."
                : $"{eslesmeSayisi} eşleşme bulundu.";
        }

        private TreeNode DugumOlustur(XElement element, string filtre, ref int eslesmeSayisi)
        {
            string etiket = element.Name.LocalName;
            string ozet = etiket;

            if (element.HasAttributes)
            {
                string attrs = string.Join(" ", element.Attributes().Select(a => $"{a.Name.LocalName}=\"{a.Value}\""));
                ozet += $" [{attrs}]";
            }

            if (!element.HasElements && !string.IsNullOrWhiteSpace(element.Value))
            {
                string deger = element.Value.Trim();
                if (deger.Length > 200)
                    deger = deger.Substring(0, 200) + "...";
                ozet += $": {deger}";
            }

            bool kendisiEslesiyor = !string.IsNullOrEmpty(filtre)
                && ozet.IndexOf(filtre, StringComparison.OrdinalIgnoreCase) >= 0;

            if (kendisiEslesiyor)
                eslesmeSayisi++;

            TreeNode node = new TreeNode(ozet);
            if (kendisiEslesiyor)
            {
                node.BackColor = Color.LightYellow;
                node.ForeColor = Color.DarkBlue;
            }

            foreach (XElement alt in element.Elements())
            {
                TreeNode altNode = DugumOlustur(alt, filtre, ref eslesmeSayisi);
                if (altNode != null)
                    node.Nodes.Add(altNode);
            }

            if (!string.IsNullOrEmpty(filtre) && !kendisiEslesiyor && node.Nodes.Count == 0)
                return null;

            return node;
        }
    }
}
