using SQLite;

namespace HockeyMarket.Models;

[Table("OrderItems")]
public class OrderItem
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string Size { get; set; } = "M";
}
