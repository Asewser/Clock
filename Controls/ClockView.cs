using System.Globalization;
using Microsoft.Maui.Dispatching;

namespace ClockApp.Controls;

public class ClockView : SegmentDisplay
{
    private IDispatcherTimer? _timer;

    public ClockView()
    {
        Text = Now();

        Loaded += (_, _) => StartTimer();
        Unloaded += (_, _) => _timer?.Stop();
    }

    private static string Now() => DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

    private void StartTimer()
    {
        if (_timer is null)
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(100);
            _timer.Tick += (_, _) => Text = Now();
        }

        Text = Now();
        _timer.Start();
    }
}
