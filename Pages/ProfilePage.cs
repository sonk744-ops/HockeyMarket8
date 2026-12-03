using HockeyMarket.Data;

namespace HockeyMarket.Pages;

public class ProfilePage : BasePage
{
    private readonly VerticalStackLayout _orders = new() { Spacing=8 };
    public ProfilePage(DatabaseService db) : base(db)
    {
        Title="Профиль";
        var name = new Entry { Placeholder="Имя" };
        var email = new Entry { Placeholder="Электронная почта", Keyboard=Keyboard.Email };
        var phone = new Entry { Placeholder="Телефон", Keyboard=Keyboard.Telephone };
        var password = new Entry { Placeholder="Пароль", IsPassword=true };
        var register = PrimaryButton("Зарегистрироваться", async () => {
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(email.Text) || string.IsNullOrWhiteSpace(password.Text))
            { await DisplayAlert("Проверка","Заполни имя, почту и пароль.","OK"); return; }
            var user = await Db.RegisterAsync(name.Text.Trim(),email.Text.Trim(),password.Text,phone.Text ?? "");
            await DisplayAlert("HockeyMarket", user is null ? "Пользователь с такой почтой уже существует." : "Регистрация сохранена на устройстве.", "OK");
        });
        var login = PrimaryButton("Войти", async () => {
            var user = await Db.LoginAsync(email.Text?.Trim() ?? "",password.Text ?? "");
            await DisplayAlert("HockeyMarket",user is null ? "Неверная почта или пароль." : $"Добро пожаловать, {user.FullName}!","OK");
        });
        Content = new ScrollView { Content=new VerticalStackLayout { Padding=new Thickness(18,18,18,28), Spacing=14, Children={
            new Label { Text="HOCKEYMARKET  /  АККАУНТ", FontSize=10, CharacterSpacing=1.5, TextColor=Blue, FontAttributes=FontAttributes.Bold },
            Heading("Личный кабинет",27),
            new Label { Text="Заказы и покупки — в одном месте. Создай аккаунт или войди.", TextColor=Color.FromArgb("#718096"), FontSize=14 },
            Card(new VerticalStackLayout { Spacing=10, Children={name,email,phone,password,register,login} }),
            Heading("История заказов",21), _orders
        }}};
        _ = LoadOrdersAsync();
    }
    protected override void OnAppearing() { base.OnAppearing(); _ = LoadOrdersAsync(); }
    private async Task LoadOrdersAsync()
    {
        _orders.Children.Clear();
        var orders = await Db.GetOrdersAsync();
        if (orders.Count == 0) { _orders.Children.Add(new Label { Text="Пока нет оформленных заказов.", TextColor=Color.FromArgb("#718096") }); return; }
        foreach (var o in orders)
            _orders.Children.Add(Card(new VerticalStackLayout { Spacing=3, Children={
                new Label { Text=$"Заказ №{o.Id} • {o.CreatedAt:dd.MM.yyyy HH:mm}", FontAttributes=FontAttributes.Bold, TextColor=Navy },
                new Label { Text=$"{o.Total:N0} ₽ • {o.Status}", TextColor=Blue }
            }}));
    }
}
