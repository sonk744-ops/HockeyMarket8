using Microsoft.Extensions.Logging;
using HockeyMarket.Data;
using HockeyMarket.Pages;

namespace HockeyMarket;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<AuthPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<CatalogPage>();
        builder.Services.AddTransient<FavoritesPage>();
        builder.Services.AddTransient<CartPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<AdminPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
