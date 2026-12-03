using HockeyMarket.Models;

namespace HockeyMarket.Pages;

/// <summary>
/// Фотографии хоккейной экипировки из открытых интернет-магазинов.
/// Для загрузки изображений требуется подключение к интернету.
/// Под изображением остаётся тематическая заглушка на случай недоступности источника.
/// </summary>
public static class ProductPhotos
{
    private const string Skates = "https://03.cdn37.se/3OL/images/2.619466/ccm-skridskor-tacks-xf-int.jpeg";
    private const string Helmet = "https://www.sportega.fr/casque-de-hockey-warrior-covert-cf-80-combo-black-senior-1389334-818x818-g0.webp";
    private const string Gloves = "https://www.hockeystation.com/cdn/shop/files/CCMTacksXFProProHockeyGlovesBlack_Red.png?v=1716476311&width=1080";
    private const string Stick = "https://www.bauer.com/cdn/shop/files/supreme-cp-2026-stick-v2.jpg?v=1779211417&width=750";
    private const string ShinGuards = "https://www.hokejam.lv/599-large_default/ccm-tacks-6052-sr-sitki.jpg";
    private const string Jersey = "https://shop.orebrohockey.se/images/IMAGE-ICON-JERSEY.jpg";
    private const string GeneralGear = "https://www.mensjournal.com/.image/MTk2MTM2NDM2NzUxODY5NDQ1/hockey.jpg?ar=16-9&io=1&profile=w2560";

    public static string For(Product product)
    {
        var name = (product.Name + " " + product.Category).ToLowerInvariant();
        if (name.Contains("коньк") || name.Contains("чехл")) return Skates;
        if (name.Contains("шлем") || name.Contains("маск")) return Helmet;
        if (name.Contains("перчат") || name.Contains("блокер") || name.Contains("ловушк")) return Gloves;
        if (name.Contains("клюш")) return Stick;
        if (name.Contains("щит") || name.Contains("налок") || name.Contains("нагруд") ||
            name.Contains("защит") || name.Contains("защита") || name.Contains("шеи")) return ShinGuards;
        if (name.Contains("свитер") || name.Contains("форма") || name.Contains("футбол") ||
            name.Contains("гетр") || name.Contains("термобель") || name.Contains("носк")) return Jersey;
        return GeneralGear;
    }

    private static string EmojiFor(Product product)
    {
        var n = (product.Name + " " + product.Category).ToLowerInvariant();
        if (n.Contains("коньк")) return "⛸️";
        if (n.Contains("шлем") || n.Contains("маск")) return "🪖";
        if (n.Contains("перчат")) return "🥊";
        if (n.Contains("клюш")) return "🏒";
        if (n.Contains("щит") || n.Contains("защит") || n.Contains("нагруд") || n.Contains("налок")) return "🛡️";
        if (n.Contains("свитер") || n.Contains("форма") || n.Contains("футбол")) return "👕";
        if (n.Contains("сумка")) return "🎒";
        if (n.Contains("шайба")) return "⚫";
        return string.IsNullOrWhiteSpace(product.Emoji) ? "🏒" : product.Emoji;
    }

    public static View Create(Product product, double height, double width = -1)
    {
        var placeholder = new Label
        {
            Text = EmojiFor(product),
            FontSize = Math.Max(30, height * 0.42),
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            TextColor = Color.FromArgb("#8AA8C8")
        };
        var image = new Image
        {
            Source = ImageSource.FromUri(new Uri(For(product))),
            HeightRequest = height,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };
        if (width > 0) image.WidthRequest = width;
        var grid = new Grid { HeightRequest = height };
        if (width > 0) grid.WidthRequest = width;
        grid.Children.Add(placeholder);
        grid.Children.Add(image);
        return grid;
    }
}
