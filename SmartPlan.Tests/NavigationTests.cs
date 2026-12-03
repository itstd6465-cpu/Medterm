using SmartPlan.Core.ViewModels;

namespace SmartPlan.Tests;

/// <summary>
/// Lab 4: navigation is tested with a fake navigator; no Shell is needed.
/// </summary>
public class NavigationTests
{
    [Fact]
    public async Task OpenCourse_GoesToDetail_PassingOnlyTheCode()
    {
        var nav = new FakeNavigationService();
        var vm = new StudentPlannerViewModel(new ScriptedSmartPlanService(), new InlineMainThread(), nav);

        await vm.OpenCourseCommand.ExecuteAsync("CS342");

        // The literal string on purpose: renaming the route must break this test.
        Assert.Equal("coursedetail?courseCode=CS342", nav.Routes.Single());
    }

    [Fact]
    public async Task CourseDetail_LoadsByCode_ThenGoesBack()
    {
        var nav = new FakeNavigationService();
        var vm = new CourseDetailViewModel(new ScriptedSmartPlanService(), nav) { CourseCode = "CS355" };

        await vm.LoadAsync();
        await vm.GoBackCommand.ExecuteAsync(null);

        Assert.Equal("Database Systems", vm.Title);
        Assert.Equal("..", nav.Routes.Single());
    }
}