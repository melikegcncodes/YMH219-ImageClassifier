# Melike’nin Işık Atölyesi

YMH219 Nesne Tabanlı Programlama dersi için C# ve Windows Forms ile geliştirilen **Gündüz / Gece görüntü sınıflandırma** uygulaması. Kullanıcı bir fotoğraf seçer; uygulama eğitilmiş ML.NET modeliyle kategoriyi ve güven skorunu gösterir.

## Teknolojiler

- C# / .NET 11 (`net11.0-windows`)
- Windows Forms ve System.Drawing
- `Microsoft.ML` 6.0.0
- CPU üzerinde SDCA lojistik regresyon; GPU kullanılmaz
- Git / GitHub

## Veri seti ve eğitim

Wikimedia Commons dosya metadatasında CC0 olarak işaretlenmiş 60 dış mekân fotoğrafı kullanılır. İki kategori vardır: **Gündüz** ve **Gece**.

| Kategori | Train | Test | Toplam |
| --- | ---: | ---: | ---: |
| Gündüz | 20 | 10 | 30 |
| Gece | 20 | 10 | 30 |
| Toplam | 40 | 20 | 60 |

Kaynak, fotoğrafçı ve lisans bağlantıları [kaynaklar.json](Dataset/kaynaklar.json), seçim ve ayırma açıklaması [Dataset/README.md](Dataset/README.md) içindedir.

Her fotoğraftan 23 sayısal renk/aydınlık özelliği çıkarılır: ortalama RGB, ortalama ve standart sapma aydınlığı, karanlık/aydınlık piksel oranları ve 4x4 bölge aydınlıkları. Normalizasyon ve sınıflandırıcının ağırlıkları yalnızca **Train** verisiyle öğrenilir. **Test** verisi eğitimde kullanılmaz; değerlendirme için ayrılır. Parametre seçimi gerekirse Train içinden ayrıca doğrulama verisi ayrılmalıdır.

Sınıflandırma, etiketli Train verisinden ML.NET ile öğrenilen SDCA lojistik regresyon modeliyle yapılır. Renk ve aydınlık özellikleri modelin girdileridir; modelin ağırlıkları eğitimde öğrenilir.

### Kaydedilmiş modelin değerlendirme sonucu

6 Aralık 2026 tarihinde **Windows ARM64 / .NET 11.0.0 / CPU** üzerinde eğitim tamamlandı. GPU kullanılmadı. Eğitim raporunun zamanı `2026-12-06T17:19:21Z` (Türkiye saatiyle 20:19) olarak kayıtlıdır.

| Ölçüm | Sonuç |
| --- | ---: |
| Eğitim fotoğrafı | 40 |
| Ayrılmış test fotoğrafı | 20 |
| Doğru tahmin | 19 / 20 |
| Doğruluk | %95,0 |
| F1 (pozitif kategori: Gündüz) | 0,952 |
| ROC-AUC | 1,000 |

Bu sonuçlar [uygulamanın oluşturduğu eğitim raporundan](ImageClassifier/Model/egitim-raporu.txt) alınmıştır. `Test/Gece/gece_test_04.jpg` dosyası Gündüz olarak yanlış sınıflandırılmıştır. Hatalı örnek test kümesinde korunmuştur. Model veya özellikler bu test sonucuna göre değiştirilmemiştir.

Fotoğrafın yanındaki **güven skoru**, seçilen sınıfın model olasılığıdır. **%95 test doğruluğu**, ayrılmış 20 fotoğrafın 19'unda doğru kategori üretilmesini ifade eder. Küçük bir test kümesiyle ölçülen bu sonuç, diğer fotoğraflar için başarı garantisi değildir.

## Kurulum ve çalıştırma

1. Windows üzerinde .NET 11 SDK ve uyumlu Visual Studio/.NET masaüstü geliştirme araçlarını kurun.
2. `ImageClassifier.slnx` çözümünü veya `ImageClassifier/ImageClassifier.csproj` projesini açın.
3. NuGet paketlerini geri yükleyin ve projeyi derleyin.
4. F5 ile uygulamayı açın. Kaydedilmiş model varsa başlangıçta yüklenir.
5. **Görüntü Seç** ile JPG, JPEG, PNG veya BMP dosyası seçin.
6. **Tahmin Et** düğmesine basın. Kategori ve güven skoru görüntülenir.
7. **Temizle** düğmesiyle seçimi ve önceki sonucu temizleyin.

