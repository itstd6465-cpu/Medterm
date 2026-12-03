using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Tests;

/// <summary>
/// Lab 6: Test doubles / Fakes for isolating ViewModels from platforms.
/// </summary>
public class FakeDraftStore : IDraftStore
{
    private DraftSnapshot? _stored;

    public Task SaveDraftAsync(DraftSnapshot draft)
    {
        _stored = draft;
        return Task.CompletedTask;
    }

    public Task<DraftSnapshot?> LoadDraftAsync() => Task.FromResult(_stored);

    public Task ClearDraftAsync()
    {
        _stored = null;
        return Task.CompletedTask;
    }
}

public class InlineMainThread : IMainThread
{
    public Task InvokeAsync(Action action)
    {
        action();
        return Task.CompletedTask;
    }
}

public class FakeNavigationService : INavigationService
{
    public List<string> Routes { get; } = new();

    public Task GoToAsync(string route)
    {
        Routes.Add(route);
        return Task.CompletedTask;
    }

    public Task GoBackAsync() => GoToAsync("..");
}

public class ScriptedSmartPlanService : ISmartPlanService
{
    // false: a reply still arrives after cancellation (proves the latest-only guard).
    // true: the token really cancels the wait (proves cancellation).
    public bool HonorCancellation { get; set; }
    public List<AcademicTaskItem> Added { get; } = new();
    public List<int> ReportedProgress { get; } = new();

    private readonly Dictionary<string, TaskCompletionSource<IReadOnlyList<CourseItem>>> _gates = new();

    public TaskCompletionSource<IReadOnlyList<CourseItem>> GateFor(string query)
    {
        if (!_gates.TryGetValue(query, out var tcs))
        {
            tcs = new TaskCompletionSource<IReadOnlyList<CourseItem>>(TaskCreationOptions.RunContinuationsAsynchronously);
            _gates[query] = tcs;
        }
        return tcs;
    }

    public Task<IReadOnlyList<CourseItem>> GetCoursesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<CourseItem>>([
            new() { Id = 1, Code = "CS342", Title = "Mobile App Dev" },
            new() { Id = 2, Code = "CS355", Title = "Database Systems" }
        ]);

    public Task<IReadOnlyList<CourseItem>> SearchCoursesAsync(string query, CancellationToken ct) =>
        HonorCancellation ? GateFor(query).Task.WaitAsync(ct) : GateFor(query).Task;

    public Task<IReadOnlyList<AcademicTaskItem>> GetTasksAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<AcademicTaskItem>>([]);

    public Task<AcademicTaskItem> AddTaskAsync(AcademicTaskItem task, CancellationToken ct = default)
    {
        Added.Add(task);
        return Task.FromResult(task);
    }

    public async Task<IReadOnlyList<StudySessionItem>> GenerateSmartScheduleAsync(
        double dailyHours,
        CancellationToken ct,
        Func<int, Task>? onProgressPercent = null)
    {
        foreach (var pct in new[] { 50, 100 })
        {
            if (onProgressPercent is not null) await onProgressPercent(pct);
            ReportedProgress.Add(pct);
        }
        return [new() { Id = 1, CourseCode = "CS342", TopicTitle = "Test Session", DurationMinutes = 45 }];
    }
}
