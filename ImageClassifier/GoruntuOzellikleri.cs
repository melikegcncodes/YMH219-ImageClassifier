using System.Drawing;

namespace ImageClassifier;

// Renk ve aydinlik degerlerini sayisal girdilere donusturur.
// Gunduz/gece kararini bu sinif vermez; karari egitilen ML.NET modeli verir.
public static class GoruntuOzellikleri
{
    public const int Boyut = 23;

    public static float[] Cikar(Image kaynak)
    {
        const int kenar = 32;
        using var kucuk = new Bitmap(kenar, kenar);
        using (var cizim = Graphics.FromImage(kucuk))
        {
            cizim.Clear(Color.White);
            cizim.DrawImage(kaynak, 0, 0, kenar, kenar);
        }

        var sonuc = new float[Boyut];
        double toplam = 0, kareToplam = 0;
        int karanlik = 0, aydinlik = 0;

        for (int y = 0; y < kenar; y++)
        {
            for (int x = 0; x < kenar; x++)
            {
                Color renk = kucuk.GetPixel(x, y);
                float r = renk.R / 255f;
                float g = renk.G / 255f;
                float b = renk.B / 255f;
                float isik = 0.2126f * r + 0.7152f * g + 0.0722f * b;

                sonuc[0] += r;
                sonuc[1] += g;
                sonuc[2] += b;
                toplam += isik;
                kareToplam += isik * isik;
                if (isik < 0.2f) karanlik++;
                if (isik > 0.8f) aydinlik++;

                // Fotografin 4x4 bolgesinin ortalama aydinligi.
                int bolge = (y / 8) * 4 + x / 8;
                sonuc[7 + bolge] += isik / 64f;
            }
        }

        const int pikselSayisi = kenar * kenar;
        for (int i = 0; i < 3; i++) sonuc[i] /= pikselSayisi;
        double ortalama = toplam / pikselSayisi;
        sonuc[3] = (float)ortalama;
        sonuc[4] = (float)Math.Sqrt(Math.Max(0,
            kareToplam / pikselSayisi - ortalama * ortalama));
        sonuc[5] = karanlik / (float)pikselSayisi;
        sonuc[6] = aydinlik / (float)pikselSayisi;
        return sonuc;
    }
}
