using HockeyMarket.Data;
using HockeyMarket.Pages;
using HockeyMarket.Models;

namespace HockeyMarket;

public partial class AppShell : Shell
{
    public AppShell(DatabaseService db, User currentUser)
    {
        InitializeComponent();

        var tabs = new TabBar();
        tabs.Items.Add(new ShellContent { Title = "Главная", Route = "home", Content = new HomePage(db) });
        tabs.Items.Add(new ShellContent { Title = "Каталог", Route = "catalog", Content = new CatalogPage(db) });
        tabs.Items.Add(new ShellContent { Title = "Избранное", Route = "favorites", Content = new FavoritesPage(db) });
        tabs.Items.Add(new ShellContent { Title = "Корзина", Route = "cart", Content = new CartPage(db) });
        tabs.Items.Add(new ShellContent { Title = "Профиль", Route = "profile", Content = new ProfilePage(db) });
        if (currentUser.Role == "Администратор" || currentUser.Role == "Менеджер")
            tabs.Items.Add(new ShellContent { Title = "Управление", Route = "admin", Content = new AdminPage(db) });
        Shell.SetTabBarBackgroundColor(tabs, Colors.White);
        Shell.SetTabBarForegroundColor(tabs, Color.FromArgb("#2478D4"));
        Shell.SetTabBarUnselectedColor(tabs, Color.FromArgb("#8794A6"));
        Shell.SetTabBarTitleColor(tabs, Color.FromArgb("#2478D4"));
        Items.Add(tabs);
    }
}
