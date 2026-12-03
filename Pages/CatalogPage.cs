using HockeyMarket.Data;
using HockeyMarket.Models;
using Microsoft.Maui.Controls.Shapes;

namespace HockeyMarket.Pages;

public class CatalogPage : BasePage
{
    private readonly VerticalStackLayout _items = new() { Spacing = 12 };
    private readonly SearchBar _search = new() { Placeholder = "Найти клюшку, шлем, форму...", BackgroundColor = Colors.White };
    private readonly Picker _category = new() { Title = "Все категории", ItemsSource = new List<string> { "Все", "Форма", "Защита", "Клюшки", "Коньки", "Аксессуары" }, SelectedIndex = 0 };
    private readonly Picker _sort = new() { Title = "Сортировка", ItemsSource = new List<string> { "По названию", "Цена: сначала дешевле", "Цена: сначала дороже" }, SelectedIndex = 0 };
    private readonly Label _count = new() { FontSize = 12, TextColor = Color.FromArgb("#718096") };

    public CatalogPage(DatabaseService db) : base(db)
    {
        Title = "Каталог";
        _search.TextChanged += async (_, _) => await LoadAsync();
        _category.SelectedIndexChanged += async (_, _) => await LoadAsync();
        _sort.SelectedIndexChanged += async (_, _) => await LoadAsync();
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = new Thickness(18, 18, 18, 26), Spacing = 14, Children = {
            new Label { Text = "МАГАЗИН", FontSize = 11, CharacterSpacing = 2, FontAttributes = FontAttributes.Bold, TextColor = Blue },
            Heading("Каталог экипировки", 27),
            new Label { Text = "Подбери снаряжение под свою игру.", FontSize = 14, TextColor = Color.FromArgb("#718096") },
            Card(new VerticalStackLayout { Spacing = 10, Children = { _search, _category, _sort } }),
            _count,
            _items
        }}};
        _ = LoadAsync();
    }

    protected override void OnAppearing() { base.OnAppearing(); _ = LoadAsync(); }

    private async Task LoadAsync()
    {
        _items.Children.Clear();
        var category = _category.SelectedItem?.ToString() ?? "Все";
        var products = await Db.GetProductsAsync(_search.Text, category);
        products = (_sort.SelectedItem?.ToString()) switch
        {
            "Цена: сначала дешевле" => products.OrderBy(p => p.EffectivePrice).ToList(),
            "Цена: сначала дороже" => products.OrderByDescending(p => p.EffectivePrice).ToList(),
            _ => products.OrderBy(p => p.Name).ToList()
        };
        _count.Text = $"Найдено товаров: {products.Count}";
        if (products.Count == 0)
        {
            _items.Children.Add(Card(new VerticalStackLayout { Spacing = 6, Children = {
                new Label { Text = "Ничего не найдено", FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = Navy },
                new Label { Text = "Попробуй изменить запрос или выбрать другую категорию.", TextColor = Color.FromArgb("#718096") }
            }}));
            return;
        }
        foreach (var p in products)
        {
            var photo = new Border { WidthRequest = 112, HeightRequest = 116, Stroke = Colors.Transparent, BackgroundColor = Ice, StrokeShape = new RoundRectangle { CornerRadius = 14 }, Content = ProductPhotos.Create(p, 116, 112) };
            var details = new VerticalStackLayout { Spacing = 5, VerticalOptions = LayoutOptions.Center, Children = {
                new Label { Text = p.Category.ToUpperInvariant(), FontSize = 9, CharacterSpacing = 1.1, TextColor = Blue, FontAttributes = FontAttributes.Bold },
                new Label { Text = p.Name, FontAttributes = FontAttributes.Bold, TextColor = Navy, FontSize = 14, LineBreakMode = LineBreakMode.WordWrap },
                new Label { Text = p.DiscountApplied ? $"{p.EffectivePrice:N0} ₽  ·  −25%" : $"{p.Price:N0} ₽", FontSize = 17, TextColor = p.DiscountApplied ? Color.FromArgb("#C53030") : Blue, FontAttributes = FontAttributes.Bold },
                new Label { Text = p.Stock <= 0 ? "Нет в наличии" : p.Stock <= 3 ? $"Осталось мало · {p.Stock} шт." : $"В наличии · {p.Stock} шт.", FontSize = 11, TextColor = p.Stock <= 3 ? Colors.Red : Color.FromArgb("#218653"), FontAttributes = p.Stock <= 3 ? FontAttributes.Bold : FontAttributes.None }
            }};
            var fav = new Button { Text = await Db.IsFavoriteAsync(p.Id) ? "♥" : "♡", WidthRequest = 38, HeightRequest = 38, Padding = 0, CornerRadius = 13, BackgroundColor = Ice, TextColor = Blue, FontSize = 19, VerticalOptions = LayoutOptions.Start };
            fav.Clicked += async (_, _) =>
            {
                try
                {
                    await Db.ToggleFavoriteAsync(p.Id);
                    fav.Text = await Db.IsFavoriteAsync(p.Id) ? "♥" : "♡";
                }
                catch (Exception ex) { await DisplayAlert("Избранное", ex.Message, "OK"); }
            };
            var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 11 };
            row.Add(photo, 0, 0); row.Add(details, 1, 0); row.Add(fav, 2, 0);
            var card = new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E5ECF5"), StrokeShape = new RoundRectangle { CornerRadius = 20 }, Padding = 10, Content = row };
            var tap = new TapGestureRecognizer(); tap.Tapped += async (_, _) => await Navigation.PushModalAsync(new NavigationPage(new ProductDetailPage(Db, p))); photo.GestureRecognizers.Add(tap); details.GestureRecognizers.Add(tap);
            _items.Children.Add(card);
        }
    }
}
