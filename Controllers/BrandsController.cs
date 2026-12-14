using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class BrandsController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public BrandsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        var viewModel = await BuildIndexViewModelAsync(searchTerm, page);
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> List(string? searchTerm, int page = 1)
    {
        var viewModel = await BuildIndexViewModelAsync(searchTerm, page);
        return PartialView("_BrandListPartial", viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var brand = await _context.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id.Value);

        if (brand is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.BrandId == id.Value);

        return PartialView("_BrandDetailsPartial", new LookupDetailsViewModel
        {
            Id = brand.Id,
            Name = brand.Name,
            Description = brand.Description,
            LinkedProductsCount = linkedProductsCount
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return PartialView("_BrandFormPartial", new BrandInputViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BrandInputViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        if (!string.IsNullOrWhiteSpace(model.Name))
        {
            var exists = await _context.Brands
                .AsNoTracking()
                .AnyAsync(b => b.Name == model.Name);

            if (exists)
            {
                ModelState.AddModelError(nameof(model.Name), "A brand with this name already exists.");
            }
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_BrandFormPartial", model);
        }

        var brand = new Brand
        {
            Name = model.Name,
            Description = model.Description
        };

        _context.Brands.Add(brand);

        try
        {
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Brand created successfully." });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Name), "A brand with this name already exists.");
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_BrandFormPartial", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var brand = await _context.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id.Value);

        if (brand is null)
        {
            return NotFound();
        }

        return PartialView("_BrandFormPartial", new BrandInputViewModel
        {
            Id = brand.Id,
            Name = brand.Name,
            Description = brand.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BrandInputViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == id);
        if (brand is null)
        {
            return NotFound();
        }

        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        if (!string.IsNullOrWhiteSpace(model.Name))
        {
            var duplicate = await _context.Brands
                .AsNoTracking()
                .AnyAsync(b => b.Name == model.Name && b.Id != id);

            if (duplicate)
            {
                ModelState.AddModelError(nameof(model.Name), "A brand with this name already exists.");
            }
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_BrandFormPartial", model);
        }

        brand.Name = model.Name;
        brand.Description = model.Description;

        try
        {
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Brand updated successfully." });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Name), "A brand with this name already exists.");
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_BrandFormPartial", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var brand = await _context.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id.Value);

        if (brand is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.BrandId == id.Value);

        return PartialView("_BrandDeletePartial", new LookupDetailsViewModel
        {
            Id = brand.Id,
            Name = brand.Name,
            Description = brand.Description,
            LinkedProductsCount = linkedProductsCount
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == id);
        if (brand is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.BrandId == id);

        if (linkedProductsCount > 0)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_BrandDeletePartial", new LookupDetailsViewModel
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                LinkedProductsCount = linkedProductsCount,
                ErrorMessage = "Cannot delete this brand because it is referenced by one or more products."
            });
        }

        try
        {
            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Brand deleted successfully." });
        }
        catch (DbUpdateException)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_BrandDeletePartial", new LookupDetailsViewModel
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                LinkedProductsCount = linkedProductsCount,
                ErrorMessage = "Cannot delete this brand because it is referenced by existing products."
            });
        }
    }

    private async Task<BrandIndexViewModel> BuildIndexViewModelAsync(string? searchTerm, int page)
    {
        var query = _context.Brands
            .AsNoTracking()
            .AsQueryable();

        var trimmedSearch = searchTerm?.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedSearch))
        {
            query = query.Where(b => b.Name.Contains(trimmedSearch));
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

        var brands = await query
            .OrderBy(b => b.Name)
            .ThenBy(b => b.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return new BrandIndexViewModel
        {
            Brands = brands,
            SearchTerm = trimmedSearch,
            Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = PageSize,
                ControllerName = "Brands",
                ActionName = "List",
                SearchTerm = trimmedSearch,
                IsAjax = true
            }
        };
    }
}
