using SQLite;

namespace HockeyMarket.Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Unique, NotNull] public string Email { get; set; } = ""; // В этом приложении поле хранит логин, не электронную почту.
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Role { get; set; } = "Покупатель";
}
