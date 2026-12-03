using SmartPlan.Core.Models;
using SmartPlan.Core.ViewModels;

namespace SmartPlan.Tests;

/// <summary>
/// Lab 7: Automated verification of Concurrency, Cancellation, and "Latest Only" pattern.
/// </summary>
public class PlannerConcurrencyTests
{
    [Fact]
    public async Task OutOfOrderResponses_LatestOnlyPattern_PreventsStaleOverwrite()
    {
        // Arrange
        var service = new ScriptedSmartPlanService();
        var mainThread = new InlineMainThread();
        var vm = new StudentPlannerViewModel(service, mainThread, new FakeNavigationService());

        // First slow query
        vm.Query = "slow";
        var firstSearch = vm.SearchCommand.ExecuteAsync(null);

        // Second fast query
        vm.Query = "fast";
        var secondSearch = vm.SearchCommand.ExecuteAsync(null);

        // Fast completes first
        var fastResults = new List<CourseItem> { new() { Id = 99, Code = "FAST", Title = "Fast Course" } };
        service.GateFor("fast").SetResult(fastResults);
        await secondSearch;

        Assert.Equal(fastResults, vm.Courses);

        // Slow finishes later
        var slowResults = new List<CourseItem> { new() { Id = 1, Code = "SLOW", Title = "Slow Course" } };
        service.GateFor("slow").SetResult(slowResults);
        await firstSearch;

        // Assert: VM must still hold the newer results, ignoring the stale older reply
        Assert.Equal(fastResults, vm.Courses);
        Assert.Equal("Found 1 courses", vm.Status);
        Assert.False(vm.IsBusy);
    }

    [Fact]
    public async Task OnLeaving_CancelsInFlightSearch()
    {
        var service = new ScriptedSmartPlanService { HonorCancellation = true };
        var mainThread = new InlineMainThread();
        var vm = new StudentPlannerViewModel(service, mainThread, new FakeNavigationService())
        {
            Query = "pending"
        };

        var searchTask = vm.SearchCommand.ExecuteAsync(null);
        Assert.True(vm.IsBusy);

        // Navigate away
        vm.OnLeaving();

        // The gate is never released: only the token can end this search.
        await searchTask.WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal("Search canceled", vm.Status);
        Assert.False(vm.IsBusy);
    }

    [Fact]
    public async Task TypingNewQuery_CancelsInFlightSearch()
    {
        var service = new ScriptedSmartPlanService { HonorCancellation = true };
        var vm = new StudentPlannerViewModel(service, new InlineMainThread(), new FakeNavigationService())
        {
            Query = "pending"
        };
        var searchTask = vm.SearchCommand.ExecuteAsync(null);

        vm.Query = "other";
        await searchTask.WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal("Search canceled", vm.Status);
        Assert.False(vm.IsBusy);
    }

    [Fact]
    public async Task GenerateSchedule_ReportsProgressAndCompletes()
    {
        var service = new ScriptedSmartPlanService();
        var mainThread = new InlineMainThread();
        var vm = new StudentPlannerViewModel(service, mainThread, new FakeNavigationService());

        var seen = new List<string>();
        vm.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(vm.Progress)) seen.Add(vm.Progress); };

        await vm.GenerateScheduleCommand.ExecuteAsync(null);

        Assert.False(vm.IsBusy);
        Assert.Single(vm.SmartSessions);
        Assert.Contains("Building schedule: 50%", seen);
        Assert.Equal([50, 100], service.ReportedProgress);
        Assert.Contains("Generated 1 revision sessions", vm.Status);
    }
}
