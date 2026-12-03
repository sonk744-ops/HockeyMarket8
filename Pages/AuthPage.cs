using HockeyMarket.Data;
using Microsoft.Maui.Controls.Shapes;

namespace HockeyMarket.Pages;

public class AuthPage : ContentPage
{
    private readonly DatabaseService _db;
    private readonly Entry _name = new() { Placeholder = "Имя и фамилия", ReturnType = ReturnType.Next };
    private readonly Entry _email = new() { Placeholder = "Логин (электронная почта)", Keyboard = Keyboard.Email, ReturnType = ReturnType.Next };
    private readonly Entry _phone = new() { Placeholder = "Телефон (необязательно)", Keyboard = Keyboard.Telephone, ReturnType = ReturnType.Next };
    private readonly Entry _password = new() { Placeholder = "Пароль", IsPassword = true, ReturnType = ReturnType.Done };
    private readonly VerticalStackLayout _nameFields = new() { Spacing = 10 };
    private readonly Button _submit = new() { Text = "Войти", BackgroundColor = Color.FromArgb("#2478D4"), TextColor = Colors.White, CornerRadius = 14, HeightRequest = 50, FontAttributes = FontAttributes.Bold };
    private readonly Button _toggle = new() { Text = "Нет аккаунта? Зарегистрироваться", BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#2478D4"), FontAttributes = FontAttributes.Bold };
    private bool _registerMode;

    public AuthPage(DatabaseService db)
    {
        _db = db;
        NavigationPage.SetHasNavigationBar(this, false);
        BackgroundColor = Color.FromArgb("#F3F7FC");
        _nameFields.Children.Add(_name);
        _nameFields.Children.Add(_phone);
        _nameFields.IsVisible = false;
        _submit.Clicked += async (_, _) => await SubmitAsync();
        _toggle.Clicked += (_, _) => SetRegisterMode(!_registerMode);
        _password.Completed += async (_, _) => await SubmitAsync();

        var logo = new Border { WidthRequest = 76, HeightRequest = 76, HorizontalOptions = LayoutOptions.Center, BackgroundColor = Color.FromArgb("#E3F0FF"), Stroke = Colors.Transparent, StrokeShape = new RoundRectangle { CornerRadius = 24 }, Content = new Label { Text = "🏒", FontSize = 38, HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center } };
        var card = new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E2EAF4"), StrokeShape = new RoundRectangle { CornerRadius = 24 }, Padding = 22, Content = new VerticalStackLayout { Spacing = 14, Children = {
            new Label { Text = "ВХОД В HOCKEYMARKET", FontSize = 11, CharacterSpacing = 1.8, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#2478D4"), HorizontalTextAlignment = TextAlignment.Center },
            new Label { Text = "Рады видеть снова", FontSize = 27, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#101D33"), HorizontalTextAlignment = TextAlignment.Center },
            new Label { Text = "Введи логин и пароль, чтобы открыть магазин", FontSize = 13, TextColor = Color.FromArgb("#718096"), HorizontalTextAlignment = TextAlignment.Center },
            _nameFields, _email, _password, _submit, _toggle
        }} };
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = new Thickness(22, 42, 22, 28), Spacing = 24, VerticalOptions = LayoutOptions.Center, Children = { logo, card, new Label { Text = "Форма • Коньки • Клюшки • Защита", FontSize = 12, TextColor = Color.FromArgb("#8A97A8"), HorizontalTextAlignment = TextAlignment.Center } } } };
    }

    private void SetRegisterMode(bool enabled)
    {
        _registerMode = enabled;
        _nameFields.IsVisible = enabled;
        _submit.Text = enabled ? "Создать аккаунт" : "Войти";
        _toggle.Text = enabled ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Зарегистрироваться";
    }

    private async Task SubmitAsync()
    {
        var email = _email.Text?.Trim() ?? "";
        var password = _password.Text ?? "";
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        { await DisplayAlert("Нужны данные", "Введи логин (электронную почту) и пароль.", "OK"); return; }

        HockeyMarket.Models.User? user;
        if (_registerMode)
        {
            if (string.IsNullOrWhiteSpace(_name.Text))
            { await DisplayAlert("Регистрация", "Введи имя и фамилию.", "OK"); return; }
            if (password.Length < 4)
            { await DisplayAlert("Пароль", "Для демо-приложения пароль должен содержать минимум 4 символа.", "OK"); return; }
            user = await _db.RegisterAsync(_name.Text.Trim(), email, password, _phone.Text ?? "");
            if (user is null)
            { await DisplayAlert("Регистрация", "Пользователь с таким логином уже существует. Войди или укажи другую почту.", "OK"); return; }
        }
        else
        {
            user = await _db.LoginAsync(email, password);
            if (user is null)
            { await DisplayAlert("Не удалось войти", "Неверный логин или пароль. Проверь данные или зарегистрируйся.", "OK"); return; }
        }

        Application.Current!.MainPage = new AppShell(_db);
        await Task.CompletedTask;
    }
}
