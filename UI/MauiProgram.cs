using Infrastructure;
using Microsoft.Extensions.Logging;
using ApplicationLayer;
using Domain;

namespace UI;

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
        Task.Run(LibraryFile.EnsureCreatedAsync)
            .GetAwaiter()
            .GetResult();
        builder.Services.AddSingleton(_ => new JsonLibraryStorage(LibraryFile.GetPath()));
        builder.Services.AddSingleton<IDeckRepository, DeckRepository>();
        builder.Services.AddTransient<DecksViewModel>();
        builder.Services.AddTransient<DeckViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<DeckPage>();
        builder.Services.AddSingleton<DeckService>();
        builder.Services.AddSingleton<CardService>();
        builder.Services.AddSingleton<ICardRepository, CardRepository>();
        builder.Services.AddSingleton<IDialogService, DialogService>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
