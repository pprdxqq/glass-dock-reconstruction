using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Interop;

namespace GlassDock;

public sealed class DockItem
{
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string Glyph { get; set; } = "◈";
    [JsonIgnore] public BitmapSource? Icon { get; set; }
}

public partial class MainWindow : Window
{
    private readonly ObservableCollection<DockItem> _dockItems = [];
    private readonly string _pinsFile = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GlassDock", "pins.json");

    public ObservableCollection<DockItem> DockItems => _dockItems;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        LoadPins();
    }

    private void LoadPins()
    {
        try
        {
            if (File.Exists(_pinsFile))
            {
                var saved = JsonSerializer.Deserialize<List<DockItem>>(File.ReadAllText(_pinsFile)) ?? [];
                foreach (var item in saved.Where(x => File.Exists(x.Path)))
                {
                    item.Icon = NativeMethods.GetFileIcon(item.Path);
                    _dockItems.Add(item);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // Keep the dock usable if the local pin file is damaged or unavailable.
        }

        if (_dockItems.Count == 0)
        {
            var explorer = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            var explorerPath = System.IO.Path.Combine(explorer, "explorer.exe");
            if (File.Exists(explorerPath))
                _dockItems.Add(new DockItem { Name = "File Explorer", Path = explorerPath, Glyph = "▣", Icon = NativeMethods.GetFileIcon(explorerPath) });
            SavePins();
        }
    }

    private void SavePins()
    {
        try
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_pinsFile)!);
            File.WriteAllText(_pinsFile, JsonSerializer.Serialize(_dockItems));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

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
        launcher.PinRequested += app =>
        {
            if (_dockItems.Any(x => string.Equals(x.Path, app.Path, StringComparison.OrdinalIgnoreCase))) return;
            _dockItems.Add(new DockItem { Name = app.Name, Path = app.Path, Glyph = "◈", Icon = NativeMethods.GetFileIcon(app.Path) });
            SavePins();
        };
        launcher.Show();
        launcher.Activate();
    }

    private void PinnedApp_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: DockItem item }) return;
        try { Process.Start(new ProcessStartInfo(item.Path) { UseShellExecute = true }); }
        catch (Exception ex)
        {
            MessageBox.Show($"Couldn't open {item.Name}: {ex.Message}", "Glass Dock",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Unpin_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: DockItem item }) return;
        _dockItems.Remove(item);
        SavePins();
    }

    private void ControlCenter_Click(object sender, RoutedEventArgs e)
    {
        var panel = new ControlCenterWindow { Owner = this };
        panel.Show();
        panel.Activate();
    }

    private void Media_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Media controls are not implemented yet.", "Glass Dock");
}