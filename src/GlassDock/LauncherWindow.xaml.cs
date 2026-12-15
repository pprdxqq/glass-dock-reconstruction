using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace GlassDock;

public sealed record LauncherApp(string Name, string Path)
{
    public string Location => Path;
    public BitmapSource? Icon { get; init; }
}

public partial class LauncherWindow : Window
{
    private readonly List<LauncherApp> _allApps = [];
    private readonly ObservableCollection<LauncherApp> _visibleApps = [];

    public LauncherWindow()
    {
        InitializeComponent();
        AppsList.ItemsSource = _visibleApps;
        LoadStartMenuShortcuts();
    }

    private void LoadStartMenuShortcuts()
    {
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)
        };

        foreach (var root in roots.Where(Directory.Exists))
        {
            try
            {
                foreach (var file in Directory.EnumerateFiles(root, "*.lnk", SearchOption.AllDirectories))
                {
                    var name = System.IO.Path.GetFileNameWithoutExtension(file);
                    if (!_allApps.Any(app => string.Equals(app.Name, name, StringComparison.OrdinalIgnoreCase)))
                        _allApps.Add(new LauncherApp(name, file) { Icon = NativeMethods.GetFileIcon(file) });
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (IOException) { }
        }

        foreach (var app in _allApps.OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase))
            _visibleApps.Add(app);
    }

    private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        var query = SearchBox.Text.Trim();
        _visibleApps.Clear();
        foreach (var app in _allApps.Where(x => x.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase))
                                    .OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase))
            _visibleApps.Add(app);
    }

    private void AppsList_MouseDoubleClick(object sender, MouseButtonEventArgs e) => LaunchSelected();

    private void LaunchSelected()
    {
        if (AppsList.SelectedItem is not LauncherApp app) return;
        try
        {
            Process.Start(new ProcessStartInfo(app.Path) { UseShellExecute = true });
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Couldn't launch {app.Name}: {ex.Message}", "Glass Dock",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var area = SystemParameters.WorkArea;
        Left = area.Left + (area.Width - Width) / 2;
        Top = Math.Max(area.Top + 20, area.Bottom - Height - 115);
        SearchBox.Focus();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) Close();
        if (e.Key == Key.Enter) LaunchSelected();
    }

    public event Action<LauncherApp>? PinRequested;

    private void Pin_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: LauncherApp app })
            PinRequested?.Invoke(app);
    }

    private void OpenLocation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: LauncherApp app }) return;
        try { Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\\\"{app.Path}\\\"") { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Glass Dock"); }
    }

    private void Uninstall_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo("explorer.exe", "ms-settings:appsfeatures") { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Glass Dock"); }
    }

    private void PhoneLink_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo("explorer.exe", "ms-settings:mobile-devices") { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Glass Dock"); }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}