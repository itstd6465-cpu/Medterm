using SmartPlan.Core.Models;
using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

public partial class StudentPlannerPage : ContentPage
{
    private readonly StudentPlannerViewModel _vm;

    public StudentPlannerPage(StudentPlannerViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.InitializeAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        // Lab 7: Cancel in-flight queries when navigating away
        _vm.OnLeaving();
    }

    private async void OnCourseSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CourseItem selected)
        {
            ((CollectionView)sender).SelectedItem = null;
            // Lab 4: only the code leaves this page; the ViewModel navigates.
            // CanExecute is false while a navigation runs, so a double tap pushes one page.
            if (_vm.OpenCourseCommand.CanExecute(selected.Code))
                await _vm.OpenCourseCommand.ExecuteAsync(selected.Code);
        }
    }
}
