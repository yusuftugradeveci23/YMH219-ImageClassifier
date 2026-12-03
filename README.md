# YMH219-ImageClassifier

ML.NET ve transfer öğrenme (MobileNetV2) kullanılarak geliştirilmiş C# Windows Forms (.NET) meyve görüntü sınıflandırma uygulamasıdır. Seçilen meyve görselini PictureBox üzerinde gösterir, sınıfı tahmin eder ve güven skorunu (%) ekrana yazar.

## Kullanılan Teknolojiler ve NuGet Paketleri
- Dil ve Çerçeve: C#, .NET, Windows Forms (WinForms)
- ML.NET Paketleri: Microsoft.ML, Microsoft.ML.Vision, Microsoft.ML.ImageAnalytics, SciSharp.TensorFlow.Redist
- Model Mimarisi: MobileNetV2 (Transfer Learning)
- Veri Seti: 3 kategori (elma, muz, portakal) içeren etiketli meyve görselleri
- Eğitim Ortamı: Windows 11, 13th Gen Intel(R) Core(TM) i5-13420H CPU, NVIDIA GeForce RTX 4050 Laptop GPU / Intel(R) UHD Graphics

## Kurulum ve Çalıştırma Adımları
1. Depoyu klonlayın: git clone [https://github.com/yusuftugradeveci23/YMH219-ImageClassifier.git](https://github.com/yusuftugradeveci23/YMH219-ImageClassifier.git)
2. YMH219-ImageClassifier.slnx dosyasını Visual Studio ile açın.
3. NuGet paketlerini geri yükleyip projeyi derleyin (Ctrl + Shift + B).
4. F5 ile çalıştırın; Veri Klasörü Seç, Modeli Eğit ve Görsel Seç ve Tahmin Et adımlarını izleyin.

## Uygulamanın Temel Özellikleri
- Etiketli klasörlerden veri okuyarak MobileNetV2 ile model eğitimi ve kaydetme
- Görselin PictureBox üzerinde önizlenmesi
- Tahmin edilen kategori ve güven skorunun gösterilmesi
- Eksik klasör/model veya hatalı girişler için uyarı ve hata yönetimi

## Ekran Görüntüleri
![Elma Tahmini](screenshots/elma-tahmin.png)
![Muz Tahmini](screenshots/muz-tahmin.png)
![Portakal Tahmini](screenshots/portakal-tahmin.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
- Başarım ve eğitim süresi veri setindeki görsel sayısına ve donanıma göre değişir.
- Model yalnızca elma, muz ve portakal sınıfları için eğitilmiştir; diğer görsellerde yanıltıcı sonuç verebilir.
- Tüm sınıf olasılıklarını listeleme ve toplu tahmin özellikleri geliştirilebilir.

## Öğrenci Bilgileri
- Ad Soyad: Yusuf Tuğra Deveci
- Öğrenci Numarası: 250541095

## Veri Seti ve Eğitim Ortamı Detayları
- Kategoriler: elma, muz, portakal (her kategori ayrı alt klasörde)
- Kategori Başına Görsel Sayısı: Elma: 20 görsel, Muz: 20 görsel, Portakal: 20 görsel (Toplam: 60 görsel)
- Veri Seti Kaynağı: Google Görseller üzerinden toplanan meyve görüntüleri
- Fiili Eğitim Ortamı: Windows 11, ML.NET varsayılan CPU yürütmesi (13th Gen Intel Core i5-13420H); sistemde NVIDIA GeForce RTX 4050 Laptop GPU mevcut
- Klasör Düzeni: AnaKlasor/elma, AnaKlasor/muz, AnaKlasor/portakal
