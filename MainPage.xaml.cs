using System.Diagnostics;
using System.Globalization;

namespace ClockApp;

public partial class MainPage : ContentPage
{
    private readonly Stopwatch _stopwatch = new();
    private IDispatcherTimer? _timer;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_timer is null)
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(30);
            _timer.Tick += (_, _) => UpdateStopwatch();
        }

        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer?.Stop();
    }

    private void OnStartStop(object? sender, EventArgs e)
    {
        if (_stopwatch.IsRunning)
        {
            _stopwatch.Stop();
            StartStopButton.Text = "Старт";
        }
        else
        {
            _stopwatch.Start();
            StartStopButton.Text = "Стоп";
        }
    }

    private void OnReset(object? sender, EventArgs e)
    {
        _stopwatch.Reset();
        StartStopButton.Text = "Старт";
        UpdateStopwatch();
    }

    private void UpdateStopwatch()
    {
        var t = _stopwatch.Elapsed;
        StopwatchDisplay.Text = string.Create(CultureInfo.InvariantCulture,
            $"{(int)t.TotalMinutes % 100:00}:{t.Seconds:00}.{t.Milliseconds / 10:00}");
    }
}
