using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ImageClassifier;

public partial class Form1 : Form
{
    private readonly SiniflandirmaServisi servis = new();
    private readonly Button btnModelEgit = new();
    private readonly string modelYolu;
    private bool islemSuruyor;

    public Form1()
    {
        InitializeComponent();
        Text = "Melike’nin Işık Atölyesi";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(960, 640);
        modelYolu = Path.Combine(ModelKlasorunuBul(), "gunduz-gece.zip");

        // Egitim dugmesini mevcut tasarima ekle.
        btnModelEgit.Name = "btnModelEgit";
        btnModelEgit.Text = "Modeli Eğit";
        btnModelEgit.Location = new Point(650, 480);
        btnModelEgit.Size = new Size(250, 45);
        btnModelEgit.BackColor = Color.RoyalBlue;
        btnModelEgit.ForeColor = Color.White;
        btnModelEgit.FlatStyle = FlatStyle.Flat;
        btnModelEgit.UseVisualStyleBackColor = false;
        btnModelEgit.TabIndex = 10;
        Controls.Add(btnModelEgit);
        btnModelEgit.BringToFront();
        lblDurum.Location = new Point(20, 535);
        lblDurum.Size = new Size(900, 40);
        lblDurum.AutoEllipsis = true;
        lblDosya.Location = new Point(20, 585);
        lblDosya.Size = new Size(900, 40);

        btnGoruntuSec.Click += GoruntuSec_Click;
        btnTemizle.Click += Temizle_Click;
        btnTahminEt.Click += TahminEt_Click;
        btnModelEgit.Click += ModelEgit_Click;
        FormClosed += (_, _) => GoruntuyuDegistir(null);
        FormClosing += (_, e) =>
        {
            if (islemSuruyor)
            {
                e.Cancel = true;
                lblDurum.Text = "Durum: Eğitim tamamlanınca pencereyi kapatabilirsin.";
            }
        };
        EkraniTemizle();
        ModeliYuklemeyiDene();
    }

    private void ModeliYuklemeyiDene()
    {
        if (!File.Exists(modelYolu))
        {
            lblDurum.Text = "Durum: Model bekleniyor. Modeli Eğit düğmesini kullan.";
            return;
        }
        try
        {
            servis.Yukle(modelYolu);
            lblDurum.Text = "Durum: Model hazır. Bir görüntü seçebilirsin.";
        }
        catch (Exception hata)
        {
            lblDurum.Text = "Durum: Model yüklenemedi. Yeniden eğitim gerekli.";
            HataGoster("Model yüklenemedi", hata);
        }
        DugmeleriGuncelle();
    }

