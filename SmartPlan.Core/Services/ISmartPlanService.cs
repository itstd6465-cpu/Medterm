using SmartPlan.Core.Models;

namespace SmartPlan.Core.Services;

public interface ISmartPlanService
{
    Task<IReadOnlyList<CourseItem>> GetCoursesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CourseItem>> SearchCoursesAsync(string query, CancellationToken ct);
    Task<IReadOnlyList<AcademicTaskItem>> GetTasksAsync(CancellationToken ct = default);
    Task<AcademicTaskItem> AddTaskAsync(AcademicTaskItem task, CancellationToken ct = default);
    Task<IReadOnlyList<StudySessionItem>> GenerateSmartScheduleAsync(
        double dailyHours,
        CancellationToken ct,
        Func<int, Task>? onProgressPercent = null);
}
