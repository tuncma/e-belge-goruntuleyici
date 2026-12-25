using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace e_goruntuleyici
{
    public class EkliDosya
    {
        public string DosyaAdi { get; set; }
        public byte[] Icerik { get; set; }
        public string Uzanti { get; set; }
    }

    public static class FaturaIslemleri
    {
        public static string XmldenHtmlUret(string xmlDosyaYolu)
        {
            try
            {
                XDocument xDoc = XDocument.Load(xmlDosyaYolu);

                var xsltNode = xDoc.Descendants()
                                   .FirstOrDefault(d => d.Name.LocalName == "EmbeddedDocumentBinaryObject"
                                                     && IsXsltFilename(d.Attribute("filename")?.Value));

                if (xsltNode == null)
                    xsltNode = xDoc.Descendants().FirstOrDefault(d => d.Name.LocalName == "EmbeddedDocumentBinaryObject");

                if (xsltNode == null)
                    return "HATA: Gömülü XSLT bulunamadı.";

                byte[] xsltBytes = Convert.FromBase64String(xsltNode.Value);
                string cozulmusXslt = Encoding.UTF8.GetString(xsltBytes);

                XslCompiledTransform transform = new XslCompiledTransform();
                using (StringReader sr = new StringReader(cozulmusXslt))
                using (XmlReader xr = XmlReader.Create(sr))
                {
                    transform.Load(xr);
                }

                using (StringWriter sw = new StringWriter())
                using (XmlWriter xw = XmlWriter.Create(sw, transform.OutputSettings))
                {
                    transform.Transform(xmlDosyaYolu, xw);
                    return sw.ToString();
                }
            }
            catch (Exception ex)
            {
                return "HATA: " + ex.Message;
            }
        }

        public static List<EkliDosya> EkDosyalariGetir(string xmlDosyaYolu)
        {
            var ekliDosyalar = new List<EkliDosya>();
            try
            {
                XDocument xDoc = XDocument.Load(xmlDosyaYolu);

                var tumGomuluDosyalar = xDoc.Descendants()
                                            .Where(d => d.Name.LocalName == "EmbeddedDocumentBinaryObject");

                foreach (var node in tumGomuluDosyalar)
                {
                    string filename = node.Attribute("filename")?.Value;

                    if (string.IsNullOrEmpty(filename) || IsXsltFilename(filename))
                        continue;

                    ekliDosyalar.Add(new EkliDosya
                    {
                        DosyaAdi = filename,
                        Icerik = Convert.FromBase64String(node.Value),
                        Uzanti = Path.GetExtension(filename)
                    });
                }
            }
            catch
            {
            }
            return ekliDosyalar;
        }

        public static EkliDosya XsltGetir(string xmlDosyaYolu)
        {
            try
            {
                XDocument xDoc = XDocument.Load(xmlDosyaYolu);
                var xsltNode = xDoc.Descendants()
                                   .FirstOrDefault(d => d.Name.LocalName == "EmbeddedDocumentBinaryObject"
                                                     && IsXsltFilename(d.Attribute("filename")?.Value));

                if (xsltNode == null)
                    xsltNode = xDoc.Descendants().FirstOrDefault(d => d.Name.LocalName == "EmbeddedDocumentBinaryObject");

                if (xsltNode == null)
                    return null;

                string filename = xsltNode.Attribute("filename")?.Value;
                if (string.IsNullOrEmpty(filename))
                    filename = "fatura.xslt";

                return new EkliDosya
                {
                    DosyaAdi = filename,
                    Icerik = Convert.FromBase64String(xsltNode.Value),
                    Uzanti = Path.GetExtension(filename)
                };
            }
            catch
            {
                return null;
            }
        }

        private static bool IsXsltFilename(string filename)
        {
            if (string.IsNullOrEmpty(filename))
                return false;

            return filename.EndsWith(".xslt", StringComparison.OrdinalIgnoreCase)
                || filename.EndsWith(".xsl", StringComparison.OrdinalIgnoreCase);
        }
    }
}
