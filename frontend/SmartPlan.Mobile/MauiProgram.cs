using Microsoft.Extensions.Logging;
using SmartPlan.Core.Services;
using SmartPlan.Core.ViewModels;
using SmartPlan.Mobile.Services;
using SmartPlan.Mobile.Views;

namespace SmartPlan.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Lab 6: Clean Dependency Injection Registrations

        // Core Services
        builder.Services.AddSingleton<IDraftStore, MauiDraftStore>();
        builder.Services.AddSingleton<IMainThread, MauiMainThread>();
        builder.Services.AddSingleton<INavigationService, ShellNavigation>();
        builder.Services.AddSingleton<ISmartPlanService, LocalSmartPlanService>();

        // ViewModels
        builder.Services.AddTransient<StudentHomeViewModel>();
        builder.Services.AddTransient<StudentPlannerViewModel>();
        builder.Services.AddSingleton<AddTaskViewModel>(); // Lab 2: ONE instance, the page and App share it
        builder.Services.AddTransient<CourseDetailViewModel>();

        // Views
        builder.Services.AddTransient<StudentHomePage>();
        builder.Services.AddTransient<StudentPlannerPage>();
        builder.Services.AddTransient<AddTaskModalPage>();
        builder.Services.AddTransient<CourseDetailPage>();
        builder.Services.AddTransient<BenchmarkPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
