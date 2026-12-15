using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Windows.Threading;

namespace GlassDock;

public sealed class DockItem : INotifyPropertyChanged
{
    private bool _isRunning;
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public string Glyph { get; set; } = "◈";
    [JsonIgnore] public BitmapSource? Icon { get; set; }
    [JsonIgnore]
    public bool IsRunning
    {
        get => _isRunning;
        set
        {
            if (_isRunning == value) return;
            _isRunning = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRunning)));
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;

    [JsonIgnore]
    public string ProcessKey
    {
        get
        {
            var name = Name.Trim().ToLowerInvariant();
            return name switch
            {
                "file explorer" => "explorer",
                "google chrome" => "chrome",
                "microsoft edge" => "msedge",
                "visual studio code" => "code",
                "discord" => "discord",
                "spotify" => "spotify",
                "steam" => "steam",
                "mozilla firefox" => "firefox",
                _ => System.IO.Path.GetFileNameWithoutExtension(Path).ToLowerInvariant()
            };
        }
    }
}

public sealed class RunningApp
{
    public string Name { get; init; } = "";
    public string Title { get; init; } = "";
    public string ProcessName { get; init; } = "";
    public IntPtr WindowHandle { get; init; }
    public BitmapSource? Icon { get; init; }
}

public partial class MainWindow : Window
{
    private readonly ObservableCollection<DockItem> _dockItems = [];
    private readonly ObservableCollection<RunningApp> _runningApps = [];
    private readonly DispatcherTimer _runningTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly WindowsKeyHook _windowsKeyHook;
    private readonly string _pinsFile = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GlassDock", "pins.json");

    public ObservableCollection<DockItem> DockItems => _dockItems;
    public ObservableCollection<RunningApp> RunningApps => _runningApps;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        _windowsKeyHook = new WindowsKeyHook(Dispatcher);
        _windowsKeyHook.DoubleTapped += OpenLauncher;
        _ = _windowsKeyHook.Start();
        Closed += (_, _) => _windowsKeyHook.Dispose();
        LoadPins();
        _runningTimer.Tick += (_, _) => RefreshRunningApps();
        _runningTimer.Start();
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();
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
        RefreshRunningApps();
    }

    private void RefreshRunningApps()
    {
        var pinnedKeys = _dockItems.Select(x => x.ProcessKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var runningProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var windows = new List<RunningApp>();

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                if (process.Id == Environment.ProcessId) continue;
                if (process.MainWindowHandle == IntPtr.Zero || string.IsNullOrWhiteSpace(process.MainWindowTitle))
                    continue;

                var processName = process.ProcessName;
                runningProcesses.Add(processName);
                if (pinnedKeys.Contains(processName)) continue;

                string? executable = null;
                try { executable = process.MainModule?.FileName; }
                catch (System.ComponentModel.Win32Exception) { }

                windows.Add(new RunningApp
                {
                    Name = processName,
                    Title = process.MainWindowTitle,
                    ProcessName = processName,
                    WindowHandle = process.MainWindowHandle,
                    Icon = !string.IsNullOrWhiteSpace(executable) ? NativeMethods.GetFileIcon(executable) : null
                });
            }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
            finally { process.Dispose(); }
        }

        foreach (var item in _dockItems)
            item.IsRunning = runningProcesses.Contains(item.ProcessKey);

        var orderedWindows = windows.OrderBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase).Take(8).ToList();
        if (_runningApps.Select(x => x.WindowHandle).SequenceEqual(orderedWindows.Select(x => x.WindowHandle)))
            return;

        _runningApps.Clear();
        foreach (var app in orderedWindows)
            _runningApps.Add(app);
    }

    private void ActivateRunningApp_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: RunningApp app })
            NativeMethods.ActivateWindow(app.WindowHandle);
    }

    private void CloseRunningApp_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: RunningApp app })
            NativeMethods.CloseWindow(app.WindowHandle);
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
        UpdateClock();
    }

    private void UpdateClock()
    {
        ClockText.Text = DateTime.Now.ToString("HH:mm", CultureInfo.CurrentCulture);
        DateText.Text = DateTime.Now.ToString("ddd, d MMM", CultureInfo.CurrentCulture);
    }

    private void Launcher_Click(object sender, RoutedEventArgs e) => OpenLauncher();

    private void OpenLauncher()
    {
        var launcher = new LauncherWindow { Owner = this };
        launcher.PinRequested += app =>
        {
            if (_dockItems.Any(x => string.Equals(x.Path, app.Path, StringComparison.OrdinalIgnoreCase))) return;
            _dockItems.Add(new DockItem { Name = app.Name, Path = app.Path, Glyph = "◈", Icon = NativeMethods.GetFileIcon(app.Path) });
            SavePins();
            RefreshRunningApps();
        };
        launcher.Show();
        launcher.Activate();
    }

    private void Dock_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Link : DragDropEffects.None;
        e.Handled = true;
    }

    private void Dock_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop) ||
            e.Data.GetData(DataFormats.FileDrop) is not string[] paths) return;

        foreach (var path in paths)
        {
            if (!File.Exists(path) && !Directory.Exists(path)) continue;
            if (_dockItems.Any(x => string.Equals(x.Path, path, StringComparison.OrdinalIgnoreCase))) continue;
            var name = System.IO.Path.GetFileNameWithoutExtension(path);
            _dockItems.Add(new DockItem
            {
                Name = string.IsNullOrWhiteSpace(name) ? path : name,
                Path = path,
                Glyph = Directory.Exists(path) ? "▣" : "◈",
                Icon = NativeMethods.GetFileIcon(path)
            });
        }
        SavePins();
        RefreshRunningApps();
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

    private void ShowDesktop_Click(object sender, RoutedEventArgs e) => NativeMethods.ShowDesktop();

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow { Owner = this };
        settings.Show();
        settings.Activate();
    }

    private void WindowsSettings_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo("explorer.exe", "ms-settings:") { UseShellExecute = true });

    private void Notifications_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo("explorer.exe", "ms-settings:notifications") { UseShellExecute = true });

    private void TaskManager_Click(object sender, RoutedEventArgs e) =>
        Process.Start(new ProcessStartInfo("taskmgr.exe") { UseShellExecute = true });

    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

    private void Calendar_Click(object sender, RoutedEventArgs e)
    {
        var calendar = new CalendarWindow { Owner = this };
        calendar.Show();
        calendar.Activate();
    }

    private void Media_Click(object sender, RoutedEventArgs e)
    {
        var media = new MediaWindow { Owner = this };
        media.Show();
        media.Activate();
    }
}