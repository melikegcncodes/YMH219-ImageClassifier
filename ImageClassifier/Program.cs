namespace ImageClassifier;

static class Program
{
    /// <summary>
    /// Uygulamanın başlangıç noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Windows Forms görünüm ve ekran ölçekleme ayarlarını hazırlar.
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}
