using CommunityToolkit.Maui;
using LoanTracker.Services;
using LoanTracker.ViewModels;
using LoanTracker.Views;

namespace LoanTracker;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<DatabaseService>();

        // ViewModels
        builder.Services.AddTransient<LoansViewModel>();
        builder.Services.AddTransient<LoanFormViewModel>();
        builder.Services.AddTransient<LoanDetailViewModel>();

        // Pages
        builder.Services.AddTransient<LoansPage>();
        builder.Services.AddTransient<LoanFormPage>();
        builder.Services.AddTransient<LoanDetailPage>();

        return builder.Build();
    }
}
