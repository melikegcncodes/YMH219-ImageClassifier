using Microsoft.ML.Data;

namespace ImageClassifier;

public sealed class GoruntuVerisi
{
    [VectorType(GoruntuOzellikleri.Boyut)]
    public float[] Ozellikler { get; set; } = new float[GoruntuOzellikleri.Boyut];
    public bool Gunduz { get; set; }
}

public sealed class ModelCiktisi
{
    [ColumnName("PredictedLabel")]
    public bool Gunduz { get; set; }

    [ColumnName("Probability")]
    public float GunduzOlasiligi { get; set; }
}

public sealed record TahminSonucu(string Kategori, float Guven);
public sealed record EgitimSonucu(int EgitimSayisi, int TestSayisi,
    double Dogruluk, string RaporYolu);
