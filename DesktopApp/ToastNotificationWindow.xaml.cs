using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace DesktopApp;

public partial class ToastNotificationWindow : Window
{
    private readonly DispatcherTimer _timer = new();
    private readonly string _message;
    private readonly string _backgroundHex;

    public ToastNotificationWindow(string message, string backgroundHex)
    {
        _message = message;
        _backgroundHex = backgroundHex;
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Container.Background = CreateBrush(_backgroundHex);
        MessageText.Text = _message;

        BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));

        _timer.Interval = TimeSpan.FromSeconds(3);
        _timer.Tick += TimerTick;
        _timer.Start();
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        _timer.Stop();
        _timer.Tick -= TimerTick;
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        _timer.Stop();
        var fadeOut = new DoubleAnimation(0, TimeSpan.FromMilliseconds(220))
        {
            FillBehavior = FillBehavior.Stop
        };
        fadeOut.Completed += (_, _) => Close();
        BeginAnimation(OpacityProperty, fadeOut);
    }

    public void UpdatePosition(double right, double top)
    {
        this.UpdateLayout();
        var width = ActualWidth;
        if (double.IsNaN(width) || width <= 0)
        {
            width = Container.ActualWidth;
        }

        Left = right - width;
        Top = top;
    }

    public double GetCurrentHeight()
    {
        this.UpdateLayout();
        return ActualHeight > 0 ? ActualHeight : Container.ActualHeight;
    }

    private static SolidColorBrush CreateBrush(string hex)
    {
        try
        {
            return (SolidColorBrush)(new BrushConverter().ConvertFromString(hex) ?? new SolidColorBrush(Colors.SeaGreen));
        }
        catch
        {
            return new SolidColorBrush(Colors.SeaGreen);
        }
    }
}
