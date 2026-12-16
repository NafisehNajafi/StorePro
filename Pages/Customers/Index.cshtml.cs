using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StorePro.Data;
using StorePro.Models;

namespace StorePro.Pages.Customers;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    [BindProperty] public Customer Customer { get; set; } = new();
    public List<Customer> Customers { get; private set; } = new();
    public bool IsEditing => Customer.Id != 0;

    public async Task OnGetAsync(int? editId)
    {
        Customers = await _db.Customers.OrderBy(c => c.CustomerName).ToListAsync();
        if (editId.HasValue)
        {
            var customer = await _db.Customers.FindAsync(editId.Value);
            if (customer != null) Customer = customer;
        }
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!ModelState.IsValid)
        {
            Customers = await _db.Customers.OrderBy(c => c.CustomerName).ToListAsync();
            return Page();
        }
        if (Customer.Id == 0)
        {
            _db.Customers.Add(Customer);
            TempData["Success"] = "Customer created successfully!";
        }
        else
        {
            _db.Customers.Update(Customer);
            TempData["Success"] = "Customer updated successfully!";
        }
        await _db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer != null)
        {
            if (await _db.Orders.AnyAsync(o => o.CustomerId == id))
            {
                TempData["Success"] = $"'{customer.CustomerName}' has orders and cannot be deleted.";
            }
            else
            {
                _db.Customers.Remove(customer);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Customer deleted successfully!";
            }
        }
        return RedirectToPage();
    }
}
