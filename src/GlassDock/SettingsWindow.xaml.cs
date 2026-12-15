using Microsoft.Win32;
using System.Windows;

namespace GlassDock;

public partial class SettingsWindow : Window
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "GlassDock";
    private bool _loading = true;

    public SettingsWindow()
    {
        InitializeComponent();
        StartupCheck.IsChecked = IsStartupEnabled();
        _loading = false;
    }

    private bool IsStartupEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, false);
            return key?.GetValue(AppName) is string;
        }
        catch (UnauthorizedAccessException) { return false; }
    }

    private void StartupCheck_Changed(object sender, RoutedEventArgs e)
    {
        if (_loading) return;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, true)
                ?? Registry.CurrentUser.CreateSubKey(RunKey, true);
            if (StartupCheck.IsChecked == true)
            {
                var executable = Environment.ProcessPath;
                if (!string.IsNullOrWhiteSpace(executable))
                    key.SetValue(AppName, $"\"{executable}\"");
            }
            else key.DeleteValue(AppName, false);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Couldn't update startup settings: {ex.Message}", "Glass Dock",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            StartupCheck.IsChecked = IsStartupEnabled();
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var area = SystemParameters.WorkArea;
        Left = area.Right - Width - 20;
        Top = area.Bottom - Height - 112;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}