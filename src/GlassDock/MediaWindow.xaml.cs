using System.Windows;

namespace GlassDock;

public partial class MediaWindow : Window
{
    public MediaWindow() => InitializeComponent();

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var area = SystemParameters.WorkArea;
        Left = area.Left + (area.Width - Width) / 2;
        Top = area.Bottom - Height - 112;
    }

    private void MediaKey_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string action }) return;
        var key = action switch
        {
            "previous" => (byte)0xB1,
            "toggle" => (byte)0xB3,
            "next" => (byte)0xB0,
            _ => (byte)0
        };
        if (key != 0) NativeMethods.SendMediaKey(key);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}