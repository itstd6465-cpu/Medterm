using System.Diagnostics;
using SmartPlan.Core;
using SmartPlan.Core.Services;

namespace SmartPlan.Mobile.Services;

/// <summary>Lab 4: the only file in the app that touches Shell.Current.</summary>
public class ShellNavigation : INavigationService
{
    public async Task GoToAsync(string route)
    {
        await Shell.Current.GoToAsync(route);
        Debug.WriteLine($"[Nav] {route} -> {Shell.Current.CurrentState.Location}");
    }

    public Task GoBackAsync() => GoToAsync(Routes.Back);
}