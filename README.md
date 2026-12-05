# Melike’nin Işık Atölyesi

YMH219 dersi için geliştirilen **Gündüz / Gece görüntü sınıflandırma** uygulaması. Hedef, iki kategorili etiketli görüntü verisiyle ML.NET modeli eğitmek ve Windows Forms arayüzünden seçilen bir görüntünün kategorisini tahmin etmektir.

## Mevcut aşama

**Aşama 2 — Gündüz / Gece veri seti hazırlandı (5 Aralık 2026).**

Bu sürüm başlangıç Windows Forms penceresini ve etiketli fotoğraf veri setini içerir. ML.NET eğitimi ve tahmin işlevleri sonraki aşamalarda eklenecektir. Çalıştırıldığında “Melike’nin Işık Atölyesi” başlıklı boş form gösterilmesi beklenir.

**Derleme kontrolü:** 2 Aralık 2026’da Windows üzerinde .NET 11 SDK ile Debug yapılandırmasında derlendi: **0 hata, 0 uyarı**. Başlangıç penceresinin Visual Studio’dan açılması 5 Aralık 2026’da öğrenci tarafından paylaşılan ekran görüntüsüyle doğrulandı.

## Teknolojiler

- C# ve Windows Forms
- .NET 11 (`net11.0-windows`)
- Visual Studio ve Git/GitHub
- ML.NET / `Microsoft.ML`: model eğitimi aşamasında kurulacak; kullanılan sürüm o aşamada belgelenecek.

## Başlangıç projesini çalıştırma

1. Windows üzerinde .NET 11 SDK ve Visual Studio’nun .NET masaüstü geliştirme araçlarını kurun.
2. `ImageClassifier.slnx` çözümünü açın. Çözüm biçimini desteklemeyen bir sürümde `ImageClassifier/ImageClassifier.csproj` dosyası açılabilir.
3. **Build → Build Solution** ile derleyin.
4. **Start / F5** ile başlangıç penceresini açın.

Komut satırından derleme:

```powershell
dotnet build ImageClassifier.slnx --configuration Debug
```

## Föye göre tamamlanacak gereksinimler

- [ ] Gündüz ve Gece kategorilerinden oluşan etiketli görüntü veri setiyle model eğitimi
- [ ] Kullanıcının görüntü seçmesi ve PictureBox içinde gösterilmesi
- [ ] Eğitilen ML.NET modeliyle kategori tahmini ve mümkünse güven skoru
- [ ] Geçersiz/eksik görüntü ve model için anlaşılır hata mesajları
- [ ] Veri setinin kaynağı, kategori sayıları ve eğitim ortamının README’de belgelenmesi
- [ ] En az iki gerçek uygulama ekran görüntüsü
- [ ] Farklı bilgisayarda çalıştırma denemesi

## Geliştirme aşamaları

| Aşama | Çıktı | Tamamlandığında yapılacak kontrol |
| --- | --- | --- |
| 1. Başlangıç | Windows Forms projesi, .gitignore ve bu plan | Projenin derlenmesi ve başlangıç penceresinin açılması |
| 2. Veri seti | Gündüz/Gece örnekleri, etiketler ve kaynak açıklaması | Kategorilerin, bozuk dosyaların ve eğitim/test ayrımının kontrolü |
| 3. Model | ML.NET eğitim kodu, kaydedilmiş model ve değerlendirme sonucu | Eğitimde kullanılmayan görüntülerle ölçüm |
| 4. Arayüz | Görüntü seçme, PictureBox, tahmin etiketi ve skor | Seçilen görüntünün gerçek modelle sınıflandırılması |
| 5. Hata kontrolleri | Dosya/model kontrolleri ve arayüz durum yönetimi | Eksik model, bozuk dosya ve art arda işlemler |
| 6. Teslim | Ekran görüntüleri, çalıştırma açıklaması ve Release paketi | Farklı bilgisayar denemesi ve GitHub/Classroom bağlantıları |

Her aşama kendi gerçek değişiklikleri ve doğrulama sonucu ile commitlenecektir. Son teslim tarihi föyde **6 Aralık 2026** olarak belirtilmiştir.

## Veri seti ve eğitim notları

Kategoriler **Gündüz** ve **Gece** olarak seçilmiştir. Wikimedia Commons dosya metadatasında CC0 olarak işaretlenmiş **60 fotoğraf** eklendi: her kategori için **20 eğitim + 10 ayrılmış test** görüntüsü. Fotoğraflar dört `Dataset/Train` ve `Dataset/Test` alt klasörüne yerleştirildi. Kaynaklar, lisanslar, etiketleme ve kontrol ayrıntıları [veri seti açıklamasında](Dataset/README.md), dosya bazında kayıtlar [kaynaklar.json](Dataset/kaynaklar.json) içinde bulunur. Model henüz eğitilmedi; CPU/GPU bilgisi ve başarı ölçümü eğitim aşamasında eklenecek.

## Bilinen sınırlamalar

- Bu aşamanın kapsamı proje iskeleti ve veri setidir; sınıflandırma sonuçları henüz üretilmez.
- Arayüz Windows üzerinde çalışacaktır.
- Veri seti küçüktür ve dış mekânlarla sınırlıdır. Alacakaranlık, iç mekân ve olağandışı pozlamalar için güvenilirlik henüz değerlendirilmemiştir.

## Öğrenci

Melike Gücin — 240541081
