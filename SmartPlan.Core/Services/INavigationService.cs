namespace SmartPlan.Core.Services;

/// <summary>
/// Lab 4: ViewModels navigate through this interface, never through Shell.Current.
/// </summary>
public interface INavigationService
{
    Task GoToAsync(string route);
    Task GoBackAsync();
}