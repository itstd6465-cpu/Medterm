using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

/// <summary>
/// Lab 4: Demonstrates Navigation Architecture and receiving parameters
/// via [QueryProperty].
/// </summary>
[QueryProperty(nameof(CourseCode), "courseCode")]
public partial class CourseDetailPage : ContentPage
{
    private readonly CourseDetailViewModel _vm;

    public string CourseCode
    {
        get => _vm.CourseCode;
        set => _vm.CourseCode = value;
    }

    public CourseDetailPage(CourseDetailViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync(); // the route carried only the code
    }
}
