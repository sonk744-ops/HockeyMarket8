using HockeyMarket.Data;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;

namespace HockeyMarket.Pages;

public class ProfilePage : BasePage
{
    private readonly VerticalStackLayout _orders = new() { Spacing=8 };

    public ProfilePage(DatabaseService db) : base(db)
    {
        Title="Профиль";

        var exportButton = new Button
        {
            Text = "Экспорт базы данных",
            BackgroundColor = Blue,
            TextColor = Colors.White,
            CornerRadius = 12,
            HeightRequest = 52,
            FontAttributes = FontAttributes.Bold
        };
        exportButton.Clicked += async (_, _) => await ExportDatabaseAsync();

        Content = new ScrollView { Content=new VerticalStackLayout { Padding=new Thickness(18,18,18,28), Spacing=14, Children={
            new Label { Text="HOCKEYMARKET  /  АККАУНТ", FontSize=10, CharacterSpacing=1.5, TextColor=Blue, FontAttributes=FontAttributes.Bold },
            Heading("Личный кабинет",27),
            new Label { Text="Вход выполнен. Данные аккаунта и история покупок хранятся в локальной базе приложения на этом телефоне.", TextColor=Color.FromArgb("#718096"), FontSize=14 },
            Heading("Копия базы данных",21),
            new Label { Text="Нажми кнопку ниже. Откроется системное меню Android — выбери «Сохранить в Файлы», «Скачать» или Google Drive, чтобы сохранить файл hockeymarket.db3.", TextColor=Color.FromArgb("#718096"), FontSize=13 },
            exportButton,
            Heading("История заказов",21), _orders
        }}};

        _ = LoadOrdersAsync();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = LoadOrdersAsync();
    }

    private async Task ExportDatabaseAsync()
    {
        try
        {
            // Обращение к БД гарантирует, что она создана и инициализирована.
            await Db.GetProductsAsync();

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "hockeymarket.db3");
            if (!File.Exists(databasePath))
            {
                await Application.Current!.MainPage!.DisplayAlert(
                    "База не найдена",
                    "Файл базы данных ещё не создан. Открой каталог и попробуй снова.",
                    "OK");
                return;
            }

            var exportPath = Path.Combine(FileSystem.CacheDirectory, "hockeymarket.db3");
            File.Copy(databasePath, exportPath, true);

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Сохранить базу данных HockeyMarket",
                File = new ShareFile(exportPath, "application/octet-stream")
            });
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert(
                "Ошибка экспорта",
                $"Не удалось подготовить копию базы данных: {ex.Message}",
                "OK");
        }
    }

    private async Task LoadOrdersAsync()
    {
        _orders.Children.Clear();
        var orders = await Db.GetOrdersAsync();
        if (orders.Count == 0)
        {
            _orders.Children.Add(new Label { Text="Пока нет оформленных заказов.", TextColor=Color.FromArgb("#718096") });
            return;
        }

        foreach (var o in orders)
            _orders.Children.Add(Card(new VerticalStackLayout { Spacing=3, Children={
                new Label { Text=$"Заказ №{o.Id} • {o.CreatedAt:dd.MM.yyyy HH:mm}", FontAttributes=FontAttributes.Bold, TextColor=Navy },
                new Label { Text=$"{o.Total:N0} ₽ • {o.Status}", TextColor=Blue }
            }}));
    }
}
