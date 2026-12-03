using HockeyMarket.Models;

namespace HockeyMarket.Pages;

/// <summary>Фотографии хоккейной экипировки из открытых интернет-источников. Для загрузки нужен интернет.</summary>
public static class ProductPhotos
{
    // Изображения подобраны по типу товара; используются прямые URL изображений.
    private const string Skates = "https://www.sourceforsports.ca/cdn/shop/collections/b4d247bafa9000ba2e18b717eea996f8.jpg?v=1748988955";
    private const string Helmet = "https://images.squarespace-cdn.com/content/v1/655bd493a0565f0b4b1bb968/bf999a22-cc0e-480e-a3c0-3c9e7513122f/Hockey-Gear.jpeg";
    private const string Gloves = "https://hockeyone.de/cdn/shop/collections/Howies_Load.png?v=1775801636";
    private const string Gear = "https://www.mensjournal.com/.image/MTk2MTM2NDM2NzUxODY5NDQ1/hockey.jpg?ar=16-9&io=1&profile=w2560";
    private const string Commons = "https://commons.wikimedia.org/wiki/Special:FilePath/";
    private static string Wiki(string file) => Commons + Uri.EscapeDataString(file) + "?width=1000";

    public static string For(Product product)
    {
        var name = (product.Name + " " + product.Category).ToLowerInvariant();
        if (name.Contains("коньк")) return Skates;
        if (name.Contains("шлем") || name.Contains("маска")) return Helmet;
        if (name.Contains("перчат") || name.Contains("блокер") || name.Contains("ловушка")) return Gloves;
        if (name.Contains("клюш")) return Wiki("Eishockeyschläger des KEC (Trainingszentrum).jpg");
        if (name.Contains("свитер") || name.Contains("форма") || name.Contains("футболка") || name.Contains("гетр") || name.Contains("термобельё") || name.Contains("носки"))
            return Wiki("Chicago Blackhawks - Stanley cup champions 2010 (4759002706).jpg");
        if (name.Contains("нагрудник") || name.Contains("защит") || name.Contains("щитк") || name.Contains("налокот")) return Gear;
        if (name.Contains("сумка")) return Helmet;
        if (name.Contains("шайба") || name.Contains("мяч") || name.Contains("лента") || name.Contains("воск")) return Gear;
        return Wiki("Hockey equipment rom.jpg");
    }

    public static Image Create(Product product, double height, double width = -1)
    {
        var image = new Image
        {
            Source = ImageSource.FromUri(new Uri(For(product))),
            HeightRequest = height,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };
        if (width > 0) image.WidthRequest = width;
        return image;
    }
}
