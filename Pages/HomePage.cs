using HockeyMarket.Data;
using HockeyMarket.Models;
using Microsoft.Maui.Controls.Shapes;

namespace HockeyMarket.Pages;

public class HomePage : BasePage
{
    private readonly VerticalStackLayout _featured = new() { Spacing = 14 };
    public HomePage(DatabaseService db) : base(db)
    {
        Title = "HockeyMarket";
        var content = new VerticalStackLayout { Padding = new Thickness(18, 18, 18, 28), Spacing = 20 };
        var top = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 12 };
        top.Add(new VerticalStackLayout { Spacing = 2, Children = {
            new Label { Text = "HOCKEYMARKET", FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = Blue, CharacterSpacing = 2.2 },
            new Label { Text = "Привет, хоккеист!", FontSize = 23, FontAttributes = FontAttributes.Bold, TextColor = Navy }
        }}, 0, 0);
        top.Add(new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E3EAF3"), StrokeShape = new RoundRectangle { CornerRadius = 16 }, Padding = 12, Content = new Label { Text = "🏒", FontSize = 24, VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Center } }, 1, 0);
        content.Children.Add(top);

        var banner = new Grid { HeightRequest = 230 };
        banner.Add(new Image { Source = ImageSource.FromUri(new Uri("https://commons.wikimedia.org/wiki/Special:FilePath/Hockey%20equipment%20(5125694329).jpg?width=1200")), Aspect = Aspect.AspectFill, Opacity = 0.48 });
        banner.Add(new BoxView { Color = Color.FromArgb("#101D33"), Opacity = 0.78 });
        banner.Add(new VerticalStackLayout { Padding = 20, Spacing = 10, VerticalOptions = LayoutOptions.Center, Children = {
            new Label { Text = "СЕЗОН НА ЛЬДУ", FontSize = 11, CharacterSpacing = 2, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#9CCBFF") },
            new Label { Text = "Твоя игра.\nТвоя экипировка.", FontSize = 28, FontAttributes = FontAttributes.Bold, TextColor = Colors.White, LineHeight = 1.05 },
            new Label { Text = "Подготовься к каждому выходу на лёд", FontSize = 13, TextColor = Colors.White },
            new Button { Text = "Перейти в каталог  →", BackgroundColor = Color.FromArgb("#2478D4"), TextColor = Colors.White, CornerRadius = 14, FontAttributes = FontAttributes.Bold, HeightRequest = 46, HorizontalOptions = LayoutOptions.Start }
        }});
        ((Button)((VerticalStackLayout)banner.Children[2]).Children[3]).Clicked += async (_, _) => await Shell.Current.GoToAsync("//catalog");
        content.Children.Add(new Border { Stroke = Colors.Transparent, StrokeShape = new RoundRectangle { CornerRadius = 24 }, Content = banner });

        var benefits = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 8 };
        benefits.Add(Benefit("✓", "Проверенное\nкачество"), 0, 0);
        benefits.Add(Benefit("↗", "Для игры\nи тренировок"), 1, 0);
        benefits.Add(Benefit("♡", "Избранное\nпод рукой"), 2, 0);
        content.Children.Add(benefits);

        var section = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        section.Add(Heading("Популярные товары", 21), 0, 0);
        var all = new Label { Text = "Весь каталог  →", TextColor = Blue, FontSize = 12, VerticalTextAlignment = TextAlignment.Center };
        var allTap = new TapGestureRecognizer(); allTap.Tapped += async (_, _) => await Shell.Current.GoToAsync("//catalog"); all.GestureRecognizers.Add(allTap);
        section.Add(all, 1, 0);
        content.Children.Add(section);
        content.Children.Add(_featured);
        content.Children.Add(new Label { Text = "HockeyMarket  •  Экипировка для твоей игры", FontSize = 11, TextColor = Color.FromArgb("#8A97A8"), HorizontalTextAlignment = TextAlignment.Center });
        Content = new ScrollView { Content = content };
        _ = LoadAsync();
    }

    private View Benefit(string symbol, string text) => new Border
    {
        BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E5ECF5"), StrokeShape = new RoundRectangle { CornerRadius = 16 }, Padding = 10,
        Content = new VerticalStackLayout { Spacing = 5, Children = {
            new Label { Text = symbol, FontSize = 20, TextColor = Blue, FontAttributes = FontAttributes.Bold },
            new Label { Text = text, FontSize = 11, TextColor = Navy, LineBreakMode = LineBreakMode.WordWrap }
        }}
    };

    private async Task LoadAsync()
    {
        _featured.Children.Clear();
        foreach (var p in await Db.GetFeaturedAsync()) _featured.Children.Add(ProductCard(p));
    }

    private View ProductCard(Product p)
    {
        var imageFrame = new Border { HeightRequest = 132, BackgroundColor = Ice, Stroke = Colors.Transparent, StrokeShape = new RoundRectangle { CornerRadius = 16 }, Content = ProductPhotos.Create(p, 132) };
        var details = new VerticalStackLayout { Spacing = 5, Padding = new Thickness(2, 8, 2, 2), Children = {
            new Label { Text = p.Category.ToUpperInvariant(), FontSize = 10, CharacterSpacing = 1.2, TextColor = Blue, FontAttributes = FontAttributes.Bold },
            new Label { Text = p.Name, FontAttributes = FontAttributes.Bold, TextColor = Navy, FontSize = 15, LineBreakMode = LineBreakMode.TailTruncation },
            new Label { Text = p.DiscountApplied ? $"{p.EffectivePrice:N0} ₽  ·  −25%" : $"{p.Price:N0} ₽", TextColor = p.DiscountApplied ? Color.FromArgb("#C53030") : Blue, FontAttributes = FontAttributes.Bold, FontSize = 18 },
            new Label { Text = p.Stock > 0 ? "● В наличии" : "Нет в наличии", TextColor = p.Stock > 0 ? Color.FromArgb("#218653") : Colors.Red, FontSize = 11 }
        }};
        var layout = new VerticalStackLayout { Spacing = 2, Children = { imageFrame, details } };
        var card = new Border { BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E5ECF5"), StrokeShape = new RoundRectangle { CornerRadius = 20 }, Padding = 10, Content = layout };
        var tap = new TapGestureRecognizer(); tap.Tapped += async (_, _) => await Navigation.PushModalAsync(new NavigationPage(new ProductDetailPage(Db, p))); card.GestureRecognizers.Add(tap);
        return card;
    }
}
