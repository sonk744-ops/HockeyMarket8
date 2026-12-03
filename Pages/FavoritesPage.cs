using HockeyMarket.Data;
using HockeyMarket.Models;
using Microsoft.Maui.Controls.Shapes;

namespace HockeyMarket.Pages;

public class FavoritesPage : BasePage
{
    private readonly VerticalStackLayout _items = new() { Spacing = 10 };
    public FavoritesPage(DatabaseService db) : base(db)
    {
        Title = "Избранное";
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 18, Spacing = 14, Children = { Heading("Избранное", 27), new Label { Text = "Товары, которые ты сохранил.", TextColor = Color.FromArgb("#718096") }, _items } } };
        _ = LoadAsync();
    }
    protected override void OnAppearing() { base.OnAppearing(); _ = LoadAsync(); }
    private async Task LoadAsync()
    {
        _items.Children.Clear();
        var products = await Db.GetFavoritesAsync();
        if (products.Count == 0)
        {
            _items.Children.Add(Card(new Label { Text = "Пока пусто. Открой каталог и нажми ♡ у понравившегося товара.", TextColor = Color.FromArgb("#718096") }));
            return;
        }
        foreach (var product in products)
        {
            var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 12 };
            row.Add(new Border { WidthRequest = 88, HeightRequest = 90, Stroke = Colors.Transparent, BackgroundColor = Ice, StrokeShape = new RoundRectangle { CornerRadius = 13 }, Content = ProductPhotos.Create(product, 90, 88) }, 0, 0);
            row.Add(new VerticalStackLayout { Spacing = 3, Children = {
                new Label { Text = product.Name, FontAttributes = FontAttributes.Bold, TextColor = Navy, FontSize = 14 },
                new Label { Text = product.Category, FontSize = 11, TextColor = Color.FromArgb("#718096") },
                new Label { Text = product.DiscountApplied ? $"{product.EffectivePrice:N0} ₽  ·  −25%" : $"{product.Price:N0} ₽", TextColor = product.DiscountApplied ? Color.FromArgb("#C53030") : Blue, FontAttributes = FontAttributes.Bold }
            }}, 1, 0);
            var remove = new Button { Text = "♥", WidthRequest = 42, HeightRequest = 42, BackgroundColor = Ice, TextColor = Blue, CornerRadius = 12 };
            remove.Clicked += async (_, _) =>
            {
                try { await Db.ToggleFavoriteAsync(product.Id); await LoadAsync(); }
                catch (Exception ex) { await DisplayAlert("Избранное", ex.Message, "OK"); }
            };
            row.Add(remove, 2, 0);
            var card = new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E5ECF5"), StrokeShape = new RoundRectangle { CornerRadius = 18 }, Padding = 10, Content = row };
            var tap = new TapGestureRecognizer();
            tap.Tapped += async (_, _) => await Navigation.PushModalAsync(new NavigationPage(new ProductDetailPage(Db, product)));
            card.GestureRecognizers.Add(tap);
            _items.Children.Add(card);
        }
    }
}
