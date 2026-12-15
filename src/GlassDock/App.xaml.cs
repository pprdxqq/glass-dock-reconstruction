using System.IO;
using System.Windows;
using System.Threading;

namespace GlassDock;

public partial class App : Application
{
    private Mutex? _singleInstanceMutex;
    private bool _ownsMutex;
    private static readonly string SetupFile = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GlassDock", "setup-complete.txt");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _singleInstanceMutex = new Mutex(true, "Local\\PRDXQ.GlassDock", out var createdNew);
        _ownsMutex = createdNew;
        if (!createdNew)
        {
            Shutdown();
            return;
        }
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

    protected override void OnExit(ExitEventArgs e)
    {
        if (_ownsMutex) _singleInstanceMutex?.ReleaseMutex();
        _singleInstanceMutex?.Dispose();
        base.OnExit(e);
    }

    public static void CompleteSetup()
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(SetupFile)!);
        File.WriteAllText(SetupFile, DateTimeOffset.UtcNow.ToString("O"));
    }
}