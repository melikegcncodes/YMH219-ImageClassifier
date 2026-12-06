using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.ML;
using Microsoft.ML.Trainers;

namespace ImageClassifier;

public sealed class SiniflandirmaServisi
{
    private readonly MLContext ml = new(seed: 42);
    private ITransformer? model;
    public bool ModelHazir => model is not null;

    public void Yukle(string modelYolu)
    {
        var yuklenen = ml.Model.Load(modelYolu, out var sema);
        var sutun = sema[nameof(GoruntuVerisi.Ozellikler)];
        if (sutun.Type is not Microsoft.ML.Data.VectorDataViewType vektor ||
            vektor.Size != GoruntuOzellikleri.Boyut)
        {
            throw new InvalidDataException("Model bu uygulamanın özellik boyutuna uygun değil.");
        }
        model = yuklenen;
    }

    public TahminSonucu TahminEt(Image goruntu)
    {
        if (model is null)
            throw new InvalidOperationException("Önce modeli eğitmelisin.");

        using var tahminleyici = ml.Model.CreatePredictionEngine<GoruntuVerisi, ModelCiktisi>(model);
        var cikti = tahminleyici.Predict(new GoruntuVerisi
        {
            Ozellikler = GoruntuOzellikleri.Cikar(goruntu)
        });
        float olasilik = Math.Clamp(cikti.GunduzOlasiligi, 0f, 1f);
        return new TahminSonucu(cikti.Gunduz ? "Gündüz" : "Gece",
            cikti.Gunduz ? olasilik : 1f - olasilik);
    }

    public EgitimSonucu Egit(string datasetKlasoru, string modelYolu)
    {
        var egitim = Oku(datasetKlasoru, "Train");
        var test = Oku(datasetKlasoru, "Test");
        if (egitim.GroupBy(x => x.Veri.Gunduz).Any(g => g.Count() < 2))
            throw new InvalidDataException("Her kategori için en az iki eğitim fotoğrafı gerekli.");

        var egitimVerisi = ml.Data.LoadFromEnumerable(egitim.Select(x => x.Veri));
        var testVerisi = ml.Data.LoadFromEnumerable(test.Select(x => x.Veri));

        // Normalizasyon ve siniflandirici yalnizca Train verisinden ogrenilir.
        var egitici = ml.Transforms.NormalizeMinMax(nameof(GoruntuVerisi.Ozellikler))
            .Append(ml.BinaryClassification.Trainers.SdcaLogisticRegression(
                new SdcaLogisticRegressionBinaryTrainer.Options
                {
                    LabelColumnName = nameof(GoruntuVerisi.Gunduz),
                    FeatureColumnName = nameof(GoruntuVerisi.Ozellikler),
                    MaximumNumberOfIterations = 100,
                    NumberOfThreads = 1
                }));
        ITransformer egitilen = egitici.Fit(egitimVerisi);
        var metrik = ml.BinaryClassification.Evaluate(
            egitilen.Transform(testVerisi), labelColumnName: nameof(GoruntuVerisi.Gunduz));

        string klasor = Path.GetDirectoryName(Path.GetFullPath(modelYolu))!;
        Directory.CreateDirectory(klasor);
        ml.Model.Save(egitilen, egitimVerisi.Schema, modelYolu);

        var tr = CultureInfo.GetCultureInfo("tr-TR");
        var rapor = new StringBuilder();
        rapor.AppendLine("Melike’nin Işık Atölyesi — ML.NET eğitim raporu");
        rapor.AppendLine($"Oluşturulma (UTC): {DateTimeOffset.UtcNow:O}");
        rapor.AppendLine("Algoritma: SDCA lojistik regresyon; 23 renk/aydınlık özelliği");
        rapor.AppendLine("Paket: Microsoft.ML 6.0.0; CPU; GPU kullanılmadı");
        rapor.AppendLine($"Ortam: {RuntimeInformation.OSDescription}; {RuntimeInformation.ProcessArchitecture}; {RuntimeInformation.FrameworkDescription}");
        rapor.AppendLine($"Eğitim: {egitim.Count} (Gündüz: {egitim.Count(x => x.Veri.Gunduz)}, Gece: {egitim.Count(x => !x.Veri.Gunduz)})");
        rapor.AppendLine($"Test: {test.Count} (Gündüz: {test.Count(x => x.Veri.Gunduz)}, Gece: {test.Count(x => !x.Veri.Gunduz)})");
        rapor.AppendLine($"Doğruluk: {metrik.Accuracy.ToString("P1", tr)}");
        rapor.AppendLine($"F1: {metrik.F1Score.ToString("F3", tr)}");
        rapor.AppendLine($"ROC-AUC: {metrik.AreaUnderRocCurve.ToString("F3", tr)}");
        rapor.AppendLine("Pozitif etiket: Gündüz; Test verisi Fit işlemine verilmedi.");
        rapor.AppendLine("Küçük test kümesinin sonucu genel başarı garantisi değildir.");
        rapor.AppendLine("Güven, seçilen sınıfın model olasılığıdır; kesinlik garantisi değildir.");
        rapor.AppendLine();
        rapor.AppendLine("TEST AYRINTILARI: dosya | gerçek | tahmin | güven");
        using var motor = ml.Model.CreatePredictionEngine<GoruntuVerisi, ModelCiktisi>(egitilen);
        foreach (var kayit in test)
        {
            var sonuc = motor.Predict(kayit.Veri);
            float guven = sonuc.Gunduz ? sonuc.GunduzOlasiligi : 1 - sonuc.GunduzOlasiligi;
            rapor.AppendLine($"{Path.GetRelativePath(datasetKlasoru, kayit.Yol)} | {(kayit.Veri.Gunduz ? "Gündüz" : "Gece")} | {(sonuc.Gunduz ? "Gündüz" : "Gece")} | {guven.ToString("P1", tr)}");
        }
        string raporYolu = Path.Combine(klasor, "egitim-raporu.txt");
        File.WriteAllText(raporYolu, rapor.ToString(), Encoding.UTF8);
        model = egitilen;
        return new EgitimSonucu(egitim.Count, test.Count, metrik.Accuracy, raporYolu);
    }

    private static List<(string Yol, GoruntuVerisi Veri)> Oku(string kok, string bolum)
    {
        var kayitlar = new List<(string Yol, GoruntuVerisi Veri)>();
        foreach (string etiket in new[] { "Gunduz", "Gece" })
        {
            string klasor = Path.Combine(kok, bolum, etiket);
            if (!Directory.Exists(klasor))
                throw new DirectoryNotFoundException($"Klasör bulunamadı: {klasor}");

            var dosyalar = Directory.GetFiles(klasor)
                .Where(x => new[] { ".jpg", ".jpeg", ".png", ".bmp" }
                    .Contains(Path.GetExtension(x).ToLowerInvariant()))
                .OrderBy(x => x, StringComparer.Ordinal).ToArray();
            if (dosyalar.Length == 0)
                throw new InvalidDataException($"Klasör boş: {klasor}");

            foreach (string yol in dosyalar)
            {
                try
                {
                    using var resim = Image.FromFile(yol);
                    kayitlar.Add((yol, new GoruntuVerisi
                    {
                        Gunduz = etiket == "Gunduz",
                        Ozellikler = GoruntuOzellikleri.Cikar(resim)
                    }));
                }
                catch (Exception hata)
                {
                    throw new InvalidDataException($"Görüntü okunamadı: {yol}", hata);
                }
            }
        }
        return kayitlar;
    }
}
