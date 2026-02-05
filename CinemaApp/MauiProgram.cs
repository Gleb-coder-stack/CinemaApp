using CinemaApp.Services;
using CinemaApp.ViewModels;
using Microsoft.Extensions.Logging;

namespace CinemaApp;

public static class MauiProgram
{
    public static IServiceProvider? ServiceProvider { get; private set; }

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Регистрация сервисов
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<IDialogService, DialogService>();

        // Регистрация ViewModels
        builder.Services.AddTransient<MoviesViewModel>();
        builder.Services.AddTransient<SessionsViewModel>();
        builder.Services.AddTransient<TicketsViewModel>();

        // Регистрация страниц
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<Views.MoviesPage>();
        builder.Services.AddTransient<Views.SessionsPage>();
        builder.Services.AddTransient<Views.TicketsPage>();

        var app = builder.Build();
        ServiceProvider = app.Services;

        return app;
    }
}