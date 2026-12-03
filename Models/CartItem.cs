using SQLite;

namespace HockeyMarket.Models;

[Table("CartItems")]
public class CartItem
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string Size { get; set; } = "M";
    [Ignore] public decimal Total => UnitPrice * Quantity;
}
