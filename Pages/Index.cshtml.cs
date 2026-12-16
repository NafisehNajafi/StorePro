using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StorePro.Data;
using StorePro.Models;
using StorePro.Services;

namespace StorePro.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly ReportService _reports;

    public IndexModel(AppDbContext db, ReportService reports)
    {
        _db = db;
        _reports = reports;
    }

    public int ProductCount { get; private set; }
    public int CustomerCount { get; private set; }
    public int OrderCount { get; private set; }
    public decimal TotalRevenue { get; private set; }
    public List<LowStockItem> LowStock { get; private set; } = new();
    public List<Order> RecentOrders { get; private set; } = new();

    public async Task OnGetAsync()
    {
        ProductCount = await _db.Products.CountAsync();
        CustomerCount = await _db.Customers.CountAsync();
        OrderCount = await _db.Orders.CountAsync();
        TotalRevenue = await _db.Orders.SumAsync(o => o.TotalAmount);
        LowStock = await _reports.LowStockAsync();
        RecentOrders = await _db.Orders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .ToListAsync();
    }
}
