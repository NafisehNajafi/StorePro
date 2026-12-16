using Microsoft.EntityFrameworkCore;
using StorePro.Data;

namespace StorePro.Services;

public record ProductSales(string ProductName, int UnitsSold, decimal Revenue);
public record MonthlySales(int Year, int Month, int OrderCount, decimal Revenue);
public record CustomerSales(string CustomerName, int OrderCount, decimal TotalSpent);
public record LowStockItem(string Sku, string ProductName, int Stock);

public class ReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db) => _db = db;

    public async Task<List<ProductSales>> SalesByProductAsync() =>
        await _db.OrderItems
            .GroupBy(i => i.Product!.Name)
            .Select(g => new ProductSales(
                g.Key,
                g.Sum(i => i.Quantity),
                g.Sum(i => i.Quantity * i.UnitPrice)))
            .OrderByDescending(r => r.Revenue)
            .ToListAsync();

    public async Task<List<MonthlySales>> MonthlySalesAsync() =>
        await _db.Orders
            .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
            .Select(g => new MonthlySales(
                g.Key.Year, g.Key.Month, g.Count(), g.Sum(o => o.TotalAmount)))
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .ToListAsync();

    public async Task<List<CustomerSales>> TopCustomersAsync(int take = 5) =>
        await _db.Orders
            .GroupBy(o => o.Customer!.CustomerName)
            .Select(g => new CustomerSales(g.Key, g.Count(), g.Sum(o => o.TotalAmount)))
            .OrderByDescending(r => r.TotalSpent)
            .Take(take)
            .ToListAsync();

    public async Task<List<LowStockItem>> LowStockAsync(int threshold = 10) =>
        await _db.Products
            .Where(p => p.IsActive && p.Stock <= threshold)
            .OrderBy(p => p.Stock)
            .Select(p => new LowStockItem(p.Sku, p.Name, p.Stock))
            .ToListAsync();
}
