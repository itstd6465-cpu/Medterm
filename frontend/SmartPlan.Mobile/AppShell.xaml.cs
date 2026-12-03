using SmartPlan.Core;
using SmartPlan.Mobile.Views;

namespace SmartPlan.Mobile;

/// <summary>
/// Lab 4: Shell navigation architecture and deep route registrations.
/// </summary>
public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register route for detail navigation with [QueryProperty]
        Routing.RegisterRoute(Routes.CourseDetail, typeof(CourseDetailPage));
    }
}
