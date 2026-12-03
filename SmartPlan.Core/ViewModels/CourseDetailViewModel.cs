using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartPlan.Core.Models;
using SmartPlan.Core.Services;

namespace SmartPlan.Core.ViewModels;

/// <summary>
/// Lab 4: Demonstrates Navigation Architecture and receiving parameters
/// via [QueryProperty].
/// </summary>
public partial class CourseDetailViewModel : ObservableObject
{
    private readonly ISmartPlanService _service;
    private readonly INavigationService _nav;

    [ObservableProperty]
    private string _courseCode = string.Empty;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _instructor = string.Empty;

    [ObservableProperty]
    private string _room = string.Empty;

    [ObservableProperty]
    private string _schedule = string.Empty;

    [ObservableProperty]
    private int _difficulty = 3;

    [ObservableProperty]
    private int _enrolledStudents = 95;

    [ObservableProperty]
    private string _colorHex = "#4F46E5";

    public CourseDetailViewModel(ISmartPlanService service, INavigationService nav)
    {
        _service = service;
        _nav = nav;
    }

    [RelayCommand]
    private Task GoBackAsync() => _nav.GoBackAsync();

    // Lab 4: the page received only the code; it loads its own data in OnAppearing.
    public async Task LoadAsync()
    {
        var code = CourseCode;

        var courses = await _service.GetCoursesAsync();
        var found = courses.FirstOrDefault(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        if (found is not null)
        {
            Title = found.Title;
            Instructor = found.Instructor;
            Room = found.Room;
            Schedule = found.Schedule;
            Difficulty = found.Difficulty;
            EnrolledStudents = found.EnrolledStudents;
            ColorHex = found.ColorHex;
        }
        else
        {
            Title = "Course not found";
        }
    }
}
