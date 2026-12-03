using SQLite;

namespace HockeyMarket.Models;

[Table("Favorites")]
public class Favorite
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int ProductId { get; set; }
}
