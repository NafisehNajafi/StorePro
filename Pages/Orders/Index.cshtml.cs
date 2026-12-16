using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StorePro.Data;
using StorePro.Models;
using StorePro.Services;

namespace StorePro.Pages.Orders;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly OrderService _orders;

    public IndexModel(AppDbContext db, OrderService orders)
    {
        _db = db;
        _orders = orders;
    }

    [BindProperty] public int CustomerId { get; set; }
    [BindProperty] public int ProductId { get; set; }
    [BindProperty] public int Quantity { get; set; } = 1;

    public SelectList CustomerOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
    public SelectList ProductOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
    public List<Order> Orders { get; private set; } = new();
    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync() => await LoadAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (CustomerId == 0 || ProductId == 0 || Quantity <= 0)
        {
            ErrorMessage = "Please select a customer, a product and a quantity of at least 1.";
            await LoadAsync();
            return Page();
        }

        var (success, error) = await _orders.CreateOrderAsync(CustomerId, ProductId, Quantity);
        if (!success)
        {
            ErrorMessage = error;
            await LoadAsync();
            return Page();
        }

        TempData["Success"] = "Order created successfully! Stock has been updated.";
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        CustomerOptions = new SelectList(
            await _db.Customers.OrderBy(c => c.CustomerName).ToListAsync(),
            "Id", "CustomerName");
        ProductOptions = new SelectList(
            await _db.Products.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync(),
            "Id", "Name");
        Orders = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }
}
