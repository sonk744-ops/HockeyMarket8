using SQLite;

namespace HockeyMarket.Models;

[Table("Orders")]
public class Order
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Новый";
}
