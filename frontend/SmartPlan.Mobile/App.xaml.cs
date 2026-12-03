using System.Diagnostics;
using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile;

/// <summary>
/// Lab 1: Hooks and logs the six window lifecycle events.
/// Implements draft save point on Stopped/Deactivated.
/// </summary>
public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Title = "SmartPlan — Smart Student Planner (Labs 1-7)"
        };

#if WINDOWS
        window.Width = 440;
        window.Height = 860;
#endif

        // Lab 1: Six Window Lifecycle Events
        window.Created += (s, e) => LogLifecycle("Created");
        window.Activated += (s, e) => LogLifecycle("Activated");
        window.Deactivated += (s, e) =>
        {
            LogLifecycle("Deactivated");
            AutoSaveDraftOnBackground();
        };
        window.Stopped += (s, e) =>
        {
            LogLifecycle("Stopped");
            AutoSaveDraftOnBackground();
        };
        window.Resumed += (s, e) => LogLifecycle("Resumed");
        window.Destroying += (s, e) => LogLifecycle("Destroying");

        return window;
    }

    private static void LogLifecycle(string eventName)
    {
        Debug.WriteLine($"[Lifecycle] {DateTime.Now:HH:mm:ss.fff} {eventName}");
    }

    private void AutoSaveDraftOnBackground()
    {
        try
        {
            var addTaskVm = _services.GetService<AddTaskViewModel>();
            if (addTaskVm is not null)
            {
                _ = addTaskVm.SaveDraftNowAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Lifecycle] AutoSave draft warning: {ex.Message}");
        }
    }
}
