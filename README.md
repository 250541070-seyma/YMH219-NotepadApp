# YMH219 - Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme)

## 1. Proje Adı ve Kısa Açıklama
**YMH219-NotepadApp**, kullanıcıların başlık, kategori ve zengin metin içeriğiyle notlar oluşturabildiği, düzenleyip silebildiği ve tüm notları JSON formatında kalıcı olarak saklayabilen C# Windows Forms masaüstü uygulamasıdır.

## 2. Kullanılan Teknoloji ve Kütüphaneler
- **Dil & Çatı:** C# / .NET 10.0 (Windows Forms)
- **Serileştirme:** `System.Text.Json` (`JsonSerializer`)
- **Dosya İşlemleri:** `System.IO` (`File`, `StreamReader`, `StreamWriter`, `Path`)

## 3. Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin:
   ```bash
   git clone [https://github.com/250541070-seyma/YMH219-NotepadApp.git](https://github.com/250541070-seyma/YMH219-NotepadApp.git)
   ```
2. `YMH219-NotepadApp.csproj` dosyasını Visual Studio ile açın.
3. `F5` tuşuna basarak veya terminalde `dotnet run` komutuyla uygulamayı başlatın.

## 4. Uygulamanın Temel Özellikleri
- **Not Yönetimi (CRUD):** Yeni not ekleme, listeleme, seçili notu güncelleme ve silme.
- **Otomatik JSON Kayıt & Yükleme:** Her işlemden sonra notlar `notlar.json` dosyasına otomatik kaydedilir; uygulama açıldığında `StreamReader` ile okunup geri yüklenir.
- **Düz Metin (.txt) Dışa Aktarma:** Seçili not `SaveFileDialog` ve `StreamWriter` kullanılarak `.txt` dosyasına aktarılabilir.
- **Arama, Kategori Filtreleme ve Biçimlendirme:** Başlık/içerik araması, kategori seçimi ve `RichTextBox` ile Kalın/İtalik/Altı Çizili metin biçimlendirme.
- **Hata Yönetimi:** Eksik veya bozuk JSON dosyası durumlarında `try-catch` bloklarıyla güvenli çalışma sağlanır.

## 5. Ekran Görüntüleri
![Ana Ekran ve Not Ekleme](ekran1.jpeg)
![Filtreleme ve Dışa Aktarma](ekran2.jpeg)

## 6. Bilinen Sınırlamalar ve Geliştirme Notları
- Uygulama Windows Forms tabanlı olduğu için yalnızca Windows işletim sistemlerinde masaüstü penceresi olarak çalışmaktadır.
- İlerleyen sürümlerde notlara şifre koyma ve çoklu dosya desteği eklenebilir.

## 7. Öğrenci Bilgileri
- **Ad Soyad:** Şeyma Nur Katar
- **Öğrenci Numarası:** 250541070
