# e-Belge Görüntüleyici — Ücretsiz e-Fatura, e-Arşiv ve e-İrsaliye XML Açıcı

Bilgisayarınıza **Java kurmadan**, internet sitelerine fatura yüklemeden, **tek bir `.exe` (~367 KB)** dosyasıyla `.xml` uzantılı **e-Fatura, e-Arşiv ve e-İrsaliye** belgelerinizi saniyeler içinde açıp görüntüleyin, yazdırın veya **PDF'e çevirin**.

> **Neden Bu Program?**  
> Resmi GİB görüntüleyici Java gerektirir; online e-fatura açıcı siteler ise faturalarınızı internete yüklemenizi ister. **e-Belge Görüntüleyici** tamamen **çevrimdışı (offline)** çalışır, verileriniz bilgisayarınızdan dışarı çıkmaz ve kurulum gerektirmez.

---

## Kimler İçin? (XML Fatura Nasıl Açılır?)

Muhasebe programı kullanmıyor olsanız bile, e-posta veya WhatsApp üzerinden gelen `.xml` uzantılı fatura dosyalarını açmak için:
1. `e-goruntuleyici.exe` dosyasını indirin ve çalıştırın (kurulum gerektirmez).
2. **Belge Aç** butonuna tıklayın veya `.xml` dosyasını pencereye **sürükleyip bırakın**.
3. Faturanızı orijinal tasarımıyla görüntüleyin, **Yazdır** veya **PDF Kaydet** ile kaydedin.

---

## Öne Çıkan Özellikler

* **Tek Dosya (Portable `.exe`):** Tüm bağımlılıklar `Costura.Fody` ile tek bir çalıştırılabilir dosya içine gömülüdür.
* **e-Fatura, e-Arşiv ve e-İrsaliye Desteği:** UBL-TR standardındaki tüm XML belgelerini gömülü XSLT şablonuyla otomatik render eder.
* **Sürükle-Bırak ve "Birlikte Aç":** XML dosyasını pencereye sürükleyebilir veya Windows'ta sağ tıklayıp *Birlikte Aç* ile doğrudan açabilirsiniz.
* **PDF Olarak Kaydet ve Yazdır:** Tek tıkla doğrudan PDF çıktısı alabilir veya yazıcıya gönderebilirsiniz.
* **Ekli Dosyaları Kaydetme:** XML içine gömülü ek dosyaları (PDF, resim vb.) otomatik tespit eder ve kaydetmenizi sağlar.
* **Gelişmiş Araçlar:**
  * **XSLT İndir:** Belge içindeki gömülü XSLT tasarım şablonunu `.xslt` dosyası olarak dışa aktarın.
  * **XML Şematron / Ağaç Yapısı:** Belgedeki tüm XML düğümlerini, özniteliklerini ve faturada görünmeyen teknik alanları ağaç yapısında inceleyin ve **anlık arama** yapın.
* **Yakınlaştır / Uzaklaştır:** Büyüteç (`+` / `-`) kontrolleriyle rahat okuma.

---

## Gereksinimler

* **İşletim Sistemi:** Windows 10 / Windows 11 (x64)
* **.NET Framework 4.8** (Windows 10/11 üzerinde varsayılan olarak yüklüdür)
* **Microsoft Edge WebView2 Runtime** (Windows 10/11 sistemlerin büyük çoğunluğunda hazır bulunur)

---

## Kaynak Koddan Derleme

Projeyi Visual Studio 2022 ile `e-goruntuleyici_light.slnx` dosyasından açabilir veya komut satırından derleyebilirsiniz:

```bash
dotnet build e-goruntuleyici_light.csproj -c Release
```

Derleme sonrasında tek `.exe` çıktısı `bin\Release\net48\e-goruntuleyici.exe` konumunda oluşturulur.

---

## Katkıda Bulunma ve Lisans

Hata bildirimleri, özellik istekleri ve Pull Request'ler memnuniyetle karşılanır.  
Bu proje **MIT Lisansı** ile lisanslanmıştır. Detaylar için [LICENSE](LICENSE) dosyasına bakabilirsiniz.

---

**Anahtar Kelimeler:** e-fatura görüntüleyici, efatura açıcı, xml fatura açma, e-arşiv xml nasıl açılır, java kurmadan e-fatura açma, e-fatura pdf çevirme, ücretsiz e-fatura programı, e-irsaliye görüntüleyici, ubl-tr xml viewer, xslt fatura görüntüleyici, açık kaynak e-fatura okuyucu, portable e-belge görüntüleyici
