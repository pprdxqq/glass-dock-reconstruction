using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace GlassDock;

public partial class CalendarWindow : Window
{
    private DateTime _month = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };

    public CalendarWindow()
    {
        InitializeComponent();
        _clock.Tick += (_, _) => UpdateClock();
        _clock.Start();
        RenderCalendar();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var area = SystemParameters.WorkArea;
        Left = area.Right - Width - 20;
        Top = area.Bottom - Height - 112;
        UpdateClock();
    }

    private void UpdateClock()
    {
        TimeText.Text = DateTime.Now.ToString("HH:mm");
        FullDateText.Text = DateTime.Now.ToString("dddd, d MMMM yyyy", CultureInfo.CurrentCulture);
    }

    private void RenderCalendar()
    {
        MonthText.Text = _month.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
        DaysGrid.Children.Clear();
        var offset = ((int)_month.DayOfWeek + 6) % 7;
        var days = DateTime.DaysInMonth(_month.Year, _month.Month);
        var previousMonthDays = DateTime.DaysInMonth(_month.AddMonths(-1).Year, _month.AddMonths(-1).Month);

        for (var index = 0; index < 42; index++)
        {
            var day = index - offset + 1;
            var inMonth = day >= 1 && day <= days;
            var value = inMonth ? day : day < 1 ? previousMonthDays + day : day - days;
            var date = inMonth ? new DateTime(_month.Year, _month.Month, value)
                : day < 1 ? _month.AddMonths(-1).AddDays(value - 1)
                : _month.AddMonths(1).AddDays(value - 1);

            var button = new Button
            {
                Content = value.ToString(),
                Margin = new Thickness(2),
                FontSize = 12,
                Foreground = inMonth ? Brushes.White : new SolidColorBrush(Color.FromRgb(105, 112, 125)),
                Background = date.Date == DateTime.Today ? new SolidColorBrush(Color.FromRgb(71, 127, 245)) : Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = date.ToString("D", CultureInfo.CurrentCulture)
            };
            button.Click += (_, _) => FullDateText.Text = date.ToString("dddd, d MMMM yyyy", CultureInfo.CurrentCulture);
            DaysGrid.Children.Add(button);
        }
    }

    private void PreviousMonth_Click(object sender, RoutedEventArgs e) { _month = _month.AddMonths(-1); RenderCalendar(); }
    private void NextMonth_Click(object sender, RoutedEventArgs e) { _month = _month.AddMonths(1); RenderCalendar(); }
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}