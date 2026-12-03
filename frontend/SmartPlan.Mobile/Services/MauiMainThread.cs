using SmartPlan.Core.Services;

namespace SmartPlan.Mobile.Services;

/// <summary>
/// Lab 7: Platform UI-thread marshaling implementation for .NET MAUI.
/// </summary>
public class MauiMainThread : IMainThread
{
    public Task InvokeAsync(Action action) =>
        MainThread.InvokeOnMainThreadAsync(action);
}
