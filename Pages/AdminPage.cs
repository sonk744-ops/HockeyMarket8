using System.Globalization;
using HockeyMarket.Data;
using HockeyMarket.Models;

namespace HockeyMarket.Pages;

// Учебная панель для демонстрации CRUD-операций. Для реального магазина требуется авторизация администратора.
public class AdminPage : BasePage
{
    private readonly VerticalStackLayout _items = new() { Spacing = 10 };
    public AdminPage(DatabaseService db) : base(db)
    {
        Title = "Управление";
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = new Thickness(18,18,18,28), Spacing = 14, Children = {
            new Label { Text = "HOCKEYMARKET  /  ADMIN", FontSize = 10, CharacterSpacing = 1.5, TextColor = Blue, FontAttributes = FontAttributes.Bold },
            Heading("Управление товарами", 26),
            new Label { Text = "Управляй ассортиментом: добавляй товары, обновляй цены и контролируй остатки. Учебная панель для демонстрационного экзамена.", TextColor = Color.FromArgb("#718096"), FontSize = 14 },
            PrimaryButton("＋ Добавить товар", async () => await AddProductAsync()),
            _items
        }}};
        _ = LoadAsync();
    }
    protected override void OnAppearing() { base.OnAppearing(); _ = LoadAsync(); }

    private async Task LoadAsync()
    {
        _items.Children.Clear();
        foreach (var p in await Db.GetProductsAsync())
        {
            var info = new VerticalStackLayout { Spacing = 3, Children = {
                new Label { Text = $"{p.Emoji}  {p.Name}", FontAttributes = FontAttributes.Bold, TextColor = Navy },
                new Label { Text = $"{p.Category} • {p.Price:N0} ₽ • остаток: {p.Stock}", FontSize = 12, TextColor = Color.FromArgb("#718096") }
            }};
            var edit = new Button { Text = "Изменить", BackgroundColor = Ice, TextColor = Blue, CornerRadius = 10, FontSize = 12, Padding = new Thickness(10, 4) };
            edit.Clicked += async (_, _) => await EditProductAsync(p);
            var delete = new Button { Text = "Удалить", BackgroundColor = Color.FromArgb("#FFF0F0"), TextColor = Color.FromArgb("#C53030"), CornerRadius = 10, FontSize = 12, Padding = new Thickness(10, 4) };
            delete.Clicked += async (_, _) =>
            {
                if (await DisplayAlert("Удаление", $"Удалить товар «{p.Name}»?", "Удалить", "Отмена"))
                {
                    await Db.DeleteProductAsync(p);
                    await LoadAsync();
                }
            };
            var actions = new HorizontalStackLayout { Spacing = 8, Children = { edit, delete } };
            _items.Children.Add(Card(new VerticalStackLayout { Spacing = 10, Children = { info, actions } }));
        }
    }

    private async Task AddProductAsync()
    {
        var p = new Product { Category = "Форма", Sizes = "S, M, L, XL", Emoji = "🏒" };
        if (await EditFieldsAsync(p)) { await Db.SaveProductAsync(p); await LoadAsync(); }
    }

    private async Task EditProductAsync(Product product)
    {
        var copy = new Product { Id = product.Id, Name = product.Name, Category = product.Category, Description = product.Description, Price = product.Price, Sizes = product.Sizes, Stock = product.Stock, Emoji = product.Emoji, IsFeatured = product.IsFeatured };
        if (await EditFieldsAsync(copy)) { await Db.SaveProductAsync(copy); await LoadAsync(); }
    }

    private async Task<bool> EditFieldsAsync(Product p)
    {
        var name = await DisplayPromptAsync("Товар", "Название:", initialValue: p.Name);
        if (string.IsNullOrWhiteSpace(name)) return false;
        var category = await DisplayActionSheet("Категория", "Отмена", null, "Форма", "Защита", "Клюшки", "Коньки", "Аксессуары");
        if (string.IsNullOrWhiteSpace(category) || category == "Отмена") return false;
        var priceText = await DisplayPromptAsync("Товар", "Цена в евро:", initialValue: p.Price.ToString("0.00", CultureInfo.InvariantCulture), keyboard: Keyboard.Numeric);
        if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price) || price < 0)
        { await DisplayAlert("Ошибка", "Укажи корректную цену, например 49.90.", "OK"); return false; }
        var stockText = await DisplayPromptAsync("Товар", "Количество на складе:", initialValue: p.Stock.ToString(), keyboard: Keyboard.Numeric);
        if (!int.TryParse(stockText, out var stock) || stock < 0)
        { await DisplayAlert("Ошибка", "Количество должно быть целым числом не меньше нуля.", "OK"); return false; }
        var description = await DisplayPromptAsync("Товар", "Описание:", initialValue: p.Description);
        if (description is null) return false;
        var sizes = await DisplayPromptAsync("Товар", "Размеры через запятую:", initialValue: p.Sizes);
        if (string.IsNullOrWhiteSpace(sizes)) return false;
        p.Name = name.Trim(); p.Category = category; p.Price = price; p.Stock = stock; p.Description = description.Trim(); p.Sizes = sizes.Trim();
        return true;
    }
}
