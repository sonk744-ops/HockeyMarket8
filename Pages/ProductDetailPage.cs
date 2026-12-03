using HockeyMarket.Data;
using HockeyMarket.Models;
using Microsoft.Maui.Controls.Shapes;

namespace HockeyMarket.Pages;

public class ProductDetailPage : BasePage
{
    private readonly Product _product;
    private readonly Picker _sizePicker;

    public ProductDetailPage(DatabaseService db, Product product) : base(db)
    {
        _product = product;
        Title = product.Name;
        _sizePicker = new Picker { Title = "Выбери размер", ItemsSource = product.Sizes.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList() };
        if (_sizePicker.Items.Count > 0) _sizePicker.SelectedIndex = 0;

        var hero = new Border
        {
            BackgroundColor = Color.FromArgb("#EAF4FF"),
            Stroke = Colors.Transparent,
            StrokeShape = new RoundRectangle { CornerRadius = 24 },
            HeightRequest = 270,
            Content = ProductPhotos.Create(product, 270)
        };
        var favorite = new Button { Text = "♡ В избранное", BackgroundColor = Colors.White, TextColor = Color.FromArgb("#2478D4"), BorderColor = Color.FromArgb("#D9E7F7"), BorderWidth = 1, CornerRadius = 14, HeightRequest = 48, FontAttributes = FontAttributes.Bold };
        favorite.Clicked += async (_, _) =>
        {
            await Db.ToggleFavoriteAsync(_product.Id);
            favorite.Text = await Db.IsFavoriteAsync(_product.Id) ? "♥ В избранном" : "♡ В избранное";
        };
        var add = PrimaryButton("Добавить в корзину  +", async () =>
        {
            if (_sizePicker.SelectedItem is null) { await DisplayAlert("Размер", "Выбери размер товара.", "OK"); return; }
            try
            {
                await Db.AddToCartAsync(_product, _sizePicker.SelectedItem.ToString()!);
                await DisplayAlert("HockeyMarket", "Товар добавлен в корзину.", "Отлично");
            }
            catch (InvalidOperationException ex) { await DisplayAlert("Не удалось добавить товар", ex.Message, "OK"); }
        });

        Content = new ScrollView { Content = new VerticalStackLayout { Padding = new Thickness(18, 18, 18, 28), Spacing = 16, Children = {
            hero,
            new Label { Text = "HOCKEYMARKET  /  " + product.Category.ToUpperInvariant(), FontSize = 10, CharacterSpacing = 1.2, TextColor = Color.FromArgb("#2478D4"), FontAttributes = FontAttributes.Bold },
            Heading(product.Name, 28),
            new Label { Text = "Экипировка для уверенной игры на льду.", FontSize = 13, TextColor = Color.FromArgb("#718096") },
            new Label { Text = product.DiscountApplied ? $"{product.EffectivePrice:N0} ₽  (скидка 25%; обычная цена {product.Price:N0} ₽)" : $"{product.Price:N0} ₽", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = product.DiscountApplied ? Color.FromArgb("#C53030") : Color.FromArgb("#2478D4") },
            Card(new VerticalStackLayout { Spacing = 8, Children = {
                new Label { Text = "Описание", FontAttributes = FontAttributes.Bold, FontSize = 17, TextColor = Color.FromArgb("#101D33") },
                new Label { Text = product.Description, TextColor = Color.FromArgb("#526176"), LineBreakMode = LineBreakMode.WordWrap },
                new Label { Text = $"В наличии: {product.Stock} шт.", TextColor = product.Stock > 0 ? Color.FromArgb("#218653") : Colors.Red, FontAttributes = FontAttributes.Bold }
            }}),
            new Label { Text = "Размер", FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#101D33") },
            _sizePicker,
            add,
            favorite
        }}};
        _ = LoadFavoriteStateAsync(favorite);
    }

    private async Task LoadFavoriteStateAsync(Button favorite)
    {
        favorite.Text = await Db.IsFavoriteAsync(_product.Id) ? "♥ В избранном" : "♡ В избранное";
    }
}
