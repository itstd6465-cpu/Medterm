using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 5 & Lab 7: Search and Smart Schedule generation.
/// Implements CancellationToken cancellation, "Latest Only" race-condition guard,
/// and heavy Task.Run computation with IMainThread progress reporting.
/// </summary>
public partial class StudentPlannerViewModel : ObservableObject
{
    private readonly ISmartPlanService _service;
    private readonly IMainThread _mainThread;
    private readonly INavigationService _nav;
    private CancellationTokenSource? _cts;
    private bool _loaded;

    [ObservableProperty]
    private string _query = string.Empty;

    [ObservableProperty]
    private IReadOnlyList<CourseItem> _courses = [];

    [ObservableProperty]
    private IReadOnlyList<StudySessionItem> _smartSessions = [];

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _status = "Ready";

    [ObservableProperty]
    private string _progress = string.Empty;

    [ObservableProperty]
    private double _dailyHours = 3.0;

    public StudentPlannerViewModel(ISmartPlanService service, IMainThread mainThread, INavigationService nav)
    {
        _nav = nav;
        _service = service;
        _mainThread = mainThread;
    }

    partial void OnQueryChanged(string value)
    {
        // Lab 7: Cancel previous in-flight queries immediately when typing
        _cts?.Cancel();
    }

    public void OnLeaving()
    {
        // Lab 7: Lifecycle-aware cancellation on navigating away
        _cts?.Cancel();
    }

    public async Task InitializeAsync()
    {
        if (_loaded) return; // keep the search results when coming back from a detail page
        Courses = await _service.GetCoursesAsync();
        _loaded = true;
    }

    // Lab 4: pass the ID (course code), not the object.
    [RelayCommand]
    private Task OpenCourseAsync(string code) =>
        _nav.GoToAsync($"{Routes.CourseDetail}?courseCode={Uri.EscapeDataString(code)}");

    [RelayCommand(AllowConcurrentExecutions = true)]
    public async Task SearchAsync()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var cts = _cts;
        var ct = cts.Token;

        IsBusy = true;
        Status = "Searching courses...";
        Progress = string.Empty;

        try
        {
            var results = await _service.SearchCoursesAsync(Query, ct);

            // Latest Only pattern: verify this reply matches the latest active request
            if (cts == _cts)
            {
                Courses = results;
                Status = $"Found {results.Count} courses";
            }
        }
        catch (OperationCanceledException)
        {
            if (cts == _cts)
            {
                Status = "Search canceled";
            }
        }
        catch (Exception ex)
        {
            if (cts == _cts)
            {
                Status = $"Error: {ex.Message}";
            }
        }
        finally
        {
            if (cts == _cts)
            {
                IsBusy = false;
            }
        }
    }

    [RelayCommand]
    public async Task GenerateScheduleAsync()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var cts = _cts;
        var ct = cts.Token;

        IsBusy = true;
        Status = "Generating study plan...";
        Progress = "Starting...";

        try
        {
            var sessions = await _service.GenerateSmartScheduleAsync(
                DailyHours,
                ct,
                pct => _mainThread.InvokeAsync(() =>
                {
                    // Func<int, Task>, not Action<int>: an async lambda there would be async void
                    if (cts == _cts) Progress = $"Building schedule: {pct}%";
                }));

            if (cts == _cts)
            {
                SmartSessions = sessions;
                Status = $"Generated {sessions.Count} revision sessions";
            }
        }
        catch (OperationCanceledException)
        {
            if (cts == _cts)
            {
                Status = "Generation canceled";
            }
        }
        catch (Exception ex)
        {
            if (cts == _cts)
            {
                Status = $"Error: {ex.Message}";
            }
        }
        finally
        {
            if (cts == _cts)
            {
                IsBusy = false;
                Progress = string.Empty;
            }
        }
    }
}
