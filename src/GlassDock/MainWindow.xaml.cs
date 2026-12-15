using System.Windows;
using System.Windows.Interop;

namespace GlassDock;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var area = SystemParameters.WorkArea;
        Left = area.Left + (area.Width - Width) / 2;
        Top = area.Bottom - Height - 8;
        NativeMethods.TryEnableBlur(new WindowInteropHelper(this).Handle);
    }

    private void Launcher_Click(object sender, RoutedEventArgs e)
    {
        var launcher = new LauncherWindow { Owner = this };
        launcher.Show();
        launcher.Activate();
    }

    private void ControlCenter_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Control Center is scheduled for the next milestone.", "Glass Dock");
}