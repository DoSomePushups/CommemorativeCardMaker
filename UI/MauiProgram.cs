using ApplicationLayer;
using Domain;
using Infrastructure;
using Microsoft.Extensions.Logging;

namespace UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        ErrorHandling.Subscribe();
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        AddServicesInfrastructure(builder);
        AddServicesDomain(builder);
        AddServicesApplication(builder);
        AddServicesUI(builder);
#if DEBUG
        builder.Logging.AddDebug();
#endif
        var app = builder.Build();
        var initializer = app.Services.GetRequiredService<LibraryInitializer>();
        Task.Run(() => PhotoFile.EnsureSeededAsync("example.jpg"))
            .GetAwaiter()
            .GetResult();
        Task.Run(() => initializer.EnsureInitializedAsync())
            .GetAwaiter()
            .GetResult();
        return app;
    }

    private static void AddServicesInfrastructure(MauiAppBuilder builder)
        => builder.Services.AddSingleton(_ => new JsonLibraryStorage(LibraryFile.GetPath()));

    private static void AddServicesDomain(MauiAppBuilder builder)
    {
        var libraryStoreGetter = (IServiceProvider sp) => sp.GetRequiredService<LibraryStore>();
        builder.Services
            .AddSingleton<IDeckRepository>(libraryStoreGetter)
            .AddSingleton<ICardRepository>(libraryStoreGetter)
            .AddSingleton<ILibrarySaver>(libraryStoreGetter);
    }

    private static void AddServicesApplication(MauiAppBuilder builder)
        => builder.Services
        .AddSingleton<LibraryStore>()
        .AddSingleton<DeckService>()
        .AddSingleton<CardService>()
        .AddSingleton<LibraryInitializer>()
        .AddSingleton<VisualizationService>();

    private static void AddServicesUI(MauiAppBuilder builder)
        => builder.Services
        .AddSingleton<IDialogService, DialogService>()
        .AddSingleton<IImagePicker, ImagePicker>()
        .AddTransient<DecksViewModel>()
        .AddTransient<DeckViewModel>()
        .AddTransient<CardEditViewModel>()
        .AddTransient<MainPage>()
        .AddTransient<DeckPage>()
        .AddTransient<CardEditPage>()
        .AddTransient<VisualizationViewModel>()
        .AddTransient<VisualizationPage>();
}