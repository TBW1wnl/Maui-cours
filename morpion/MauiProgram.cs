using Microsoft.Extensions.Logging;
using MauiMorpion.Views;
using MauiMorpion.ViewModels;

namespace MauiMorpion;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf",    "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf",   "OpenSansSemibold");
            });

        // ── Injection de dépendances ──────────────────────────────────────

        // ViewModel
        builder.Services.AddTransient<GameViewModel>();

        // Vue
        builder.Services.AddTransient<GamePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
