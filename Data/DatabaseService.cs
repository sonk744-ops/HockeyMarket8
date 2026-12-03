using SQLite;
using HockeyMarket.Models;

namespace HockeyMarket.Data;

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    private async Task InitAsync()
    {
        if (_db is not null) return;
        await _initLock.WaitAsync();
        try
        {
            if (_db is not null) return;
            var path = Path.Combine(FileSystem.AppDataDirectory, "hockeymarket.db3");
            _db = new SQLiteAsyncConnection(path);
            await _db.CreateTableAsync<Product>();
            await _db.CreateTableAsync<CartItem>();
            await _db.CreateTableAsync<Favorite>();
            await _db.CreateTableAsync<Order>();
            await _db.CreateTableAsync<OrderItem>();
            await _db.CreateTableAsync<User>();
            // Миграция для уже установленной версии приложения: добавляем колонку роли,
            // если база была создана старой версией.
            try { await _db.ExecuteAsync("ALTER TABLE Users ADD COLUMN Role TEXT NOT NULL DEFAULT 'Покупатель'"); }
            catch { /* Колонка уже существует — это нормально. */ }

            if (await _db.Table<Product>().CountAsync() == 0)
                await SeedAsync();
            else
            {
                // Однократный перевод старых цен из евро-подобных значений в рубли.
                var existingProducts = await _db.Table<Product>().ToListAsync();
                if (existingProducts.Count > 0 && existingProducts.Max(p => p.Price) < 1000m)
                {
                    foreach (var product in existingProducts)
                    {
                        product.Price = Math.Round(product.Price * 100m, 0);
                        await _db.UpdateAsync(product);
                    }
                }
            }

            await EnsureDemoUsersAsync();
        }
        finally { _initLock.Release(); }
    }

    private static string HashPassword(string password) =>
        Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(password)));

    private async Task EnsureDemoUsersAsync()
    {
        var demoUsers = new[]
        {
            new User { FullName = "Администратор HockeyMarket", Email = "admin",
                Phone = "", Role = "Администратор", PasswordHash = HashPassword("Admin123!") },
            new User { FullName = "Менеджер HockeyMarket", Email = "meneger",
                Phone = "", Role = "Менеджер", PasswordHash = HashPassword("Manager123!") },
            new User { FullName = "Покупатель HockeyMarket", Email = "user",
                Phone = "", Role = "Покупатель", PasswordHash = HashPassword("Buyer123!") }
        };

        foreach (var demo in demoUsers)
        {
            var existing = await _db!.Table<User>().Where(u => u.Email == demo.Email).FirstOrDefaultAsync();
            if (existing is null)
                await _db.InsertAsync(demo);
            else if (string.IsNullOrWhiteSpace(existing.Role))
            {
                existing.Role = demo.Role;
                await _db.UpdateAsync(existing);
            }
        }

        // У старых зарегистрированных пользователей роль по умолчанию — покупатель.
        var allUsers = await _db!.Table<User>().ToListAsync();
        foreach (var user in allUsers.Where(u => string.IsNullOrWhiteSpace(u.Role)))
        {
            user.Role = "Покупатель";
            await _db.UpdateAsync(user);
        }
    }

    // По методичке: скидка 25% действует на товары, по которым не было заказов в предыдущем календарном месяце.
    private async Task ApplyMonthlyDiscountsAsync(List<Product> products)
    {
        if (_db is null || products.Count == 0) return;
        var currentMonthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var previousMonthStart = currentMonthStart.AddMonths(-1);
        var previousMonthOrderIds = (await _db.Table<Order>().ToListAsync())
            .Where(o => o.CreatedAt >= previousMonthStart && o.CreatedAt < currentMonthStart)
            .Select(o => o.Id).ToHashSet();
        var soldProductIds = (await _db.Table<OrderItem>().ToListAsync())
            .Where(item => previousMonthOrderIds.Contains(item.OrderId))
            .Select(item => item.ProductId).ToHashSet();
        foreach (var product in products)
            product.DiscountApplied = !soldProductIds.Contains(product.Id);
    }

    private async Task SeedAsync()
    {
        var products = new List<Product>
        {
            new() { Name="Игровой свитер Pro", Category="Форма", Description="Дышащий игровой свитер для тренировок и матчей. Удобная посадка и прочные швы.", Price=6990m, Sizes="XS, S, M, L, XL", Stock=18, Emoji="🏒", IsFeatured=true },
            new() { Name="Шлем защитный", Category="Защита", Description="Защитный хоккейный шлем с регулируемой посадкой.", Price=11900m, Sizes="S, M, L", Stock=9, Emoji="🪖", IsFeatured=true },
            new() { Name="Хоккейные перчатки", Category="Защита", Description="Перчатки с усиленной защитой пальцев и ладони.", Price=8450m, Sizes="12, 13, 14", Stock=12, Emoji="🥅", IsFeatured=true },
            new() { Name="Гетры хоккейные", Category="Форма", Description="Эластичные гетры для тренировок и игр.", Price=2490m, Sizes="S, M, L", Stock=30, Emoji="🧦" },
            new() { Name="Клюшка композитная", Category="Клюшки", Description="Лёгкая композитная клюшка для уверенного контроля шайбы.", Price=14900m, Sizes="55, 60, 65 flex", Stock=7, Emoji="🏑", IsFeatured=true },
            new() { Name="Коньки хоккейные", Category="Коньки", Description="Удобные коньки с надёжной фиксацией голеностопа.", Price=18900m, Sizes="39, 40, 41, 42, 43", Stock=6, Emoji="⛸️" },
            new() { Name="Нагрудник игрока", Category="Защита", Description="Защита корпуса с амортизирующими вставками.", Price=9900m, Sizes="S, M, L, XL", Stock=10, Emoji="🛡️" },
            new() { Name="Шорты хоккейные", Category="Форма", Description="Защитные хоккейные шорты с анатомической посадкой.", Price=10900m, Sizes="S, M, L, XL", Stock=8, Emoji="🩳" },
            new() { Name="Налокотники игрока", Category="Защита", Description="Защита локтевого сустава с мягкой внутренней подкладкой.", Price=5490m, Sizes="S, M, L, XL", Stock=3, Emoji="🛡️" },
            new() { Name="Щитки хоккейные", Category="Защита", Description="Щитки для защиты голени и колена во время игры.", Price=7490m, Sizes="12, 13, 14, 15", Stock=14, Emoji="🛡️" },
            new() { Name="Защита шеи", Category="Защита", Description="Лёгкая защита шеи с регулируемой застёжкой.", Price=1990m, Sizes="S, M, L", Stock=2, Emoji="🛡️" },
            new() { Name="Капа спортивная", Category="Аксессуары", Description="Защитная капа для тренировок и матчей.", Price=1250m, Sizes="Универсальный", Stock=22, Emoji="😁" },
            new() { Name="Сумка для экипировки", Category="Аксессуары", Description="Вместительная сумка с отделением для влажной экипировки.", Price=6490m, Sizes="M, L", Stock=5, Emoji="🎒" },
            new() { Name="Чехлы для лезвий", Category="Аксессуары", Description="Пара защитных чехлов для хранения и переноски коньков.", Price=1490m, Sizes="S, M, L", Stock=3, Emoji="⛸️" },
            new() { Name="Шайба тренировочная", Category="Аксессуары", Description="Стандартная шайба для тренировок на льду.", Price=390m, Sizes="Стандарт", Stock=40, Emoji="⚫" },
            new() { Name="Мяч для сухих тренировок", Category="Аксессуары", Description="Тренировочный мяч для развития контроля клюшки.", Price=590m, Sizes="Стандарт", Stock=16, Emoji="🏒" },
            new() { Name="Клюшка юниорская", Category="Клюшки", Description="Лёгкая клюшка для начинающих и юниорских игроков.", Price=7990m, Sizes="40, 50 flex", Stock=9, Emoji="🏑" },
            new() { Name="Клюшка вратарская", Category="Клюшки", Description="Вратарская клюшка с усиленной лопаткой.", Price=12900m, Sizes="Senior, Junior", Stock=4, Emoji="🏑" },
            new() { Name="Коньки юниорские", Category="Коньки", Description="Коньки для юных игроков с поддержкой голеностопа.", Price=11900m, Sizes="33, 34, 35, 36, 37", Stock=6, Emoji="⛸️" },
            new() { Name="Коньки вратарские", Category="Коньки", Description="Вратарские коньки с усиленной боковой защитой.", Price=23900m, Sizes="39, 40, 41, 42, 43", Stock=2, Emoji="⛸️" },
            new() { Name="Шлем с визором", Category="Защита", Description="Шлем с прозрачным визором для дополнительной защиты лица.", Price=15900m, Sizes="S, M, L", Stock=5, Emoji="🪖" },
            new() { Name="Маска вратаря", Category="Защита", Description="Вратарская маска с защитной решёткой.", Price=18900m, Sizes="Senior, Junior", Stock=4, Emoji="🥅" },
            new() { Name="Нагрудник вратаря", Category="Защита", Description="Усиленная защита корпуса вратаря.", Price=21900m, Sizes="S, M, L, XL", Stock=3, Emoji="🛡️" },
            new() { Name="Блокер вратаря", Category="Защита", Description="Вратарский блокер с жёсткой отражающей поверхностью.", Price=9900m, Sizes="Senior, Junior", Stock=7, Emoji="🥅" },
            new() { Name="Ловушка вратаря", Category="Защита", Description="Ловушка для надёжного приёма шайбы.", Price=10900m, Sizes="Senior, Junior", Stock=6, Emoji="🥅" },
            new() { Name="Термобельё хоккейное", Category="Форма", Description="Базовый слой для комфорта во время интенсивных нагрузок.", Price=3990m, Sizes="S, M, L, XL", Stock=13, Emoji="👕" },
            new() { Name="Тренировочная футболка", Category="Форма", Description="Лёгкая футболка для разминки и занятий вне льда.", Price=2990m, Sizes="S, M, L, XL", Stock=18, Emoji="👕" },
            new() { Name="Носки спортивные", Category="Форма", Description="Усиленные спортивные носки для длительных тренировок.", Price=990m, Sizes="S, M, L", Stock=25, Emoji="🧦" },
            new() { Name="Подтяжки для гамаш", Category="Аксессуары", Description="Регулируемые подтяжки для надёжной фиксации гамаш.", Price=1190m, Sizes="Универсальный", Stock=11, Emoji="➰" },
            new() { Name="Лента для клюшки", Category="Аксессуары", Description="Износостойкая лента для обмотки крюка клюшки.", Price=750m, Sizes="Универсальный", Stock=20, Emoji="🏒" },
            new() { Name="Воск для клюшки", Category="Аксессуары", Description="Воск для улучшения сцепления ленты с шайбой.", Price=690m, Sizes="Стандарт", Stock=12, Emoji="🧊" }
        };
        await _db!.InsertAllAsync(products);
    }

    public async Task<List<Product>> GetProductsAsync(string? search = null, string? category = null)
    {
        await InitAsync();
        var query = _db!.Table<Product>();
        if (!string.IsNullOrWhiteSpace(category) && category != "Все")
            query = query.Where(p => p.Category == category);
        var items = await query.OrderBy(p => p.Name).ToListAsync();
        if (!string.IsNullOrWhiteSpace(search))
            items = items.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || p.Category.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        await ApplyMonthlyDiscountsAsync(items);
        return items;
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        await InitAsync();
        var product = await _db!.Table<Product>().Where(p => p.Id == id).FirstOrDefaultAsync();
        if (product is not null) await ApplyMonthlyDiscountsAsync(new List<Product> { product });
        return product;
    }

    public async Task SaveProductAsync(Product product)
    {
        await InitAsync();
        if (product.Id == 0) await _db!.InsertAsync(product);
        else await _db!.UpdateAsync(product);
    }

    public async Task DeleteProductAsync(Product product)
    {
        await InitAsync();
        await _db!.DeleteAsync(product);
        var favorites = await _db.Table<Favorite>().Where(f => f.ProductId == product.Id).ToListAsync();
        foreach (var favorite in favorites) await _db.DeleteAsync(favorite);
    }

    public async Task<List<Product>> GetFeaturedAsync()
    {
        await InitAsync();
        var products = await _db!.Table<Product>().Where(p => p.IsFeatured).ToListAsync();
        await ApplyMonthlyDiscountsAsync(products);
        return products;
    }

    public async Task AddToCartAsync(Product product, string size = "M")
    {
        await InitAsync();
        var currentProduct = await GetProductAsync(product.Id);
        if (currentProduct is null || currentProduct.Stock <= 0) throw new InvalidOperationException("Товар закончился или больше не доступен.");
        var existing = await _db!.Table<CartItem>()
            .Where(x => x.ProductId == product.Id && x.Size == size).FirstOrDefaultAsync();
        var inCart = (await _db.Table<CartItem>().Where(x => x.ProductId == product.Id).ToListAsync()).Sum(x => x.Quantity);
        if (inCart >= currentProduct.Stock) throw new InvalidOperationException("В корзине уже максимальное доступное количество этого товара.");
        if (existing is null)
            await _db.InsertAsync(new CartItem { ProductId=product.Id, ProductName=product.Name, UnitPrice=currentProduct.EffectivePrice, Quantity=1, Size=size });
        else { existing.Quantity++; await _db.UpdateAsync(existing); }
    }

    public async Task<List<CartItem>> GetCartAsync()
    {
        await InitAsync();
        return await _db!.Table<CartItem>().OrderBy(x => x.ProductName).ToListAsync();
    }

    public async Task UpdateCartQuantityAsync(CartItem item, int delta)
    {
        await InitAsync();
        if (delta > 0)
        {
            var product = await GetProductAsync(item.ProductId);
            var sameProductItems = await _db!.Table<CartItem>().Where(x => x.ProductId == item.ProductId).ToListAsync();
            var currentQuantity = sameProductItems.Sum(x => x.Quantity);
            if (product is null || currentQuantity >= product.Stock)
                throw new InvalidOperationException("Достигнуто максимальное количество товара на складе.");
        }
        item.Quantity += delta;
        if (item.Quantity <= 0) await _db!.DeleteAsync(item);
        else await _db!.UpdateAsync(item);
    }

    public async Task RemoveCartItemAsync(CartItem item)
    {
        await InitAsync();
        await _db!.DeleteAsync(item);
    }

    public async Task ToggleFavoriteAsync(int productId)
    {
        await InitAsync();
        var found = await _db!.Table<Favorite>().Where(f => f.ProductId == productId).FirstOrDefaultAsync();
        if (found is null) await _db.InsertAsync(new Favorite { ProductId = productId });
        else await _db.DeleteAsync(found);
    }

    public async Task<bool> IsFavoriteAsync(int productId)
    {
        await InitAsync();
        return await _db!.Table<Favorite>().Where(f => f.ProductId == productId).CountAsync() > 0;
    }

    public async Task<List<Product>> GetFavoritesAsync()
    {
        await InitAsync();
        var ids = (await _db!.Table<Favorite>().ToListAsync()).Select(f => f.ProductId).ToHashSet();
        var products = (await _db.Table<Product>().ToListAsync()).Where(p => ids.Contains(p.Id)).ToList();
        await ApplyMonthlyDiscountsAsync(products);
        return products;
    }

    public async Task PlaceOrderAsync(string name, string phone, string address)
    {
        await InitAsync();
        var cart = await GetCartAsync();
        if (cart.Count == 0) throw new InvalidOperationException("Корзина пуста.");
        // Проверяем остатки до создания заказа, чтобы не продать больше, чем есть на складе.
        foreach (var item in cart)
        {
            var product = await GetProductAsync(item.ProductId);
            if (product is null || product.Stock < item.Quantity)
                throw new InvalidOperationException($"Недостаточно товара «{item.ProductName}» на складе. Обнови количество в корзине.");
        }
        var order = new Order { CustomerName=name, Phone=phone, Address=address, CreatedAt=DateTime.Now, Total=cart.Sum(x => x.Total) };
        await _db!.InsertAsync(order);
        foreach (var item in cart)
        {
            await _db.InsertAsync(new OrderItem { OrderId=order.Id, ProductId=item.ProductId, ProductName=item.ProductName, UnitPrice=item.UnitPrice, Quantity=item.Quantity, Size=item.Size });
            var product = await GetProductAsync(item.ProductId);
            if (product is not null) { product.Stock -= item.Quantity; await _db.UpdateAsync(product); }
        }
        await _db.DeleteAllAsync<CartItem>();
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        await InitAsync();
        return await _db!.Table<Order>().OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public async Task<User?> LoginAsync(string login, string password)
    {
        await InitAsync();
        login = login.Trim();
        var hash = HashPassword(password);
        return await _db!.Table<User>().Where(u => u.Email == login && u.PasswordHash == hash).FirstOrDefaultAsync();
    }
}
