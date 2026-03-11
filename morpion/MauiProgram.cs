using Microsoft.Extensions.Logging;
using MauiMorpion.Services;
using MauiMorpion.ViewModels;
using MauiMorpion.Views;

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
                fonts.AddFont("OpenSans-Regular.ttf",  "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IAiPlayer, IAPlayer>();

        builder.Services.AddSingleton<SQLiteGameHistoryService>();
        builder.Services.AddSingleton<IGameHistoryService>(sp =>
            sp.GetRequiredService<SQLiteGameHistoryService>());

        builder.Services.AddTransient<GameViewModel>();
        builder.Services.AddTransient<HistoryViewModel>();

        builder.Services.AddTransient<GamePage>();
        builder.Services.AddTransient<HistoryPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        var dbService = app.Services.GetRequiredService<SQLiteGameHistoryService>();
        dbService.InitAsync().GetAwaiter().GetResult();

        return app;
    }
}
