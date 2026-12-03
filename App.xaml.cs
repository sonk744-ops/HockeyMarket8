using HockeyMarket.Data;
using HockeyMarket.Pages;

namespace HockeyMarket;

public partial class App : Application
{
    public App(DatabaseService db)
    {
        InitializeComponent();
        // Не сохраняем вход между запусками: при каждом открытии приложения требуется логин и пароль.
        MainPage = new NavigationPage(new AuthPage(db)) { BarBackgroundColor = Color.FromArgb("#101D33"), BarTextColor = Colors.White };
    }
}
