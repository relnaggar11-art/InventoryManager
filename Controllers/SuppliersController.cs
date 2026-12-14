using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class SuppliersController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public SuppliersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        var query = _context.Suppliers
            .AsNoTracking()
            .AsQueryable();

        var trimmedSearch = searchTerm?.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedSearch))
        {
            query = query.Where(s => s.Name.Contains(trimmedSearch) || s.Email.Contains(trimmedSearch));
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

        var suppliers = await query
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new SupplierIndexViewModel
        {
            Suppliers = suppliers,
            SearchTerm = trimmedSearch,
            Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = PageSize,
                ControllerName = "Suppliers",
                ActionName = "Index",
                SearchTerm = trimmedSearch,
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

        var supplier = await _context.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id.Value);

        if (supplier is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.SupplierId == id.Value);

        var viewModel = new SupplierDetailsViewModel
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone,
            LinkedProductsCount = linkedProductsCount
        };

        return View(viewModel);
    }

    public IActionResult Create()
    {
        return View(new SupplierInputViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierInputViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;
        model.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var supplier = new Supplier
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Supplier created successfully.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var supplier = await _context.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id.Value);

        if (supplier is null)
        {
            return NotFound();
        }

        var viewModel = new SupplierInputViewModel
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierInputViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
        if (supplier is null)
        {
            return NotFound();
        }

        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;
        model.Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        supplier.Name = model.Name;
        supplier.Email = model.Email;
        supplier.Phone = model.Phone;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Supplier updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id, string? searchTerm, int page = 1)
    {
        if (id is null)
        {
            return NotFound();
        }

        var supplier = await _context.Suppliers
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id.Value);

        if (supplier is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.SupplierId == id.Value);

        ViewBag.SearchTerm = searchTerm;
        ViewBag.Page = page;

        return View(new SupplierDetailsViewModel
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone,
            LinkedProductsCount = linkedProductsCount
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, string? searchTerm, int page = 1)
    {
        var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
        if (supplier is null)
        {
            TempData["ErrorMessage"] = "Supplier not found.";
            return RedirectToAction(nameof(Index), new { searchTerm, page });
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.SupplierId == id);

        if (linkedProductsCount > 0)
        {
            TempData["ErrorMessage"] = "Cannot delete this supplier because it is referenced by one or more products.";
            ViewBag.SearchTerm = searchTerm;
            ViewBag.Page = page;
            return View("Delete", new SupplierDetailsViewModel
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Email = supplier.Email,
                Phone = supplier.Phone,
                LinkedProductsCount = linkedProductsCount
            });
        }

        try
        {
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Supplier deleted successfully.";
            return RedirectToAction(nameof(Index), new { searchTerm, page });
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Cannot delete this supplier because it is referenced by existing products.";
            return RedirectToAction(nameof(Index), new { searchTerm, page });
        }
    }
}
