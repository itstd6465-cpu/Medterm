namespace SmartPlan.Core.Models;

public class StudySessionItem
{
    public int Id { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string TopicTitle { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; } = DateTime.Today;
    public int DurationMinutes { get; set; } = 45;
    public bool IsCompleted { get; set; }
}
