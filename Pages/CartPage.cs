using HockeyMarket.Data;
using HockeyMarket.Models;

namespace HockeyMarket.Pages;

public class CartPage : BasePage
{
    private readonly VerticalStackLayout _items = new() { Spacing=10 };
    private readonly Label _total = new() { FontSize=22, FontAttributes=FontAttributes.Bold, TextColor=Color.FromArgb("#101D33") };
    public CartPage(DatabaseService db) : base(db)
    {
        Title="Корзина";
        var checkout = PrimaryButton("Оформить заказ", async () => await CheckoutAsync());
        Content = new ScrollView { Content=new VerticalStackLayout { Padding=18, Spacing=14, Children={
            Heading("Корзина",27), _items, _total, checkout
        }}};
        _ = LoadAsync();
    }
    protected override void OnAppearing() { base.OnAppearing(); _ = LoadAsync(); }
    private async Task LoadAsync()
    {
        _items.Children.Clear();
        var cart = await Db.GetCartAsync();
        foreach (var item in cart)
        {
            var row = new Grid { ColumnDefinitions={new ColumnDefinition(GridLength.Star),new ColumnDefinition(GridLength.Auto),new ColumnDefinition(GridLength.Auto)}, ColumnSpacing=8 };
            row.Add(new VerticalStackLayout { Spacing=2, Children={
                new Label { Text=item.ProductName, TextColor=Navy, FontAttributes=FontAttributes.Bold },
                new Label { Text=$"Размер {item.Size} • {item.UnitPrice:N0} ₽", FontSize=12, TextColor=Color.FromArgb("#718096") }
            }},0,0);
            var qty = new HorizontalStackLayout { Spacing=5, VerticalOptions=LayoutOptions.Center, Children={
                new Button { Text="−", WidthRequest=35, HeightRequest=35, Padding=0, BackgroundColor=Ice, TextColor=Blue },
                new Label { Text=item.Quantity.ToString(), VerticalTextAlignment=TextAlignment.Center, TextColor=Navy },
                new Button { Text="+", WidthRequest=35, HeightRequest=35, Padding=0, BackgroundColor=Ice, TextColor=Blue }
            }};
            ((Button)qty.Children[0]).Clicked += async (_,_) =>
            {
                try { await Db.UpdateCartQuantityAsync(item, -1); await LoadAsync(); }
                catch (Exception ex) { await DisplayAlert("Корзина", ex.Message, "OK"); }
            };
            ((Button)qty.Children[2]).Clicked += async (_,_) =>
            {
                try { await Db.UpdateCartQuantityAsync(item, 1); await LoadAsync(); }
                catch (Exception ex) { await DisplayAlert("Корзина", ex.Message, "OK"); }
            };
            row.Add(qty,1,0);
            row.Add(new Label { Text=$"{item.Total:N0} ₽", TextColor=Blue, FontAttributes=FontAttributes.Bold, VerticalTextAlignment=TextAlignment.Center },2,0);
            _items.Children.Add(Card(row));
        }
        _total.Text = $"Итого: {cart.Sum(x=>x.Total):N0} ₽";
        if (cart.Count == 0) _items.Children.Add(new Label { Text="Корзина пока пуста. Добавь товары из каталога.", TextColor=Color.FromArgb("#718096") });
    }
    private async Task CheckoutAsync()
    {
        var cart = await Db.GetCartAsync();
        if (cart.Count == 0) { await DisplayAlert("Корзина","Сначала добавь товары в корзину.","OK"); return; }
        var name = await DisplayPromptAsync("Оформление заказа","Имя покупателя:");
        if (string.IsNullOrWhiteSpace(name)) return;
        var phone = await DisplayPromptAsync("Оформление заказа","Номер телефона:");
        if (string.IsNullOrWhiteSpace(phone)) return;
        var address = await DisplayPromptAsync("Оформление заказа","Адрес доставки:");
        if (string.IsNullOrWhiteSpace(address)) return;
        try
        {
            await Db.PlaceOrderAsync(name,phone,address);
            await DisplayAlert("Заказ оформлен","Заказ сохранён в локальной базе данных.","Отлично");
            await LoadAsync();
        }
        catch (InvalidOperationException ex) { await DisplayAlert("Не удалось оформить заказ", ex.Message, "OK"); }
    }
}
