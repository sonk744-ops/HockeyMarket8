namespace HockeyMarket.Pages;

public class BasePage : ContentPage
{
    protected readonly Data.DatabaseService Db;
    protected readonly Color Navy = Color.FromArgb("#101D33");
    protected readonly Color Blue = Color.FromArgb("#2478D4");
    protected readonly Color Ice = Color.FromArgb("#EAF4FF");
    protected BasePage(Data.DatabaseService db) { Db = db; BackgroundColor = Color.FromArgb("#F5F8FC"); }
    protected Label Heading(string text, double size=25) => new() { Text=text, FontSize=size, FontAttributes=FontAttributes.Bold, TextColor=Navy };
    protected Button PrimaryButton(string text, Func<Task> action)
    {
        var b = new Button { Text=text, BackgroundColor=Blue, TextColor=Colors.White, CornerRadius=14, FontAttributes=FontAttributes.Bold, HeightRequest=48 };
        b.Clicked += async (_, _) =>
        {
            if (!b.IsEnabled) return;
            b.IsEnabled = false;
            try { await action(); }
            catch (Exception ex) { await DisplayAlert("Ошибка", ex.Message, "OK"); }
            finally { b.IsEnabled = true; }
        };
        return b;
    }
    protected Frame Card(View content) => new() { Content=content, BackgroundColor=Colors.White, BorderColor=Color.FromArgb("#E5ECF5"), CornerRadius=18, Padding=14, HasShadow=false };
}
