using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using NAudio.CoreAudioApi;

namespace GlassDock;

public partial class ControlCenterWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private DateTime _deadline;
    private bool _running;
    private bool _loadingAudio = true;

    public ControlCenterWindow()
    {
        InitializeComponent();
        _timer.Tick += Timer_Tick;
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            VolumeSlider.Value = device.AudioEndpointVolume.MasterVolumeLevelScalar * 100;
            MuteButton.Content = device.AudioEndpointVolume.Mute ? "Unmute" : "Mute";
        }
        catch (Exception) { VolumeLabel.Text = "N/A"; }
        _loadingAudio = false;
    }

    private void VolumeSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        VolumeLabel.Text = $"{(int)VolumeSlider.Value}%";
        if (_loadingAudio) return;
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            device.AudioEndpointVolume.MasterVolumeLevelScalar = (float)(VolumeSlider.Value / 100);
        }
        catch (Exception ex) { TimerStatus.Text = $"Audio control unavailable: {ex.Message}"; }
    }

    private void Mute_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            device.AudioEndpointVolume.Mute = !device.AudioEndpointVolume.Mute;
            MuteButton.Content = device.AudioEndpointVolume.Mute ? "Unmute" : "Mute";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Glass Dock"); }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var area = SystemParameters.WorkArea;
        Left = area.Right - Width - 18;
        Top = area.Bottom - Height - 112;
    }

    private void OpenSetting_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string uri }) return;
        try { Process.Start(new ProcessStartInfo("explorer.exe", uri) { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Glass Dock"); }
    }

    private void Timer_Click(object sender, RoutedEventArgs e)
    {
        if (_running)
        {
            _timer.Stop();
            _running = false;
            TimerButton.Content = "Start";
            TimerStatus.Text = "Timer stopped";
            return;
        }

        if (!int.TryParse(MinutesBox.Text, out var minutes) || minutes is < 1 or > 180)
        {
            MessageBox.Show("Enter a duration between 1 and 180 minutes.", "Glass Dock");
            return;
        }

        _deadline = DateTime.Now.AddMinutes(minutes);
        _running = true;
        TimerButton.Content = "Stop";
        _timer.Start();
        Timer_Tick(this, EventArgs.Empty);
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        var remaining = _deadline - DateTime.Now;
        if (remaining <= TimeSpan.Zero)
        {
            _timer.Stop();
            _running = false;
            TimerButton.Content = "Start";
            TimerStatus.Text = "Time is up!";
            MessageBox.Show("Your focus timer is complete.", "Glass Dock",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        TimerStatus.Text = $"Remaining: {remaining:mm\\:ss}";
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow { Owner = this };
        settings.Show();
        settings.Activate();
    }

    private void PowerAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string action }) return;
        if (action != "lock")
        {
            var choice = MessageBox.Show($"Are you sure you want to {action} this PC?",
                "Glass Dock", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (choice != MessageBoxResult.Yes) return;
        }

        try
        {
            var start = action switch
            {
                "lock" => new ProcessStartInfo("rundll32.exe", "user32.dll,LockWorkStation"),
                "sleep" => new ProcessStartInfo("rundll32.exe", "powrprof.dll,SetSuspendState 0,1,0"),
                "restart" => new ProcessStartInfo("shutdown.exe", "/r /t 0"),
                "shutdown" => new ProcessStartInfo("shutdown.exe", "/s /t 0"),
                _ => null
            };
            if (start is not null) Process.Start(start);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Glass Dock"); }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}