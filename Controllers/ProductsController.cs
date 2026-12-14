using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class ProductsController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int? categoryId, int? supplierId, int page = 1)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .AsQueryable();

        var trimmedSearch = searchTerm?.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedSearch))
        {
            query = query.Where(p => p.Name.Contains(trimmedSearch) || p.SKU.Contains(trimmedSearch));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (supplierId.HasValue)
        {
            query = query.Where(p => p.SupplierId == supplierId.Value);
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

        if (page < 1)
        {
            page = 1;
        }
        else if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
        }
        else if (totalPages == 0)
        {
            page = 1;
        }

        var products = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .ToListAsync();

        var suppliers = await _context.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .ToListAsync();

        var viewModel = new ProductIndexViewModel
        {
            Products = products,
            SearchTerm = trimmedSearch,
            CategoryId = categoryId,
            SupplierId = supplierId,
            Categories = new SelectList(categories, "Id", "Name", categoryId),
            Suppliers = new SelectList(suppliers, "Id", "Name", supplierId),
            Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = PageSize,
                ControllerName = "Products",
                ActionName = "Index",
                SearchTerm = trimmedSearch,
                CategoryId = categoryId,
                SupplierId = supplierId,
                IsAjax = false
            }
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id.Value);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new ProductInputViewModel();
        await PopulateDropdownsAsync(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductInputViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.SKU = model.SKU?.Trim() ?? string.Empty;

        await ValidateProductAsync(model);

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name,
            SKU = model.SKU,
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            SupplierId = model.SupplierId
        };

        _context.Products.Add(product);

        try
        {
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to save the product. Please verify that the SKU is unique and all selected references exist.");
            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id.Value);

        if (product is null)
        {
            return NotFound();
        }

        var viewModel = new ProductInputViewModel
        {
            Id = product.Id,
            Name = product.Name,
            SKU = product.SKU,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            SupplierId = product.SupplierId
        };

        await PopulateDropdownsAsync(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductInputViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound();
        }

        model.Name = model.Name?.Trim() ?? string.Empty;
        model.SKU = model.SKU?.Trim() ?? string.Empty;

        await ValidateProductAsync(model, id);

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        product.Name = model.Name;
        product.SKU = model.SKU;
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.CategoryId = model.CategoryId;
        product.BrandId = model.BrandId;
        product.SupplierId = model.SupplierId;

        try
        {
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the product. Please verify that the SKU is unique and all selected references exist.");
            await PopulateDropdownsAsync(model);
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int? id, string? searchTerm, int? categoryId, int? supplierId, int page = 1)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id.Value);

        if (product is null)
        {
            return NotFound();
        }

        ViewBag.SearchTerm = searchTerm;
        ViewBag.CategoryId = categoryId;
        ViewBag.SupplierId = supplierId;
        ViewBag.Page = page;

        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, string? searchTerm, int? categoryId, int? supplierId, int page = 1)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            TempData["ErrorMessage"] = "Product not found.";
            return RedirectToAction(nameof(Index), new { searchTerm, categoryId, supplierId, page });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Product deleted successfully.";

        return RedirectToAction(nameof(Index), new { searchTerm, categoryId, supplierId, page });
    }

    private async Task ValidateProductAsync(ProductInputViewModel model, int? existingId = null)
    {
        if (model.Price <= 0)
        {
            ModelState.AddModelError(nameof(model.Price), "Price must be greater than zero.");
        }

        if (model.StockQuantity < 0)
        {
            ModelState.AddModelError(nameof(model.StockQuantity), "Stock quantity cannot be negative.");
        }

        if (!string.IsNullOrWhiteSpace(model.SKU))
        {
            var duplicateSku = await _context.Products
                .AsNoTracking()
                .AnyAsync(p => p.SKU == model.SKU && (!existingId.HasValue || p.Id != existingId.Value));

            if (duplicateSku)
            {
                ModelState.AddModelError(nameof(model.SKU), "A product with this SKU already exists.");
            }
        }

        if (model.CategoryId > 0 && !await _context.Categories.AsNoTracking().AnyAsync(c => c.Id == model.CategoryId))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Selected category does not exist.");
        }

        if (model.BrandId > 0 && !await _context.Brands.AsNoTracking().AnyAsync(b => b.Id == model.BrandId))
        {
            ModelState.AddModelError(nameof(model.BrandId), "Selected brand does not exist.");
        }

        if (model.SupplierId > 0 && !await _context.Suppliers.AsNoTracking().AnyAsync(s => s.Id == model.SupplierId))
        {
            ModelState.AddModelError(nameof(model.SupplierId), "Selected supplier does not exist.");
        }
    }

    private async Task PopulateDropdownsAsync(ProductInputViewModel model)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .ToListAsync();

        var brands = await _context.Brands
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .ThenBy(b => b.Id)
            .ToListAsync();

        var suppliers = await _context.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .ToListAsync();

        model.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
        model.Brands = new SelectList(brands, "Id", "Name", model.BrandId);
        model.Suppliers = new SelectList(suppliers, "Id", "Name", model.SupplierId);
    }
}
