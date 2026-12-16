using Microsoft.EntityFrameworkCore;
using StorePro.Data;
using StorePro.Models;

namespace StorePro.Services;

public class OrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db) => _db = db;

    /// <summary>
    /// Creates an order inside a transaction: stock is checked and
    /// decremented, and the order total is calculated on the server.
    /// Either everything is saved or nothing is.
    /// </summary>
    public async Task<(bool Success, string? Error)> CreateOrderAsync(
        int customerId, int productId, int quantity)
    {
        if (quantity <= 0)
            return (false, "Quantity must be at least 1.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var product = await _db.Products.FindAsync(productId)
                ?? throw new InvalidOperationException("Product not found.");

            if (!product.IsActive)
                return (false, $"'{product.Name}' is not active and cannot be ordered.");

            if (product.Stock < quantity)
                return (false, $"Only {product.Stock} unit(s) of '{product.Name}' are in stock.");

            product.Stock -= quantity;

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = product.Price * quantity,
                Items = new List<OrderItem>
                {
                    new() { ProductId = product.Id, Quantity = quantity, UnitPrice = product.Price }
                }
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return (true, null);
        }
        catch (InvalidOperationException ex)
        {
            await transaction.RollbackAsync();
            return (false, ex.Message);
        }
    }
}
