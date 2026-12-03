namespace SmartPlan.Core.Services;

/// <summary>
/// Lab 7: UI Thread marshaling abstraction.
/// Decouples view models from platform-specific MainThread invocation.
/// </summary>
public interface IMainThread
{
    Task InvokeAsync(Action action);
}
