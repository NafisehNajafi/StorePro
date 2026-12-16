using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StorePro.Data;
using StorePro.Models;

namespace StorePro.Pages.Products;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Product Product { get; set; } = new();

    public List<Product> Products { get; private set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public bool IsEditing => Product.Id != 0;

    public async Task OnGetAsync(int? editId)
    {
        await LoadProductsAsync();

        if (editId.HasValue)
        {
            var product = await _db.Products.FindAsync(editId.Value);
            if (product != null)
                Product = product;
        }
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var skuTaken = await _db.Products
            .AnyAsync(p => p.Sku == Product.Sku && p.Id != Product.Id);
        if (skuTaken)
            ModelState.AddModelError("Product.Sku", "This SKU is already used by another product.");

        if (!ModelState.IsValid)
        {
            await LoadProductsAsync();
            return Page();
        }

        if (Product.Id == 0)
        {
            _db.Products.Add(Product);
            TempData["Success"] = "Product created successfully!";
        }
        else
        {
            _db.Products.Update(Product);
            TempData["Success"] = "Product updated successfully!";
        }

        await _db.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            // Products with order history are deactivated instead of deleted,
            // so past orders and reports stay correct.
            var hasOrders = await _db.OrderItems.AnyAsync(i => i.ProductId == id);
            if (hasOrders)
            {
                product.IsActive = false;
                TempData["Success"] = $"'{product.Name}' has order history, so it was set to Inactive.";
            }
            else
            {
                _db.Products.Remove(product);
                TempData["Success"] = "Product deleted successfully!";
            }
            await _db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    private async Task LoadProductsAsync()
    {
        var query = _db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(p => p.Name.Contains(Search) || p.Sku.Contains(Search));

        Products = await query.OrderBy(p => p.Sku).ToListAsync();
    }
}
