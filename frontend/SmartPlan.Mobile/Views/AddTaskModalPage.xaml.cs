using SmartPlan.Core.ViewModels;

namespace SmartPlan.Mobile.Views;

public partial class AddTaskModalPage : ContentPage
{
    private readonly AddTaskViewModel _vm;

    public AddTaskModalPage(AddTaskViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Lab 2: the ViewModel restores once per process
        await _vm.RestoreDraftAsync();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        // Lab 2: extra save point when leaving the tab
        await _vm.SaveDraftNowAsync();
    }
}