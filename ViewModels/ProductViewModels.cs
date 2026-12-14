using System.ComponentModel.DataAnnotations;
using InventoryManager.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManager.ViewModels;

public class ProductIndexViewModel
{
    public List<Product> Products { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public int? SupplierId { get; set; }

    public SelectList? Categories { get; set; }
    public SelectList? Suppliers { get; set; }
    public PaginationViewModel Pagination { get; set; } = new();
}

public class ProductInputViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string SKU { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 9999999999999999.99, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Please select a brand.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a brand.")]
    [Display(Name = "Brand")]
    public int BrandId { get; set; }

    [Required(ErrorMessage = "Please select a supplier.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a supplier.")]
    [Display(Name = "Supplier")]
    public int SupplierId { get; set; }

    public SelectList? Categories { get; set; }
    public SelectList? Brands { get; set; }
    public SelectList? Suppliers { get; set; }
}
