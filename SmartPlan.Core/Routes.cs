namespace SmartPlan.Core;

/// <summary>Lab 4: every route name in the app, in one place.</summary>
public static class Routes
{
    // Root pages: ShellContent in AppShell.xaml.
    public const string Home = "home";
    public const string Planner = "planner";
    public const string AddTask = "addtask";
    public const string Benchmark = "benchmark";

    // Pushed page: registered in AppShell.xaml.cs.
    public const string CourseDetail = "coursedetail";

    // Pop one page.
    public const string Back = "..";
}