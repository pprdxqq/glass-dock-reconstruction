using System.IO;
using System.Windows;

namespace GlassDock;

public partial class App : Application
{
    private static readonly string SetupFile = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GlassDock", "setup-complete.txt");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        if (!File.Exists(SetupFile))
        {
            var welcome = new OnboardingWindow();
            welcome.Show();
        }
        else
        {
            new MainWindow().Show();
        }
    }

    public static void CompleteSetup()
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(SetupFile)!);
        File.WriteAllText(SetupFile, DateTimeOffset.UtcNow.ToString("O"));
    }
}