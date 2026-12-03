using SQLite;

namespace HockeyMarket.Models;

[Table("Products")]
public class Product
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [MaxLength(100), NotNull] public string Name { get; set; } = "";
    [MaxLength(50)] public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string Sizes { get; set; } = "S, M, L, XL";
    public int Stock { get; set; }
    public string Emoji { get; set; } = "🏒";
    public bool IsFeatured { get; set; }
    [Ignore] public bool DiscountApplied { get; set; }
    [Ignore] public decimal EffectivePrice => DiscountApplied ? Math.Round(Price * 0.75m, 2) : Price;
}
