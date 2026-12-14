namespace InventoryManager.ViewModels;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalSuppliers { get; set; }
    public int TotalCategories { get; set; }
    public int TotalBrands { get; set; }

    public List<LowStockProductViewModel> LowStockProducts { get; set; } = new();
}

public class LowStockProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}
