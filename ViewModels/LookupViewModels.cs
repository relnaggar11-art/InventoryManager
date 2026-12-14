using System.ComponentModel.DataAnnotations;
using InventoryManager.Models;

namespace InventoryManager.ViewModels;

public class CategoryIndexViewModel
{
    public List<Category> Categories { get; set; } = new();
    public string? SearchTerm { get; set; }
    public PaginationViewModel Pagination { get; set; } = new();
}

public class CategoryInputViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }
}

public class BrandIndexViewModel
{
    public List<Brand> Brands { get; set; } = new();
    public string? SearchTerm { get; set; }
    public PaginationViewModel Pagination { get; set; } = new();
}

public class BrandInputViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }
}

public class LookupDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int LinkedProductsCount { get; set; }
    public string? ErrorMessage { get; set; }
}
