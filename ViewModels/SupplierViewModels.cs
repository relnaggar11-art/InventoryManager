using System.ComponentModel.DataAnnotations;
using InventoryManager.Models;

namespace InventoryManager.ViewModels;

public class SupplierIndexViewModel
{
    public List<Supplier> Suppliers { get; set; } = new();
    public string? SearchTerm { get; set; }
    public PaginationViewModel Pagination { get; set; } = new();
}

public class SupplierInputViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }
}

public class SupplierDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int LinkedProductsCount { get; set; }
}