Komut satırından:

```powershell
dotnet build ImageClassifier/ImageClassifier.csproj -c Release
dotnet run --project ImageClassifier/ImageClassifier.csproj
```

## Modeli yeniden eğitme

**Modeli Eğit** düğmesine basıp `Train` ve `Test` alt klasörlerini içeren **Dataset** klasörünü seçin. Model 40 eğitim fotoğrafından öğrenilir; 20 ayrılmış test fotoğrafıyla değerlendirilir. Eğitim sırasında arayüzün diğer düğmeleri geçici olarak pasif olur.

Visual Studio'dan çalıştırıldığında model ve rapor `ImageClassifier/Model` klasörüne kaydedilir:

- `gunduz-gece.zip`: eğitilmiş ML.NET modeli
- `egitim-raporu.txt`: eğitim ortamı ve değerlendirme sonuçları

Proje bu dosyaları derleme ve yayınlama çıktısına kopyalar. Yayımlanmış uygulama, yanında bulunan `Model` klasörünü kullanır. Yeniden eğitim için etiketli Dataset klasörü gerekir; hazır modelle tahmin yapmak için eğitim fotoğrafları gerekmez.

## Temel özellikler ve kod düzeni

- Fotoğraf seçimi ve oranı korunarak PictureBox içinde gösterim
- Gerçek ML.NET modeliyle Gündüz/Gece tahmini ve güven skoru
- Modeli kaydetme ve sonraki açılışta yükleme
- Eksik/bozuk görüntü, yanlış/boş veri klasörü ve eksik/bozuk model için geri bildirim
- Görüntü kaynaklarının işlem sonunda serbest bırakılması
- `GoruntuOzellikleri`: görüntüden sayısal özellik çıkarma
- `SiniflandirmaServisi`: eğitim, değerlendirme, model kaydetme/yükleme ve tahmin
- `VeriModelleri`: modelin giriş/çıkış ve sonuç nesneleri
- `Form1`: kullanıcı etkileşimi ve arayüz güncelleme

## Ekran görüntüleri

### Gündüz tahmini

Gerçek uygulama çıktısı: **Gündüz**, güven **%91,3**.

![Gündüz tahmini](docs/gunduz-tahmin.png)

### Gece tahmini

Gerçek uygulama çıktısı: **Gece**, güven **%67,6**.

![Gece tahmini](docs/gece-tahmin.png)

## Kontrol durumu

- 6 Aralık 2026'da Windows üzerinde Debug ve Release derlemeleri **0 hata, 0 uyarı** ile tamamlandı.
- Ayrı bir Windows kontrol programında modelin yüklenmesi, gündüz/gece tahmini, eksik/bozuk model, geçersiz/bulunamayan fotoğraf, yanlış/boş/bozuk veri klasörü ve kaynak dosya kilidi kontrolleri çalıştırıldı. Yeni bir işlemde yüklenen modelin aynı sonuçları verdiği doğrulandı; toplam 19 kontrol başarılıydı.
- İptal, Temizle ve fotoğraf değiştirme davranışları kod akışından incelendi. Bu kontrollerde canlı penceredeki tıklamalar ve uyarı pencereleri ayrıca gözlemlenmedi.
- Yukarıdaki iki ekran görüntüsü, uygulamada alınmış gerçek gündüz/gece tahminlerini gösterir.

## Hazır Release paketi

**v1.0.0**, 6 Aralık 2026'da yayımlandı. Windows x64 paketi yaklaşık **55 MB** boyutundadır; .NET 11 çalışma zamanını, ML.NET bağımlılıklarını, eğitilmiş modeli ve eğitim raporunu içerir.

