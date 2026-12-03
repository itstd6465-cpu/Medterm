namespace SmartPlan.Core.Models;

public class AcademicTaskItem
{
    public int Id { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ItemType { get; set; } = "Assignment"; // Assignment, Exam, Quiz
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
    public int Difficulty { get; set; } = 3;
    public string Priority { get; set; } = "Medium";
    public bool IsCompleted { get; set; }
}
