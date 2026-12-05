namespace ImageClassifier;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblBaslik = new Label();
        lblAciklama = new Label();
        picGoruntu = new PictureBox();
        btnGoruntuSec = new Button();
        btnTahminEt = new Button();
        btnTemizle = new Button();
        lblTahmin = new Label();
        lblGuven = new Label();
        lblDurum = new Label();
        lblDosya = new Label();
        ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
        SuspendLayout();
        //
        // lblBaslik
        //
        lblBaslik.AutoSize = false;
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        lblBaslik.ForeColor = Color.MidnightBlue;
        lblBaslik.Location = new Point(20, 20);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(900, 70);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Melike’nin Işık Atölyesi";
        //
        // lblAciklama
        //
        lblAciklama.AutoSize = false;
        lblAciklama.Location = new Point(20, 95);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(900, 45);
        lblAciklama.TabIndex = 1;
        lblAciklama.Text = "Gündüz ve gece görüntülerini keşfet.";
        //
        // picGoruntu
        //
        picGoruntu.BackColor = Color.White;
        picGoruntu.BorderStyle = BorderStyle.FixedSingle;
        picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
        picGoruntu.TabStop = false;
        picGoruntu.Location = new Point(20, 150);
        picGoruntu.Name = "picGoruntu";
        picGoruntu.Size = new Size(600, 330);
        picGoruntu.TabIndex = 2;
        //
        // btnGoruntuSec
        //
        btnGoruntuSec.BackColor = Color.RoyalBlue;
        btnGoruntuSec.ForeColor = Color.White;
        btnGoruntuSec.FlatStyle = FlatStyle.Flat;
        btnGoruntuSec.UseVisualStyleBackColor = false;
        btnGoruntuSec.Location = new Point(650, 150);
        btnGoruntuSec.Name = "btnGoruntuSec";
        btnGoruntuSec.Size = new Size(250, 50);
        btnGoruntuSec.TabIndex = 3;
        btnGoruntuSec.Text = "Görüntü Seç";
        //
        // btnTahminEt
        //
        btnTahminEt.BackColor = Color.RoyalBlue;
        btnTahminEt.ForeColor = Color.White;
        btnTahminEt.FlatStyle = FlatStyle.Flat;
        btnTahminEt.UseVisualStyleBackColor = false;
        btnTahminEt.Enabled = false;
        btnTahminEt.Location = new Point(650, 215);
        btnTahminEt.Name = "btnTahminEt";
        btnTahminEt.Size = new Size(250, 50);
        btnTahminEt.TabIndex = 4;
        btnTahminEt.Text = "Tahmin Et";
        //
        // btnTemizle
        //
        btnTemizle.BackColor = Color.RoyalBlue;
        btnTemizle.ForeColor = Color.White;
        btnTemizle.FlatStyle = FlatStyle.Flat;
        btnTemizle.UseVisualStyleBackColor = false;
        btnTemizle.Enabled = false;
        btnTemizle.Location = new Point(650, 280);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(250, 50);
        btnTemizle.TabIndex = 5;
        btnTemizle.Text = "Temizle";
        //
        // lblTahmin
        //
        lblTahmin.AutoSize = false;
        lblTahmin.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblTahmin.Location = new Point(650, 355);
        lblTahmin.Name = "lblTahmin";
        lblTahmin.Size = new Size(270, 55);
        lblTahmin.TabIndex = 6;
        lblTahmin.Text = "Tahmin: —";
        //
        // lblGuven
        //
        lblGuven.AutoSize = false;
        lblGuven.Location = new Point(650, 420);
        lblGuven.Name = "lblGuven";
        lblGuven.Size = new Size(270, 45);
        lblGuven.TabIndex = 7;
        lblGuven.Text = "Güven: —";
        //
        // lblDurum
        //
        lblDurum.AutoSize = false;
        lblDurum.Location = new Point(20, 500);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(900, 45);
        lblDurum.TabIndex = 8;
        lblDurum.Text = "Durum: Hazır";
        //
        // lblDosya
        //
        lblDosya.AutoSize = false;
        lblDosya.AutoEllipsis = true;
        lblDosya.Location = new Point(20, 560);
        lblDosya.Name = "lblDosya";
        lblDosya.Size = new Size(900, 50);
        lblDosya.TabIndex = 9;
        lblDosya.Text = "Dosya: —";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(15F, 37F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.AliceBlue;
        ClientSize = new Size(1381, 798);
        Controls.Add(lblDosya);
        Controls.Add(lblDurum);
        Controls.Add(lblGuven);
        Controls.Add(lblTahmin);
        Controls.Add(btnTemizle);
        Controls.Add(btnTahminEt);
        Controls.Add(btnGoruntuSec);
        Controls.Add(picGoruntu);
        Controls.Add(lblAciklama);
        Controls.Add(lblBaslik);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Melike’nin Işık Atölyesi";
        ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Label lblBaslik;
    private Label lblAciklama;
    private PictureBox picGoruntu;
    private Button btnGoruntuSec;
    private Button btnTahminEt;
    private Button btnTemizle;
    private Label lblTahmin;
    private Label lblGuven;
    private Label lblDurum;
    private Label lblDosya;
}
