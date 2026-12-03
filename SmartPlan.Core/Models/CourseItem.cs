namespace SmartPlan.Core.Models;

public class CourseItem
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public int Difficulty { get; set; } = 3;
    public string ColorHex { get; set; } = "#4F46E5";
    public int EnrolledStudents { get; set; } = 95;
}