- [Windows x64 ZIP paketini indir](https://github.com/melikegcncodes/YMH219-ImageClassifier/releases/download/v1.0.0/IsikAtolyesi-win-x64.zip)
- [v1.0.0 sürüm sayfası](https://github.com/melikegcncodes/YMH219-ImageClassifier/releases/tag/v1.0.0)

1. `IsikAtolyesi-win-x64.zip` dosyasının tamamını bir klasöre çıkartın.
2. `Model` klasörünü uygulamanın yanında tutarak `ImageClassifier.exe` dosyasını açın.
3. **Görüntü Seç** ile bir fotoğraf seçip **Tahmin Et** düğmesine basın.

Hazır paketi çalıştırmak için ayrıca Visual Studio veya .NET kurulumu gerekmez. Paket bütünlüğü ve modelin x64 işleminde yüklenip tahmin vermesi kontrol edilmiştir.

### Paketi yeniden oluşturma

Windows PowerShell'de depo kökünde:

```powershell
dotnet publish ImageClassifier/ImageClassifier.csproj -c Release -r win-x64 --self-contained true -o Teslim/win-x64
```

İşlem başarıyla tamamlandıktan sonra ZIP oluşturmak için aşağıdaki komutu ayrı olarak çalıştırın:

```powershell
Compress-Archive -Path .\Teslim\win-x64\* -DestinationPath .\Teslim\IsikAtolyesi-win-x64.zip -Force
```

`Teslim/win-x64` içindeki **tüm dosyalar ve Model klasörü birlikte** dağıtılmalıdır. Windows ARM64 için yayınlama komutunda `win-x64` yerine `win-arm64` kullanılabilir.

`Teslim/`, `bin/`, `obj/` ve `.vs/` klasörleri `.gitignore` ile kaynak kod deposunun dışında tutulur. Derlenmiş ZIP GitHub Releases üzerinden paylaşılır; eğitilmiş model ve rapor ayrıca `ImageClassifier/Model` altında kaynaklarla birlikte saklanır.

## Farklı bilgisayarda çalıştırma

**6 Aralık 2026'da** Windows x64 Release paketi farklı bir bilgisayara gönderildi. Öğrencinin bildirimine göre uygulamanın açılması ve görüntü sınıflandırması denendi; kontroller başarılı tamamlandı. Deneme yapılan bilgisayarın tam Windows sürümü bildirilmedi.

## Bilinen sınırlamalar

- Veri seti küçüktür; 20 görüntülük test kümesinin sonucu genel başarı garantisi değildir.
- Çok aydınlık gece, çok karanlık gündüz, alacakaranlık ve iç mekân görüntülerinde hata yapabilir.
- Model renk/aydınlık özellikleri kullanır; sahnenin anlamını anlayan büyük bir görüntü modeli değildir.
- Güven skoru kesinlik garantisi değildir; yanlış tahminde de yüksek olabilir.
- Arayüz Windows içindir. Yeniden eğitimde model klasörüne yazma izni gerekir.

## Teslim kontrolü

- [x] İki kategorili veri seti ve kaynak/lisans bilgileri eklendi.
- [x] Model eğitildi, kaydedildi ve ayrılmış test verisiyle değerlendirildi.
- [x] Fotoğraf seçimi, PictureBox, kategori ve güven skoru uygulamaya bağlandı.
- [x] Geçersiz dosya/model ve eğitim verisi hataları için kontroller eklendi.
- [x] En az iki gerçek uygulama ekran görüntüsü README'ye bağlandı.
- [x] Kaynak kod, model ve geliştirme aşamalarını gösteren commit geçmişi mevcut.
- [x] İki ekran görüntüsü ve proje açıklaması GitHub deposuna eklendi.
- [x] Derlenmiş Release ZIP'i hazırlanıp v1.0.0 sürümünde paylaşıldı.
- [x] Bu ImageClassifier projesi farklı bir bilgisayarda açılıp çalıştırıldı.
- [ ] Bu ödevin GitHub profil bağlantısı Google Classroom'a eklendi ve teslim tamamlandı.

Google Classroom teslimi henüz doğrulanmadı; ilgili kutu teslim tamamlandıktan sonra işaretlenmelidir.

## Öğrenci

Melike Gücin — 240541081
