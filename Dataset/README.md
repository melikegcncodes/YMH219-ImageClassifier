# Gündüz / Gece veri seti

5 Aralık 2026'da hazırlanan, dış mekân fotoğraflarından oluşan küçük eğitim veri seti.

| Kategori | Eğitim (`Train`) | Ayrılmış test (`Test`) | Toplam |
| --- | ---: | ---: | ---: |
| Gündüz (`Gunduz`) | 20 | 10 | 30 |
| Gece (`Gece`) | 20 | 10 | 30 |
| **Toplam** | **40** | **20** | **60** |

## Kaynak ve kullanım bilgisi

Fotoğraflar Wikimedia Commons'tan alınmıştır. Her dosya, kendi Commons dosya sayfasının lisans metadatasında **CC0** olarak işaretlenenler arasından seçilmiştir. [CC0 1.0 açıklaması](https://creativecommons.org/publicdomain/zero/1.0/).

Her fotoğrafın özgün başlığı, fotoğrafçısı, dosya sayfası, indirme bağlantısı, lisans bağlantısı, boyutları ve SHA-256 özeti [kaynaklar.json](kaynaklar.json) içinde kayıtlıdır. Eski Unsplash/Pixabay kaynaklı dosyalar için de genel site lisansı varsayılmamış, ilgili Commons dosyasının lisans kaydı esas alınmıştır.

Proje boyutunu sınırlamak için Wikimedia'nın sunduğu JPEG önizleme dosyaları indirilmiştir. İndirilen dosyalar yerelde kırpılmadan, yeniden kodlanmadan veya renkleri değiştirilmeden kopyalanmıştır. Bu çalışma için yapay görsel üretilmemiş; kaynak fotoğraflar kullanılmıştır.

## Etiket ve ayırma yöntemi

- Etiketler `Train/Gunduz`, `Train/Gece`, `Test/Gunduz`, `Test/Gece` klasör adlarından okunacaktır.
- Gündüz sınıfı gün ışığıyla görülen dış mekânları; gece sınıfı gece gökyüzü, sokak veya şehir aydınlatmalı dış mekânları içerir.
- Arama sonuçları görsel olarak incelenmiş; iç mekân, yanlış etiket, belirgin gün doğumu/gün batımı ve belirsiz alacakaranlık örnekleri elenmiştir.
- Aynı dosya iki kümeye konmamıştır. Özgün dosya SHA-1 ve indirilen dosya SHA-256 değerleri 60 dosyada da farklıdır. Bilinen aynı sahne grupları aynı kümede tutulmuştur. Görsel benzerlik kontrolünde eğitim ve test arasında yakın eşleşme saptanmamıştır; bu kontrol kusursuz bir benzerlik garantisi değildir.
- Her kategori için 20 eğitim, 10 test görseli ayrılmıştır. `Test` fotoğrafları eğitim, özellik seçimi veya ayar denemelerinde kullanılmamalı; son değerlendirme için ayrılmalıdır. Ayar seçimi gerekirse yalnızca `Train` içinden ayrıca doğrulama verisi ayrılmalıdır.
- Tüm 60 JPEG dosyası tam olarak açılarak bozuk dosya kontrolünden geçirilmiştir.

## Mevcut durum ve sınırlar

Bu aşamada fotoğraflar hazırlanmıştır; model henüz eğitilmemiş, başarı oranı ölçülmemiştir. CPU/GPU ve kullanılan ML.NET sürümü eğitim aşamasında belgelenecektir.

Kategori başına 30 fotoğraf, bu proje için seçilen başlangıç miktarıdır; föyün belirttiği zorunlu bir sayı değildir. Veri seti küçüktür; çekim yeri, hava, pozlama ve yapay ışık dağılımı sınırlıdır. İç mekân, çok karanlık gündüz çekimi ve alacakaranlık için güvenilir sonuç beklenmemelidir. 20 görsellik test kümesiyle ölçülen sonuç genel başarı garantisi oluşturmaz.
