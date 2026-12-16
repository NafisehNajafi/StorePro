using Microsoft.AspNetCore.Mvc.RazorPages;
using StorePro.Services;

namespace StorePro.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly ReportService _reports;
    public IndexModel(ReportService reports) => _reports = reports;

    public List<ProductSales> SalesByProduct { get; private set; } = new();
    public List<MonthlySales> MonthlySales { get; private set; } = new();
    public List<CustomerSales> TopCustomers { get; private set; } = new();
    public List<LowStockItem> LowStock { get; private set; } = new();

    public async Task OnGetAsync()
    {
        SalesByProduct = await _reports.SalesByProductAsync();
        MonthlySales = await _reports.MonthlySalesAsync();
        TopCustomers = await _reports.TopCustomersAsync();
        LowStock = await _reports.LowStockAsync();
    }
}
