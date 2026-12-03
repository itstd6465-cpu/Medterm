using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

public partial class StudentHomePage : ContentPage
{
    private readonly StudentHomeViewModel _vm;
    private readonly IDispatcherTimer _heartbeatTimer;
    private int _ticks;
    private DateTime _lastTick;

    public StudentHomePage(StudentHomeViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        // Lab 7: Heartbeat Hitch Detector
        _lastTick = DateTime.UtcNow;
        _heartbeatTimer = Dispatcher.CreateTimer();
        _heartbeatTimer.Interval = TimeSpan.FromMilliseconds(100);
        _heartbeatTimer.Tick += (s, e) =>
        {
            var now = DateTime.UtcNow;
            var gap = (now - _lastTick).TotalMilliseconds;
            if (_ticks > 0 && gap > 250)
            {
                System.Diagnostics.Debug.WriteLine($"[Heartbeat] UI Thread HITCH: gap of {gap:F0}ms!");
            }
            _lastTick = now;
            _ticks++;
            HeartbeatLabel.Text = $"UI Heartbeat: {_ticks} (Fluid Responsiveness)";
        };
        _heartbeatTimer.Start();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