    private async void ModelEgit_Click(object? sender, EventArgs e)
    {
        using var pencere = new FolderBrowserDialog
        {
            Description = "Train ve Test klasörlerini içeren Dataset klasörünü seç",
            ShowNewFolderButton = false
        };
        if (pencere.ShowDialog(this) != DialogResult.OK) return;
        string dataset = pencere.SelectedPath;
        islemSuruyor = true;
        UseWaitCursor = true;
        DugmeleriGuncelle();
        lblDurum.Text = "Durum: Model CPU üzerinde eğitiliyor…";
        try
        {
            var sonuc = await Task.Run(() => servis.Egit(dataset, modelYolu));
            lblTahmin.Text = "Tahmin: —";
            lblGuven.Text = "Güven: —";
            lblDurum.Text = $"Durum: Eğitim tamamlandı. Test doğruluğu: {sonuc.Dogruluk:P1}";
            MessageBox.Show(this,
                $"Eğitim: {sonuc.EgitimSayisi} fotoğraf\n" +
                $"Test: {sonuc.TestSayisi} fotoğraf\n" +
                $"Test doğruluğu: {sonuc.Dogruluk:P1}\n\n" +
                $"Rapor: {sonuc.RaporYolu}",
                "Model hazır", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception hata)
        {
            lblDurum.Text = "Durum: Eğitim tamamlanamadı.";
            HataGoster("Eğitim hatası", hata);
        }
        finally
        {
            islemSuruyor = false;
            UseWaitCursor = false;
            DugmeleriGuncelle();
        }
    }

    private void GoruntuSec_Click(object? sender, EventArgs e)
    {
        using var pencere = new OpenFileDialog
        {
            Title = "Bir gündüz veya gece fotoğrafı seç",
            Filter = "Görüntüler (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };
        if (pencere.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var kaynak = Image.FromFile(pencere.FileName);
            GoruntuyuDegistir(new Bitmap(kaynak));
            lblDosya.Text = "Dosya: " + pencere.FileName;
            lblTahmin.Text = "Tahmin: —";
            lblGuven.Text = "Güven: —";
            lblDurum.Text = servis.ModelHazir
                ? "Durum: Görüntü yüklendi. Tahmin Et düğmesine bas."
                : "Durum: Görüntü yüklendi. Önce modeli eğitmelisin.";
            DugmeleriGuncelle();
        }
        catch (Exception hata)
        {
            lblDurum.Text = "Durum: Görüntü açılamadı.";
            HataGoster("Görüntü açılamadı", hata);
        }
    }

    private void TahminEt_Click(object? sender, EventArgs e)
    {
        if (picGoruntu.Image is null || !servis.ModelHazir) return;
        try
        {
            var sonuc = servis.TahminEt(picGoruntu.Image);
            lblTahmin.Text = "Tahmin: " + sonuc.Kategori;
            lblGuven.Text = $"Güven: {sonuc.Guven:P1}";
            lblDurum.Text = "Durum: Tahmin tamamlandı.";
        }
        catch (Exception hata)
        {
            lblTahmin.Text = "Tahmin: —";
            lblGuven.Text = "Güven: —";
            lblDurum.Text = "Durum: Tahmin yapılamadı.";
            HataGoster("Tahmin hatası", hata);
        }
    }

    private void Temizle_Click(object? sender, EventArgs e) => EkraniTemizle();

    private void EkraniTemizle()
    {
        GoruntuyuDegistir(null);
        lblDosya.Text = "Dosya: —";
        lblTahmin.Text = "Tahmin: —";
        lblGuven.Text = "Güven: —";
        lblDurum.Text = servis.ModelHazir ? "Durum: Model hazır." : "Durum: Model bekleniyor.";
        DugmeleriGuncelle();
    }

    private void DugmeleriGuncelle()
    {
        btnGoruntuSec.Enabled = !islemSuruyor;
        btnModelEgit.Enabled = !islemSuruyor;
        btnModelEgit.Text = islemSuruyor ? "Eğitiliyor…" : "Modeli Eğit";
        btnTemizle.Enabled = !islemSuruyor && picGoruntu.Image is not null;
        btnTahminEt.Enabled = !islemSuruyor && servis.ModelHazir && picGoruntu.Image is not null;
    }

    private void GoruntuyuDegistir(Image? yeniGoruntu)
    {
        var oncekiGoruntu = picGoruntu.Image;
        picGoruntu.Image = yeniGoruntu;
        oncekiGoruntu?.Dispose();
    }

    private void HataGoster(string baslik, Exception hata)
    {
        MessageBox.Show(this, hata.Message, baslik,
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static string ModelKlasorunuBul()
    {
        // Visual Studio'da egitilen model kaynak projenin Model klasorune yazilir.
        // Yayimlanmis uygulama ise kendi yanindaki Model klasorunu kullanir.
        DirectoryInfo? dizin = new(AppContext.BaseDirectory);
        while (dizin is not null)
        {
            if (File.Exists(Path.Combine(dizin.FullName, "ImageClassifier.csproj")))
                return Path.Combine(dizin.FullName, "Model");
            dizin = dizin.Parent;
        }
        return Path.Combine(AppContext.BaseDirectory, "Model");
    }
}
