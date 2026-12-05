using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ImageClassifier;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        Text = "Melike’nin Işık Atölyesi";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(960, 640);

        btnGoruntuSec.Click += GoruntuSec_Click;
        btnTemizle.Click += Temizle_Click;

        // Pencere kapanırken yüklenen görüntüyü serbest bırak.
        FormClosed += (_, _) => GoruntuyuDegistir(null);

        EkraniTemizle();
    }

    private void GoruntuSec_Click(object? sender, EventArgs e)
    {
        using var pencere = new OpenFileDialog
        {
            Title = "Bir gündüz veya gece fotoğrafı seç",
            Filter =
                "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)" +
                "|*.jpg;*.jpeg;*.png;*.bmp|" +
                "Tüm dosyalar (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            // Ayrı bir kopya oluşturarak kaynak dosyayı açık tutma.
            using var kaynak = Image.FromFile(pencere.FileName);
            var yeniGoruntu = new Bitmap(kaynak);

            GoruntuyuDegistir(yeniGoruntu);

            lblDosya.Text = "Dosya: " + pencere.FileName;
            lblTahmin.Text = "Tahmin: —";
            lblGuven.Text = "Güven: —";

            lblDurum.Text =
                "Durum: Görüntü yüklendi. Model eğitimi sonraki aşamada.";

            btnTemizle.Enabled = true;

            // Gerçek model bağlandığında etkinleştirilecek.
            btnTahminEt.Enabled = false;
        }
        catch (Exception hata) when (
            hata is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or OutOfMemoryException
            or System.Runtime.InteropServices.ExternalException)
        {
            lblDurum.Text = "Durum: Görüntü açılamadı.";

            MessageBox.Show(
                this,
                "Dosya açılamadı. Geçerli bir JPG, PNG veya BMP " +
                "görüntüsü seçtiğinden emin ol.\n\n" + hata.Message,
                "Görüntü açılamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void Temizle_Click(object? sender, EventArgs e)
    {
        EkraniTemizle();
    }

    private void EkraniTemizle()
    {
        GoruntuyuDegistir(null);

        lblDosya.Text = "Dosya: —";
        lblTahmin.Text = "Tahmin: —";
        lblGuven.Text = "Güven: —";
        lblDurum.Text = "Durum: Hazır";

        btnTemizle.Enabled = false;
        btnTahminEt.Enabled = false;
    }

    private void GoruntuyuDegistir(Image? yeniGoruntu)
    {
        var oncekiGoruntu = picGoruntu.Image;

        picGoruntu.Image = yeniGoruntu;

        oncekiGoruntu?.Dispose();
    }
}