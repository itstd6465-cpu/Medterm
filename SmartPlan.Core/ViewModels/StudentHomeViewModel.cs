using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 1 & Lab 5: Student Home dashboard with daily metrics and Pomodoro focus.
/// </summary>
public partial class StudentHomeViewModel : ObservableObject
{
    private readonly ISmartPlanService _service;

    [ObservableProperty]
    private string _studentGreeting = "Welcome, Shahd";

    [ObservableProperty]
    private string _studentIdBadge = "ID: 6465";

    [ObservableProperty]
    private string _todayDateText = DateTime.Today.ToString("dddd, MMM dd");

    [ObservableProperty]
    private string _streakText = "🔥 7-Day Study Streak";

    [ObservableProperty]
    private double _todayProgressRatio = 0.65;

    [ObservableProperty]
    private string _todayProgressPercentage = "65%";

    [ObservableProperty]
    private string _tasksCompletedSummary = "5 / 8 Completed";

    [ObservableProperty]
    private string _studyHoursSummary = "3.2h / 4.0h";

    [ObservableProperty]
    private string _pomodoroDisplay = "25:00";

    [ObservableProperty]
    private bool _isPomodoroActive;

    public ObservableCollection<StudySessionItem> TodaySessions { get; } = new();

    public StudentHomeViewModel(ISmartPlanService service)
    {
        _service = service;
    }

    public async Task LoadAsync()
    {
        TodaySessions.Clear();
        TodaySessions.Add(new StudySessionItem
        {
            Id = 1,
            CourseCode = "CS342",
            TopicTitle = "Mobile App Architecture & Lab 07",
            ScheduledDate = DateTime.Today,
            DurationMinutes = 50,
            IsCompleted = true
        });
        TodaySessions.Add(new StudySessionItem
        {
            Id = 2,
            CourseCode = "CS355",
            TopicTitle = "Database Indexing & B-Trees",
            ScheduledDate = DateTime.Today,
            DurationMinutes = 45,
            IsCompleted = false
        });
        TodaySessions.Add(new StudySessionItem
        {
            Id = 3,
            CourseCode = "MA210",
            TopicTitle = "Linear Algebra Eigenvalues Revision",
            ScheduledDate = DateTime.Today,
            DurationMinutes = 40,
            IsCompleted = false
        });

        var tasks = await _service.GetTasksAsync();
        foreach (var task in tasks.Skip(3))
        {
            TodaySessions.Add(new StudySessionItem
            {
                Id = 100 + task.Id,
                CourseCode = task.CourseCode,
                TopicTitle = task.Title,
                ScheduledDate = task.DueDate,
                DurationMinutes = 45,
                IsCompleted = task.IsCompleted
            });
        }
    }

    [RelayCommand]
    private void TogglePomodoro()
    {
        IsPomodoroActive = !IsPomodoroActive;
        PomodoroDisplay = IsPomodoroActive ? "Focusing · 24:59" : "25:00";
    }
}
