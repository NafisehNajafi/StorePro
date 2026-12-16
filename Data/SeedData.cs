using Microsoft.EntityFrameworkCore;
using StorePro.Models;

namespace StorePro.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Products.AnyAsync())
            return;

        var coffee = new Product { Sku = "P003", Name = "Coffee", Price = 6.15m, Stock = 20 };
        var sugar  = new Product { Sku = "P002", Name = "Sugar",  Price = 5.95m, Stock = 25 };
        var tea    = new Product { Sku = "P001", Name = "Tea",    Price = 6.70m, Stock = 14 };
        var rice   = new Product { Sku = "P004", Name = "Rice",   Price = 4.50m, Stock = 8 };
        var honey  = new Product { Sku = "P005", Name = "Honey",  Price = 9.99m, Stock = 5 };
        db.Products.AddRange(coffee, sugar, tea, rice, honey);

        var ahmed = new Customer { CustomerName = "Ahmed Khan", Email = "ahmed@example.com", Phone = "07123456789" };
        var sara  = new Customer { CustomerName = "Sara Smith", Email = "sara@example.com", Phone = "07987654321" };
        var ali   = new Customer { CustomerName = "Ali Rezaei", Email = "ali@example.com", Phone = "07111222333" };
        db.Customers.AddRange(ahmed, sara, ali);
        await db.SaveChangesAsync();

        var now = DateTime.UtcNow;
        db.Orders.AddRange(
            new Order
            {
                CustomerId = ahmed.Id, OrderDate = now.AddDays(-40),
                TotalAmount = coffee.Price * 2 + tea.Price,
                Items = new List<OrderItem>
                {
                    new() { ProductId = coffee.Id, Quantity = 2, UnitPrice = coffee.Price },
                    new() { ProductId = tea.Id, Quantity = 1, UnitPrice = tea.Price }
                }
            },
            new Order
            {
                CustomerId = sara.Id, OrderDate = now.AddDays(-12),
                TotalAmount = sugar.Price * 3 + honey.Price,
                Items = new List<OrderItem>
                {
                    new() { ProductId = sugar.Id, Quantity = 3, UnitPrice = sugar.Price },
                    new() { ProductId = honey.Id, Quantity = 1, UnitPrice = honey.Price }
                }
            },
            new Order
            {
                CustomerId = ali.Id, OrderDate = now.AddDays(-2),
                TotalAmount = tea.Price * 4 + rice.Price * 2,
                Items = new List<OrderItem>
                {
                    new() { ProductId = tea.Id, Quantity = 4, UnitPrice = tea.Price },
                    new() { ProductId = rice.Id, Quantity = 2, UnitPrice = rice.Price }
                }
            });
        await db.SaveChangesAsync();
    }
}
