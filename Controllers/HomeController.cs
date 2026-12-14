using System.Diagnostics;
using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new DashboardViewModel
        {
            TotalProducts = await _context.Products.AsNoTracking().CountAsync(),
            TotalSuppliers = await _context.Suppliers.AsNoTracking().CountAsync(),
            TotalCategories = await _context.Categories.AsNoTracking().CountAsync(),
            TotalBrands = await _context.Brands.AsNoTracking().CountAsync(),
            LowStockProducts = await _context.Products
                .AsNoTracking()
                .Where(p => p.StockQuantity <= 5)
                .OrderBy(p => p.StockQuantity)
                .ThenBy(p => p.Id)
                .Take(5)
                .Select(p => new LowStockProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    SKU = p.SKU,
                    StockQuantity = p.StockQuantity
                })
                .ToListAsync()
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
