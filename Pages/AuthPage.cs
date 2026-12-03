using HockeyMarket.Data;
using HockeyMarket.Models;
using Microsoft.Maui.Controls.Shapes;

namespace HockeyMarket.Pages;

public class AuthPage : ContentPage
{
    private readonly DatabaseService _db;
    private readonly Entry _login = new()
    {
        Placeholder = "Логин",
        Keyboard = Keyboard.Text,
        ReturnType = ReturnType.Next,
        TextColor = Color.FromArgb("#101D33"),
        PlaceholderColor = Color.FromArgb("#8794A6"),
        BackgroundColor = Colors.White,
        IsTextPredictionEnabled = false,
        ClearButtonVisibility = ClearButtonVisibility.WhileEditing
    };
    private readonly Entry _password = new()
    {
        Placeholder = "Пароль",
        IsPassword = true,
        ReturnType = ReturnType.Done,
        TextColor = Color.FromArgb("#101D33"),
        PlaceholderColor = Color.FromArgb("#8794A6"),
        BackgroundColor = Colors.White
    };
    private readonly Button _submit = new()
    {
        Text = "Войти",
        BackgroundColor = Color.FromArgb("#2478D4"),
        TextColor = Colors.White,
        CornerRadius = 14,
        HeightRequest = 50,
        FontAttributes = FontAttributes.Bold
    };

    public AuthPage(DatabaseService db)
    {
        _db = db;
        NavigationPage.SetHasNavigationBar(this, false);
        BackgroundColor = Color.FromArgb("#F3F7FC");
        _submit.Clicked += async (_, _) => await SubmitAsync();
        _password.Completed += async (_, _) => await SubmitAsync();

        var logo = new Border
        {
            WidthRequest = 76, HeightRequest = 76,
            HorizontalOptions = LayoutOptions.Center,
            BackgroundColor = Color.FromArgb("#E3F0FF"),
            Stroke = Colors.Transparent,
            StrokeShape = new RoundRectangle { CornerRadius = 24 },
            Content = new Label { Text = "🏒", FontSize = 38,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center }
        };

        var card = new Border
        {
            BackgroundColor = Colors.White,
            Stroke = Color.FromArgb("#E2EAF4"),
            StrokeShape = new RoundRectangle { CornerRadius = 24 },
            Padding = 22,
            Content = new VerticalStackLayout
            {
                Spacing = 14,
                Children =
                {
                    new Label { Text = "ВХОД В HOCKEYMARKET", FontSize = 11,
                        CharacterSpacing = 1.8, FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#2478D4"),
                        HorizontalTextAlignment = TextAlignment.Center },
                    new Label { Text = "Добро пожаловать", FontSize = 27,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#101D33"),
                        HorizontalTextAlignment = TextAlignment.Center },
                    new Label { Text = "Введи только логин и пароль",
                        FontSize = 13, TextColor = Color.FromArgb("#718096"),
                        HorizontalTextAlignment = TextAlignment.Center },
                    _login, _password,
                    _submit,
                    new Label { Text = "Тестовые учётные записи",
                        FontSize = 11, FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#2478D4") },
                    new Label { Text = "Администратор: admin / Admin123!\\nМенеджер: manager / Manager123!\\nПокупатель: buyer / Buyer123!",
                        FontSize = 12, TextColor = Color.FromArgb("#43536A"),
                        LineBreakMode = LineBreakMode.WordWrap }
                }
            }
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(22, 42, 22, 28),
                Spacing = 24,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    logo, card,
                    new Label { Text = "Форма • Коньки • Клюшки • Защита",
                        FontSize = 12, TextColor = Color.FromArgb("#8A97A8"),
                        HorizontalTextAlignment = TextAlignment.Center }
                }
            }
        };
    }

    private async Task SubmitAsync()
    {
        var login = _login.Text?.Trim() ?? "";
        var password = _password.Text ?? "";
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Нужны данные", "Введи логин и пароль.", "OK");
            return;
        }

        _submit.IsEnabled = false;
        try
        {
            var user = await _db.LoginAsync(login, password);
            if (user is null)
            {
                await DisplayAlert("Не удалось войти",
                    "Неверный логин или пароль. Проверь раскладку клавиатуры и введённые данные.", "OK");
                return;
            }

            Application.Current!.MainPage = new AppShell(_db, user);
        }
        finally
        {
            _submit.IsEnabled = true;
        }
    }
}
